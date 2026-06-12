using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MigraDoc.DocumentObjectModel.Tables;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using static System.Reflection.Metadata.BlobBuilder;

namespace NCSF.Portal.BusinessLayer.Admin
{
	public class DataManager
	{
		const string FORMAT_DATE = "yyyy-MM-dd";
		const string FORMAT_TIME = "HH:mm";

		public void ConvertSchools()
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			var mgrNPSchools = new ServiceLayer.NominationProcess.SchoolManager();
			mgrNPSchools.Clear();
			foreach (var school in mgrSchools.GetSchoolList())
			{
				var npSchool = new CommonLayer.Data.Model.NominationProcess.School();
				npSchool.Name = school.Name;
				npSchool.District = school.District;
				npSchool.Contact = school.Contact;
				npSchool.AccessCode = school.AccessCode;
				npSchool.Username = school.UserName;
				npSchool.Password = school.Password;
				npSchool.Notes = school.Notes;
				npSchool.Active = school.Active;
				npSchool.Verified = school.Verified;
				foreach (var address in school.Addresses)
				{
					var npAddress = new CommonLayer.Data.Model.NominationProcess.SchoolAddress();
					npAddress.Type = address.Type;
					npAddress.Street = address.Street;
					npAddress.Line2 = address.Line2;
					npAddress.City = address.City;
					npAddress.State = address.State;
					npAddress.Zip = address.Zip;
					npAddress.ZipCode = address.ZipCode;
					npAddress.Active = address.Active;
					npAddress.Primary = address.Primary;
					npSchool.Addresses.Add(npAddress);
				}
				foreach (var phoneNumber in school.PhoneNumbers)
				{
					var npPhoneNumber = new CommonLayer.Data.Model.NominationProcess.PhoneNumber();
					npPhoneNumber.Type = phoneNumber.Type;
					npPhoneNumber.Name = phoneNumber.Name;
					npPhoneNumber.Number = phoneNumber.Number;
					npPhoneNumber.Extension = phoneNumber.Extension;
					npPhoneNumber.Active = phoneNumber.Active;
					npPhoneNumber.Primary = phoneNumber.Primary;
					npSchool.PhoneNumbers.Add(npPhoneNumber);
				}
				foreach (var emailAddress in school.EmailAddresses)
				{
					var npEmailAddress = new CommonLayer.Data.Model.NominationProcess.SchoolEmailAddress();
					npEmailAddress.Type = emailAddress.Type;
					npEmailAddress.Address = emailAddress.Address;
					npEmailAddress.Active = emailAddress.Active;
					npEmailAddress.Primary = emailAddress.Primary;
					npSchool.EmailAddresses.Add(npEmailAddress);
				}
				foreach (var student in school.Students)
				{
					var npStudent = new CommonLayer.Data.Model.NominationProcess.SchoolStudent();
					npStudent.NominationSoid = student.NominationSoid;
					npStudent.MemberSoid = student.MemberSoid;
					npStudent.FullName = student.FullName;
					npStudent.Status = student.Status;
					npStudent.YearInNCSF = student.YearInNCSF;
					npSchool.Students.Add(npStudent);
				}
				mgrNPSchools.SaveSchool(npSchool);
			}
		}

		public string VerifyNominationData()
		{
			StringBuilder sb = new StringBuilder();
			var traceList = new NominationTraceList();
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			var nominationSoidList = new List<string>();
			var applicationSoidList = new List<string>();
			foreach (var nominationProcess in mgrNominationProcesses.GetNominationProcessList())
				nominationSoidList.AddRange(nominationProcess.Nominations.Select(n => n.Soid));
			var nomination2applicationMap = new Dictionary<string, string>();
			foreach (var application in mgrApplications.GetApplicationList())
			{
				applicationSoidList.Add(application.Soid);
				nomination2applicationMap.Add(application.NominationSoid, application.Soid);
			}
			var applicationSoidOrphanList = applicationSoidList.ToList();
			var application2candidateMap = new Dictionary<string, string>();
			sb.AppendLine("CANDIDATES > APPLICATIONS");
			var candidateSoidOrphanList = mgrCandidates.GetCandidateList().Select(c => c.Soid).ToList();
			foreach (var candidate in mgrCandidates.GetCandidateList())
			{
				if (candidate.ApplicationSoid != null)
					application2candidateMap.Add(candidate.ApplicationSoid, candidate.Soid);
				else
					sb.AppendLine($"Candidate without Application|{candidate.Soid}|{candidate.FullName}");
				if (!applicationSoidList.Contains(candidate.ApplicationSoid))
					sb.AppendLine($"{candidate.Soid}|{candidate.FullName}|{candidate.ApplicationSoid}");
			}
			sb.AppendLine("APPLICATION > NOMINATION");
			foreach (var application in mgrApplications.GetApplicationList())
			{
				if (!nominationSoidList.Contains(application.NominationSoid))
					sb.AppendLine($"{application.Soid}|{application.NameFull}|{application.Year}|{application.NominationSoid}");
			}
			// Matching
			sb.AppendLine("NOMINATION > APPLICATION");
			int nominationMatches = 0;
			foreach (var process in mgrNominationProcesses.GetNominationProcessList())
			{
				int index = 0;
				int yearlyNominationMatches = 0;
				foreach (var nomination in process.Nominations)
				{
					traceList.AddNomination(process.Year, nomination);
					if (nomination2applicationMap.ContainsKey(nomination.Soid))
					{
						yearlyNominationMatches++;
						nominationMatches++;
					}
					else
					{
						string submittedOn = nomination.SubmittedOn.HasValue ? nomination.SubmittedOn.Value.ToString(FORMAT_DATE) : "----------";
						string completedOn = nomination.CompletedOn.HasValue ? nomination.CompletedOn.Value.ToString(FORMAT_DATE) : "----------";
						sb.AppendLine($"{++index,3}|{process.Year}|{nomination.Soid}|{submittedOn}|{completedOn}|{nomination.FullName}");
					}
				}
				sb.AppendLine($"{yearlyNominationMatches} of {process.Nominations.Count} found");
			}
			sb.AppendLine($"{nominationMatches} of {nominationSoidList.Count} found");
			sb.AppendLine("APPLICATION > CANDIDATE");
			int applicationMatches = 0;
			for (int year = 2015; year < 2026; year++)
			{
				int index = 0;
				int yearlyApplicationMatches = 0;
				var applications = mgrApplications.GetApplicationList().Where(a => a.Year == year).ToList();
				sb.AppendLine($"Year|{year}|{applications.Count}|applications");
				foreach (var application in applications)
				{
					if (traceList.AddApplication(application))
						applicationSoidOrphanList.Remove(application.Soid);
					if (application2candidateMap.ContainsKey(application.Soid))
					{
						yearlyApplicationMatches++;
						applicationMatches++;
					}
					else
					{
						string submittedOn = application.SubmittedDate;
						string completedOn = application.CompletedDate;
						sb.AppendLine($"{++index,3}|{year}|{application.Soid}|{submittedOn}|{completedOn}|{application.Status}|{application.NameFull}");
					}
				}
			}
			sb.AppendLine($"{applicationMatches} of {applicationSoidList.Count} found");
			sb.AppendLine("ORPHAN APPLICATIONS");
			foreach (var applicationSoid in applicationSoidOrphanList)
			{
				sb.AppendLine($"Orphan Application {applicationSoid}");
			}
			foreach (var candidate in mgrCandidates.GetCandidateList())
			{
				if (traceList.AddCandidate(candidate))
					candidateSoidOrphanList.Remove(candidate.Soid);
			}
			sb.AppendLine("ORPHAN CANDIDATES");
			foreach (var candidateSoid in candidateSoidOrphanList)
			{
				sb.AppendLine($"Orphan Candidate {candidateSoid}");
			}
			sb.AppendLine("-------------------------------------------------------------");
			foreach (var trace in traceList.TraceList)
				sb.AppendLine(trace.ToString());
			return sb.ToString();
		}

		class NominationTraceList
		{
			public List<NominationTrace> TraceList { set; get; } = new List<NominationTrace>();

			public void AddNomination(int year, CommonLayer.Data.Model.Nomination.Nomination nomination)
			{
				var trace = new NominationTrace();
				trace.Year = year;
				trace.FullName = nomination.FullName;
				trace.NominationSoid = nomination.Soid;
				trace.NominationSubmittedOn = nomination.SubmittedOn.HasValue ? nomination.SubmittedOn.Value.ToString(FORMAT_DATE) : null;
				trace.NominationCompletedOn = nomination.CompletedOn.HasValue ? nomination.CompletedOn.Value.ToString(FORMAT_DATE) : null;
				TraceList.Add(trace);
			}

			public bool AddApplication(CommonLayer.Data.Model.Nomination.Application application)
			{
				var trace = TraceList.FirstOrDefault(t => t.NominationSoid == application.NominationSoid);
				if (trace == null)
				{
					Console.WriteLine($"Trace not found for Application {application.Soid}|{application.NameFull}");
					return false;
				}
				else
				{
					trace.ApplicationSoid = application.Soid;
					trace.ApplicationSubmittedDate = application.SubmittedDate;
					trace.ApplicationCompletedDate = application.CompletedDate;
					trace.ApplicationStatus = application.Status;
					trace.CandidateSoid = application.CandidateSoid;
					return true;
				}
			}

			public bool AddCandidate(CommonLayer.Data.Model.Nomination.Candidate candidate)
			{
				var trace = TraceList.FirstOrDefault(t => t.CandidateSoid == candidate.Soid);
				if (trace == null)
				{
					Console.WriteLine($"Trace not found for Candidate {candidate.Soid}|{candidate.FullName}");
					return false;
				}
				else
				{
					trace.CandidateFound = true;
					trace.ApprovedOn = candidate.ApprovedOn.HasValue ? candidate.ApprovedOn.Value.ToString(FORMAT_DATE) : candidate.ApprovedDate;
					trace.Decision = candidate.Decision;
					trace.MemberSoid = candidate.MemberSoid;
					return true;
				}
			}
		}

		class NominationTrace
		{
			public int Year { set; get; }
			public string FullName { set; get; }
			public string NominationSoid { set; get; }
			public string NominationSubmittedOn { set; get; }
			public string NominationCompletedOn { set; get; }
			public string ApplicationSoid { set; get; }
			public bool ApplicationFound { set; get; }
			public string ApplicationSubmittedDate { set; get; }
			public string ApplicationCompletedDate { set; get; }
			public string ApplicationStatus { set; get; }
			public string CandidateSoid { set; get; }
			public bool CandidateFound { set; get; }
			public string ApprovedOn { set; get; }
			public string Decision { set; get; }
			public string MemberSoid { set; get; }

			public override string ToString()
			{
				return
					$"{Year}" +
					$"|{FullName??""}" +
					$"|{NominationSoid ?? ""}" +
					$"|{NominationSubmittedOn ?? ""}" +
					$"|{NominationCompletedOn ?? ""}" +
					$"|{ApplicationSoid ?? ""}" +
					$"|{ApplicationFound}" +
					$"|{ApplicationSubmittedDate ?? ""}" +
					$"|{ApplicationCompletedDate ?? ""}" +
					$"|{ApplicationStatus ?? ""}" +
					$"|{CandidateSoid ?? ""}" +
					$"|{CandidateFound}" +
					$"|{ApprovedOn ?? ""}" +
					$"|{Decision ?? ""}" +
					$"|{MemberSoid ?? ""}";
			}
		}

		public void ConvertApplications()
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			var mgrNPYearlyProcesses = new ServiceLayer.NominationProcess.YearlyProcessManager();
			var mgrNPApplications = new ServiceLayer.NominationProcess.ApplicationManager();
			var mgrNPNominations = new ServiceLayer.NominationProcess.NominationManager();
			var mgrNPApplicants = new ServiceLayer.NominationProcess.ApplicantManager();
			var mgrNPCandidates = new ServiceLayer.NominationProcess.CandidateManager();
			var nominationSoidList = new List<string>();
			foreach (var nominationProcess in mgrNominationProcesses.GetNominationProcessList())
				nominationSoidList.AddRange(nominationProcess.Nominations.Select(n => n.Soid));
			var nomination2applicationMap = new Dictionary<string, string>();
			foreach (var application in mgrApplications.GetApplicationList())
				nomination2applicationMap.Add(application.NominationSoid, application.Soid);
			var application2candidateMap = new Dictionary<string, string>();
			foreach (var candidate in mgrCandidates.GetCandidateList())
				application2candidateMap.Add(candidate.ApplicationSoid, candidate.Soid);
			foreach (var process in mgrNominationProcesses.GetNominationProcessList())
			{
				// PROCESS
				var yearProcess = new CommonLayer.Data.Model.NominationProcess.YearlyProcess();
				yearProcess.Soid = process.Soid;
				yearProcess.Year = process.Year;
				yearProcess.NominationStartDate = process.NominationStartOn.HasValue ? process.NominationStartOn.Value.ToString(FORMAT_DATE) : process.NominationStartDate;
				yearProcess.NominationEndDate = process.NominationEndOn.HasValue ? process.NominationEndOn.Value.ToString(FORMAT_DATE) : process.NominationEndDate;
				yearProcess.ApplicationStartDate = process.ApplicationStartOn.HasValue ? process.ApplicationStartOn.Value.ToString(FORMAT_DATE) : process.ApplicationStartDate;
				yearProcess.ApplicationEndDate = process.ApplicationEndOn.HasValue ? process.ApplicationEndOn.Value.ToString(FORMAT_DATE) : process.ApplicationEndDate;
				yearProcess.SelectionPkgDueDate = process.SelectionPkgDueOn.HasValue ? process.SelectionPkgDueOn.Value.ToString(FORMAT_DATE) : process.SelectionPkgDueDate;
				yearProcess.SelectionMtgDate = process.SelectionMtgOn.HasValue ? process.SelectionMtgOn.Value.ToString(FORMAT_DATE) : process.SelectionMtgDate;
				yearProcess.InterviewPkgDueDate = process.InterviewPkgDueOn.HasValue ? process.InterviewPkgDueOn.Value.ToString(FORMAT_DATE) : process.InterviewPkgDueDate;
				yearProcess.InvitationsDueDate = process.InvitationsDueOn.HasValue ? process.InvitationsDueOn.Value.ToString(FORMAT_DATE) : process.InvitationsDueDate;
				yearProcess.InterviewDate = process.InterviewOn.HasValue ? process.InterviewOn.Value.ToString(FORMAT_DATE) : process.InterviewDate;
				yearProcess.DecisionMtgDate = process.DecisionMtgOn.HasValue ? process.DecisionMtgOn.Value.ToString(FORMAT_DATE) : process.DecisionMtgDate;
				yearProcess.NotificationDueDate = process.NotificationDueOn.HasValue ? process.NotificationDueOn.Value.ToString(FORMAT_DATE) : process.NotificationDueDate;
				yearProcess.Interview.Soid = process.Interview.Soid;
				yearProcess.Interview.MPG = process.Interview.MPG;
				yearProcess.Interview.FuelPrice = process.Interview.FuelPrice;
				yearProcess.Interview.MealChoices = process.Interview.MealChoices;
				yearProcess.Interview.TeamCount = process.Interview.TeamCount;
				yearProcess.Interview.Notes = process.Interview.Notes;
				foreach (var team in process.Interview.InterviewTeams)
				{
					var npTeam = new CommonLayer.Data.Model.NominationProcess.InterviewTeam();
					npTeam.Soid = team.Soid;
					npTeam.InterviewSoid = team.InterviewSoid;
					npTeam.Order = team.Order;
					npTeam.Name = team.Name;
					npTeam.Color = team.Color;
					foreach (var interviewer in team.Interviewers)
					{
						var npInterviewer = new CommonLayer.Data.Model.NominationProcess.Interviewer();
						npInterviewer.Soid = interviewer.Soid;
						npInterviewer.MemberSoid = interviewer.MemberSoid;
						npInterviewer.MemberName = interviewer.MemberName;
						npInterviewer.IsTrustee = interviewer.IsTrustee;
						npInterviewer.IsAdvisor = interviewer.IsAdvisor;
						npInterviewer.InterviewTeamSoid = interviewer.InterviewTeamSoid;
						npInterviewer.Meal = interviewer.Meal;
						npInterviewer.Notes = interviewer.Notes;
						npTeam.Interviewers.Add(npInterviewer);
					}
					yearProcess.Interview.InterviewTeams.Add(npTeam);
				}
				foreach (var schedule in process.Interview.Schedules)
				{
					var npSchedule = new CommonLayer.Data.Model.NominationProcess.InterviewSchedule();
					npSchedule.Soid = schedule.Soid;
					npSchedule.InterviewTeamSoid = schedule.InterviewTeamSoid;
					npSchedule.InterviewTeamName = schedule.InterviewTeamName;
					npSchedule.CandidateSoid = schedule.CandidateSoid;
					npSchedule.CandidateName = schedule.CandidateName;
					npSchedule.Time = schedule.Time.HasValue ? schedule.Time.Value.ToString(FORMAT_TIME) : null;
					npSchedule.Present = schedule.Present;
					npSchedule.Notes = schedule.Notes;
					npSchedule.Slot = schedule.Slot;
					npSchedule.GPA = schedule.GPA;
					npSchedule.Rank = schedule.Rank;
					npSchedule.Distance = schedule.Distance;
					yearProcess.Interview.Schedules.Add(npSchedule);
				}
				yearProcess.Interview.StartTime = process.Interview.StartTime;
				mgrNPYearlyProcesses.SaveYearlyProcess(yearProcess);
				// NOMINATIONS > APPLICATIONS > CANDIDATES
				foreach (var nomination in process.Nominations)
				{
					var application = new CommonLayer.Data.Model.Nomination.Application();
					if (nomination2applicationMap.ContainsKey(nomination.Soid))
						application = mgrApplications.GetApplication(nomination2applicationMap[nomination.Soid]);
					var candidate = new CommonLayer.Data.Model.Nomination.Candidate();
					if (!application.Soid.IsNullOrEmpty())
						if (application2candidateMap.ContainsKey(application.Soid))
							candidate = mgrCandidates.GetCandidate(application2candidateMap[application.Soid]);
					var npApplication = new CommonLayer.Data.Model.NominationProcess.Application();
					npApplication.Soid = nomination.Soid;
					npApplication.Year = process.Year;
					npApplication.Notes = nomination.Notes;
					npApplication.Rank = application.Rank;
					npApplication.Username = application.UserName;
					npApplication.Password = application.Password;
					npApplication.Reference = application.Reference;
					npApplication.AccessCode = nomination.AccessCode;
					npApplication.MemberSoid = candidate.MemberSoid;
					npApplication.Outcome = nomination.Outcome;
					npApplication.NameFirst = nomination.NameFirst;
					npApplication.NameMiddle = nomination.NameMiddle;
					npApplication.NameLast = nomination.NameLast;
					npApplication.FullName = nomination.FullName;
					npApplication.AddrStreet = nomination.AddrStreet;
					npApplication.AddrLine2 = nomination.AddrLine2;
					npApplication.AddrCity = nomination.AddrCity;
					npApplication.AddrState = nomination.AddrState;
					npApplication.AddrZipCode = nomination.AddrZipCode;
					npApplication.PhoneNumber = nomination.PhoneNumber;
					npApplication.PhoneType = nomination.PhoneType;
					npApplication.EmailAddress = nomination.EmailAddress;
					npApplication.HasTranscript = nomination.HasTranscript;
					npApplication.GPANonWeighted = nomination.GPANonWeighted;
					npApplication.GPAWeighted = nomination.GPAWeighted;
					npApplication.HasSATScore = nomination.HasSATScore;
					npApplication.SATTotalNoScore = nomination.SATTotalNoScore;
					npApplication.SATCriticalReading = nomination.SATCriticalReading;
					npApplication.SATMath = nomination.SATMath;
					npApplication.SATWriting = nomination.SATWriting;
					npApplication.SATTotal = nomination.SATTotal;
					npApplication.CompositeAct = nomination.CompositeAct;
					npApplication.HasSponsor = !application.MasonicSponsor.IsNullOrEmpty();
					npApplication.HasRecommendation = nomination.HasRecommendation;
					mgrNPApplications.SaveApplication(npApplication);
					var npNomination = new CommonLayer.Data.Model.NominationProcess.Nomination();
					npNomination.Soid = nomination.Soid;
					npNomination.SchoolSoid = nomination.SchoolSoid;
					npNomination.SchoolName = nomination.SchoolName;
					npNomination.SubmittedOn = nomination.SubmittedOn.HasValue ? nomination.SubmittedOn.Value.ToString(FORMAT_DATE) : null;
					npNomination.DocsSentOn = nomination.DocsSentOn.HasValue ? nomination.DocsSentOn.Value.ToString(FORMAT_DATE) : null;
					npNomination.CompletedOn = nomination.CompletedOn.HasValue ? nomination.CompletedOn.Value.ToString(FORMAT_DATE) : null;
					npNomination.RecommendedBy = nomination.RecommendedBy;
					npNomination.CounselorPhoneNumber = nomination.CounselorPhoneNumber;
					npNomination.CounselorEmailAddress = nomination.CounselorEmailAddress;
					npNomination.SchoolTitle = nomination.SchoolTitle;
					npNomination.MasonicSponsor = nomination.MasonicSponsor;
					npNomination.MasonName = nomination.MasonName;
					npNomination.MasonPhoneNumber = nomination.MasonPhoneNumber;
					npNomination.MasonicLodges = nomination.MasonicLodges;
					npNomination.MasonicTitles = nomination.MasonicTitles;
					npNomination.MasonicTie = nomination.MasonicTie;
					mgrNPNominations.SaveNomination(npNomination);
					if (!application.Soid.IsNullOrEmpty())
					{
						var npApplicant = new CommonLayer.Data.Model.NominationProcess.Applicant();
						npApplicant.Soid = nomination.Soid;
						npApplicant.LetterSentOn = application.LetterSentDate;
						npApplicant.StartedOn = application.StartedDate;
						npApplicant.SubmittedOn = application.SubmittedDate;
						npApplicant.CompletedOn = application.CompletedDate;
						npApplicant.RejectedOn = application.RejectedDate;
						npApplicant.ApprovedOn = application.ApprovedDate;
						npApplicant.Status = application.Status;
						if (!application.DocumentSoid.IsNullOrEmpty())
							npApplicant.DocumentSoid.Add(application.DocumentSoid);
						npApplicant.AgreedOn = application.AgreedDate;
						npApplicant.AgreedBy = application.AgreedBy;
						npApplicant.HasIRSReturn = application.HasIRSReturn;
						npApplicant.HasSatAct = application.HasSatAct;
						npApplicant.HasTranscript = application.HasTranscript;
						npApplicant.HasStatement = application.HasStatement;
						npApplicant.HasPicture = application.HasPicture;
						// Self
						npApplicant.ApplicationSelf.Soid = application.ApplicationSelf.Soid;
						npApplicant.ApplicationSelf.Gender = application.ApplicationSelf.Gender ? "M" : "F";
						npApplicant.ApplicationSelf.BirthDate = application.ApplicationSelf.BirthDate.HasValue ? application.ApplicationSelf.BirthDate.Value.ToString(FORMAT_DATE) : application.ApplicationSelf.BirthdayDate;
						npApplicant.ApplicationSelf.BirthPlace = application.ApplicationSelf.BirthPlace;
						npApplicant.ApplicationSelf.Citizenship = application.ApplicationSelf.Citizenship;
						npApplicant.ApplicationSelf.MaritalStatus = application.ApplicationSelf.MaritalStatus;
						npApplicant.ApplicationSelf.GraduationOn = application.ApplicationSelf.GraduationOn.HasValue ? application.ApplicationSelf.GraduationOn.Value.ToString(FORMAT_DATE) : application.ApplicationSelf.GraduationDate;
						npApplicant.ApplicationSelf.University = application.ApplicationSelf.University;
						npApplicant.ApplicationSelf.EnrollmentOn = application.ApplicationSelf.EnrollmentOn.HasValue ? application.ApplicationSelf.EnrollmentOn.Value.ToString(FORMAT_DATE) : application.ApplicationSelf.EnrollmentDate; ;
						npApplicant.ApplicationSelf.Major = application.ApplicationSelf.Major;
						npApplicant.ApplicationSelf.Profession = application.ApplicationSelf.Profession;
						npApplicant.ApplicationSelf.Clubs = application.ApplicationSelf.Clubs;
						npApplicant.ApplicationSelf.StudentBodyOffices = application.ApplicationSelf.StudentBodyOffices;
						npApplicant.ApplicationSelf.MusicAndDrama = application.ApplicationSelf.MusicAndDrama;
						npApplicant.ApplicationSelf.Sports = application.ApplicationSelf.Sports;
						npApplicant.ApplicationSelf.ChurchActivities = application.ApplicationSelf.ChurchActivities;
						npApplicant.ApplicationSelf.Community = application.ApplicationSelf.Community;
						npApplicant.ApplicationSelf.Other = application.ApplicationSelf.Other;
						npApplicant.ApplicationSelf.CoverLetter = application.ApplicationSelf.CoverLetter;
						npApplicant.ApplicationSelf.Job = application.ApplicationSelf.Job;
						npApplicant.ApplicationSelf.JobHrsPerWeek = application.ApplicationSelf.JobHrsPerWeek;
						npApplicant.ApplicationSelf.MasonicRelatives = application.ApplicationSelf.MasonicRelatives;
						npApplicant.ApplicationSelf.Assets = application.ApplicationSelf.Assets;
						npApplicant.ApplicationSelf.AssetDetails = application.ApplicationSelf.AssetDetails;
						npApplicant.ApplicationSelf.Applications = application.ApplicationSelf.Applications;
						npApplicant.ApplicationSelf.ScholarshipGranted = application.ApplicationSelf.ScholarshipGranted;
						npApplicant.ApplicationSelf.ScholarshipAmount = application.ApplicationSelf.ScholarshipAmount;
						npApplicant.ApplicationSelf.ScholarshipRenewable = application.ApplicationSelf.ScholarshipRenewable;
						npApplicant.ApplicationSelf.IsOtherSource = application.ApplicationSelf.IsOtherSource;
						npApplicant.ApplicationSelf.OtherSource = application.ApplicationSelf.OtherSource;
						// Family
						npApplicant.ApplicationFamily.ParentMaritalStatus = application.ApplicationParents.ParentMaritalStatus;
						npApplicant.ApplicationFamily.JointAGI = application.ApplicationParents.JointAGI;
						npApplicant.ApplicationFamily.MoIncWelfare = application.ApplicationParents.MoIncWelfare;
						npApplicant.ApplicationFamily.MoIncAFDC = application.ApplicationParents.MoIncAFDC;
						npApplicant.ApplicationFamily.MoIncPension = application.ApplicationParents.MoIncPension;
						npApplicant.ApplicationFamily.MoIncInvestments = application.ApplicationParents.MoIncInvestments;
						npApplicant.ApplicationFamily.MoIncWorkerComp = application.ApplicationParents.MoIncWorkerComp;
						npApplicant.ApplicationFamily.MoIncChildSupport = application.ApplicationParents.MoIncChildSupport;
						npApplicant.ApplicationFamily.MoIncOther = application.ApplicationParents.MoIncOther;
						npApplicant.ApplicationFamily.MoInOtherDetail = application.ApplicationParents.MoInOtherDetail;
						npApplicant.ApplicationFamily.HomeStatus = application.ApplicationParents.HomeStatus;
						npApplicant.ApplicationFamily.RentOrOwn = application.ApplicationParents.RentOrOwn;
						npApplicant.ApplicationFamily.HomeValue = application.ApplicationParents.HomeValue;
						npApplicant.ApplicationFamily.Mortgage = application.ApplicationParents.Mortgage;
						npApplicant.ApplicationFamily.YearlyContribution = application.ApplicationParents.YearlyContribution;
						npApplicant.ApplicationFamily.NeedComment = application.ApplicationParents.NeedComment;
						// Parent 1
						npApplicant.ApplicationParent1.Relationship = application.ApplicationParents.FatherRelationship;
						npApplicant.ApplicationParent1.Name = application.ApplicationParents.FatherName;
						npApplicant.ApplicationParent1.BirthPlace = application.ApplicationParents.FatherBirthPlace;
						npApplicant.ApplicationParent1.IsUS = application.ApplicationParents.FatherIsUS;
						npApplicant.ApplicationParent1.Citizenship = application.ApplicationParents.FatherCitizenship;
						npApplicant.ApplicationParent1.AddrStreet = application.ApplicationParents.FatherAddrStreet;
						npApplicant.ApplicationParent1.AddrCity = application.ApplicationParents.FatherAddrCity;
						npApplicant.ApplicationParent1.AddrState = application.ApplicationParents.FatherAddrState;
						npApplicant.ApplicationParent1.AddrZip = application.ApplicationParents.FatherAddrZip;
						npApplicant.ApplicationParent1.PhoneNumber = application.ApplicationParents.FatherPhoneNumber;
						npApplicant.ApplicationParent1.Profession = application.ApplicationParents.FatherProfession;
						npApplicant.ApplicationParent1.AGI = application.ApplicationParents.FatherAGI;
						npApplicant.ApplicationParent1.Supports = application.ApplicationParents.FatherSupports;
						npApplicant.ApplicationParent1.SupportAmount = application.ApplicationParents.FatherSupportAmount;
						npApplicant.ApplicationParent1.SignedOn = application.ApplicationParents.FatherSignDate;
						npApplicant.ApplicationParent1.SignedName = application.ApplicationParents.FatherSignedName;
						// Parent 2
						npApplicant.ApplicationParent2.Relationship = application.ApplicationParents.MotherRelationship;
						npApplicant.ApplicationParent2.Name = application.ApplicationParents.MotherName;
						npApplicant.ApplicationParent2.BirthPlace = application.ApplicationParents.MotherBirthPlace;
						npApplicant.ApplicationParent2.IsUS = application.ApplicationParents.MotherIsUS;
						npApplicant.ApplicationParent2.Citizenship = application.ApplicationParents.MotherCitizenship;
						npApplicant.ApplicationParent2.AddrStreet = application.ApplicationParents.MotherAddrStreet;
						npApplicant.ApplicationParent2.AddrCity = application.ApplicationParents.MotherAddrCity;
						npApplicant.ApplicationParent2.AddrState = application.ApplicationParents.MotherAddrState;
						npApplicant.ApplicationParent2.AddrZip = application.ApplicationParents.MotherAddrZip;
						npApplicant.ApplicationParent2.PhoneNumber = application.ApplicationParents.MotherPhoneNumber;
						npApplicant.ApplicationParent2.Profession = application.ApplicationParents.MotherProfession;
						npApplicant.ApplicationParent2.AGI = application.ApplicationParents.MotherAGI;
						npApplicant.ApplicationParent2.Supports = application.ApplicationParents.MotherSupports;
						npApplicant.ApplicationParent2.SupportAmount = application.ApplicationParents.MotherSupportAmount;
						npApplicant.ApplicationParent2.SignedOn = application.ApplicationParents.MotherSignDate;
						npApplicant.ApplicationParent2.SignedName = application.ApplicationParents.MotherSignedName;
						// Dependents
						foreach (var dependent in application.ApplicationDependents)
						{
							var npDependent = new CommonLayer.Data.Model.NominationProcess.ApplicationDependent();
							npDependent.FullName = dependent.FullName;
							npDependent.Relationship = dependent.Relationship;
							npDependent.BirthYear = dependent.BirthYear;
							npDependent.Parent1Degree = dependent.FatherDegree;
							npDependent.Parent2Degree = dependent.MotherDegree;
							npDependent.Comment = dependent.Comment;
							npApplicant.ApplicationDependents.Add(npDependent);
						}
						mgrNPApplicants.SaveApplicant(npApplicant);
						if (!candidate.Soid.IsNullOrEmpty())
						{
							var npCandidate = new CommonLayer.Data.Model.NominationProcess.Candidate();
							npCandidate.Soid = candidate.Soid;
							npCandidate.ApprovedOn = candidate.ApprovedOn.HasValue ? candidate.ApprovedOn.Value.ToString(FORMAT_DATE) : candidate.ApprovedDate;
							npCandidate.AlternateOn = candidate.AlternateOn.HasValue ? candidate.AlternateOn.Value.ToString(FORMAT_DATE) : candidate.AlternateDate;
							npCandidate.RejectedOn = candidate.RejectedOn.HasValue ? candidate.RejectedOn.Value.ToString(FORMAT_DATE) : candidate.RejectedDate;
							npCandidate.Status = candidate.Status;
							npCandidate.Slot = candidate.Slot;
							npCandidate.InterviewerNames = candidate.InterviewerNames;
							npCandidate.InterviewTime = candidate.InterviewTime.ToString(FORMAT_TIME);
							npCandidate.Distance = candidate.Distance;
							npCandidate.TravelCost = candidate.TravelCost;
							npCandidate.Tolls = candidate.Tolls;
							npCandidate.Hotel = candidate.Hotel;
							npCandidate.Payment = candidate.Payment;
							npCandidate.Meal = candidate.Meal;
							npCandidate.Notes = candidate.Notes;
							npCandidate.Present = candidate.Present;
							npCandidate.Decision = candidate.Decision;
							foreach (var guest in candidate.Guests)
							{
								var npGuest = new CommonLayer.Data.Model.NominationProcess.CandidateGuest();
								npGuest.CandidateSoid = guest.CandidateSoid;
								npGuest.Relationship = guest.Relationship;
								npGuest.Meal = guest.Meal;
								npGuest.Notes = guest.Notes;
								npCandidate.Guests.Add(npGuest);
							}
							mgrNPCandidates.SaveCandidate(npCandidate);
						}
					}
				}
			}
		}
	}
}
