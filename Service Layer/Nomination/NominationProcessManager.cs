using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using static NCSF.Portal.CommonLayer.Data.Model.Nomination.NominationProcess;

namespace NCSF.Portal.ServiceLayer.Nomination
{
	public partial class NominationProcessManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.NominationProcess CreateProcess(int year)
		{
			var process = GetNominationProcessList().FirstOrDefault(p => p.Year == year);
			if (process == null)
			{
				process = new CommonLayer.Data.Model.Nomination.NominationProcess();
				process.Year = year;
			}
			process.ApplicationStartOn = new DateTime(year, 1, 1);
			process.ApplicationEndOn = new DateTime(year, 1, 1);
			process.DecisionMtgOn = new DateTime(year, 1, 1);
			process.InterviewOn = new DateTime(year, 1, 1);
			process.InterviewPkgDueOn = new DateTime(year, 1, 1);
			process.InvitationsDueOn = new DateTime(year, 1, 1);
			process.NominationEndOn = new DateTime(year, 1, 1);
			process.NominationStartOn = new DateTime(year, 1, 1);
			process.NotificationDueOn = new DateTime(year, 1, 1);
			process.SelectionMtgOn = new DateTime(year, 1, 1);
			process.SelectionPkgDueOn = new DateTime(year, 1, 1);
			process.Soid = SaveNominationProcess(process);
			return process;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.NominationProcess GetProcess(int year)
		{
			var process = GetNominationProcessList().FirstOrDefault(p => p.Year == year);
			if (process == null)
				process = CreateProcess(year);
			return process;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.NominationProcess GetCurrentProcess()
		{
			int year = DateTime.Today.AddMonths(2).Year;
			var process = GetProcess(year);
			return process;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="username"></param>
		/// <param name="applicationSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateCurrentProcess(string userSoid, string username, string applicationSoid, string fieldName, string data)
		{
			UpdateResult updateResult = null;
			var process = GetCurrentProcess();
			switch (fieldName)
			{
				case "MPG":
				case "FuelPrice":
				case "TeamCount":
				case "MealChoices":
				case "Notes":
					updateResult = process.UpdateInterviewParameter(userSoid, username, fieldName, data);
					break;
				default:
					updateResult = process.Update(userSoid, username, fieldName, data);
					break;
			}
			if (updateResult.Changed)
				SaveNominationProcess(process);
			return updateResult;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <returns></returns>
		public List<CalendarDay> GetCalendar(int year)
		{
			var calendar = new Calendar(year);
			SetEventsOnCalendar(calendar);
			return calendar.Agenda;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="date"></param>
		/// <param name="calendar"></param>
		/// <returns></returns>
		private CalendarDay GetDay(DateTime date, Calendar calendar)
		{
			return calendar.Agenda.FirstOrDefault(d => d.MonthDays[date.Month] == date.Day);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="calendar"></param>
		public void SetEventsOnCalendar(Calendar calendar)
		{
			var mgrProcesses = new NominationProcessManager();
			var process = mgrProcesses.GetProcess(calendar.Year);
			DateTime date = new DateTime(calendar.Year, 1, 1);
			do
			{
				CalendarDay calendarDate = GetDay(date, calendar);
				if (process.NominationStartOn.HasValue && date >= process.NominationStartOn.Value.Date && date <= process.NominationEndOn.Value.Date)
				{ calendarDate.EventTypes[date.Month] += 1; calendarDate.EventLabels[date.Month] = "Nomination Period"; }
				if (process.ApplicationStartOn.HasValue && date >= process.ApplicationStartOn.Value.Date && date <= process.ApplicationEndOn.Value.Date)
				{ calendarDate.EventTypes[date.Month] += 2; calendarDate.EventLabels[date.Month] = "Application Period"; }
				if (process.SelectionPkgDueOn.HasValue && date == process.SelectionPkgDueOn.Value.Date)
				{ calendarDate.EventTypes[date.Month] = 4; calendarDate.EventLabels[date.Month] = "Selection Package"; }
				if (process.SelectionMtgOn.HasValue && date == process.SelectionMtgOn.Value.Date)
				{ calendarDate.EventTypes[date.Month] = 8; calendarDate.EventLabels[date.Month] = "Selection Meeting"; }
				if (process.InterviewPkgDueOn.HasValue && date == process.InterviewPkgDueOn.Value.Date)
				{ calendarDate.EventTypes[date.Month] = 4; calendarDate.EventLabels[date.Month] = "Interview Package"; }
				if (process.InvitationsDueOn.HasValue && date == process.InvitationsDueOn.Value.Date)
				{ calendarDate.EventTypes[date.Month] = 4; calendarDate.EventLabels[date.Month] = "Interview Invitations"; }
				if (process.InterviewOn.HasValue && date == process.InterviewOn.Value.Date)
				{ calendarDate.EventTypes[date.Month] = 8; calendarDate.EventLabels[date.Month] = "Interview (event)"; }
				if (process.DecisionMtgOn.HasValue && date == process.DecisionMtgOn.Value.Date)
				{ calendarDate.EventTypes[date.Month] = 8; calendarDate.EventLabels[date.Month] = "Decision Meeting"; }
				if (process.NotificationDueOn.HasValue && date == process.NotificationDueOn.Value.Date)
				{ calendarDate.EventTypes[date.Month] = 4; calendarDate.EventLabels[date.Month] = "Notification Package"; }
				date = date.AddDays(1);
			}
			while (date <= process.NotificationDueOn);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.NominationProcess GetNominationProcess(int year)
		{
			var process = GetNominationProcessList().FirstOrDefault(p => p.Year == year);
			if (process == null)
				process = CreateProcess(year);
			return process;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateNomination(int year, string nominationSoid, string fieldName, string data)
		{
			var process = GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			var update = new UpdateResult();
			update.Data = data;
			update.Display = data;
			update.Soid = nominationSoid;
			update.FieldName = fieldName;
			update.Value = Convert.ToString(nomination.GetValue(fieldName));
			switch (fieldName)
			{
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_ADDRCITY: update.Changed = (nomination.AddrCity != data.Trim()); nomination.AddrCity = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_ADDRLINE2: update.Changed = (nomination.AddrLine2 != data.Trim()); nomination.AddrLine2 = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_ADDRSTATE: update.Changed = (nomination.AddrState != data); nomination.AddrState = data; break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_ADDRSTREET: update.Changed = (nomination.AddrStreet != data.Trim()); nomination.AddrStreet = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_ADDRZIP: update.Changed = (nomination.AddrZip != data.ToZipCode()); nomination.AddrZip = data.ToZipCode(); update.Display = data.ToZipCode(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_COMPOSITEACT: update.Changed = (nomination.CompositeAct != int.Parse(data)); nomination.CompositeAct = int.Parse(data); update.Display = nomination.CompositeAct.ToString("0"); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_COUNSELORPHONENUMBER: update.Changed = (nomination.CounselorPhoneNumber != data.ToPhoneNumber()); nomination.CounselorPhoneNumber = data.ToPhoneNumber(); update.Display = data.ToPhoneNumber(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_COUNSELOREMAILADDRESS: update.Changed = (nomination.CounselorEmailAddress != data.ToEmailAddress()); nomination.CounselorEmailAddress = data.ToEmailAddress(); update.Display = data.ToEmailAddress(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_EMAILADDRESS: update.Changed = (nomination.EmailAddress != data.ToEmailAddress()); nomination.EmailAddress = data.ToEmailAddress(); update.Display = data.ToEmailAddress(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_GPANONWEIGHTED: update.Changed = (nomination.GPANonWeighted != float.Parse(data)); nomination.GPANonWeighted = float.Parse(data); update.Display = nomination.GPANonWeighted.ToString("0.0000"); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_GPAWEIGHTED: update.Changed = (nomination.GPAWeighted != float.Parse(data)); nomination.GPAWeighted = float.Parse(data); update.Display = nomination.GPAWeighted.ToString("0.0000"); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_NAMEFIRST: update.Changed = (nomination.NameFirst != data.Trim()); nomination.NameFirst = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_NAMELAST: update.Changed = (nomination.NameLast != data.Trim()); nomination.NameLast = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_NAMEMIDDLE: update.Changed = (nomination.NameMiddle != data.Trim()); nomination.NameMiddle = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_PHONENUMBER: update.Changed = (nomination.PhoneNumber != data.ToPhoneNumber()); nomination.PhoneNumber = data.ToPhoneNumber(); update.Display = data.ToPhoneNumber(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_PHONETYPE: update.Changed = (nomination.PhoneType != data); nomination.PhoneType = data; update.Display = data; break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_RECOMMENDEDBY: update.Changed = (nomination.RecommendedBy != data.Trim()); nomination.RecommendedBy = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_SATCRITICALREADING: update.Changed = (nomination.SATCriticalReading != int.Parse(data)); nomination.SATCriticalReading = int.Parse(data); update.Display = nomination.SATCriticalReading.ToString("0"); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_SATMATH: update.Changed = (nomination.SATMath != int.Parse(data)); nomination.SATMath = int.Parse(data); update.Display = nomination.SATMath.ToString("0"); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_SATTOTAL: update.Changed = (nomination.SATTotal != int.Parse(data)); nomination.SATTotal = int.Parse(data); update.Display = nomination.SATTotal.ToString("0"); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_SATTOTALNOSCORE: update.Changed = (nomination.SATTotalNoScore != bool.Parse(data)); nomination.SATTotalNoScore = bool.Parse(data); update.Display = nomination.SATTotal.ToString(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_SATWRITING: update.Changed = (nomination.SATWriting != int.Parse(data)); nomination.SATWriting = int.Parse(data); update.Display = nomination.SATWriting.ToString("0"); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_SCHOOLTITLE: update.Changed = (nomination.SchoolTitle != data.Trim()); nomination.SchoolTitle = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_SCHOOLNAME: update.Changed = (nomination.SchoolName != data.Trim()); nomination.SchoolName = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_MASONICSPONSOR: update.Changed = (nomination.MasonicSponsor != data.Trim()); nomination.MasonicSponsor = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_MASONNAME: update.Changed = (nomination.MasonName != data.Trim()); nomination.MasonName = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_MASONPHONENUMBER: update.Changed = (nomination.MasonPhoneNumber != data.Trim()); nomination.MasonPhoneNumber = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_MASONICLODGES: update.Changed = (nomination.MasonicLodges != data.Trim()); nomination.MasonicLodges = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_MASONICTIE: update.Changed = (nomination.MasonicTie != data.Trim()); nomination.MasonicTie = data.Trim(); update.Display = data.Trim(); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_MASONICTITLES: update.Changed = (nomination.MasonicTitles != data.Trim()); nomination.MasonicTitles = data.Trim(); update.Display = data.Trim(); break;

				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_SUBMITTEDON: update.SetDateTimeNull(data, fieldName, nomination); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_COMPLETEDON: update.SetDateTimeNull(data, fieldName, nomination); break;
				case CommonLayer.Data.Model.Nomination.Nomination.FIELD_DOCSSENTON: update.SetDateTimeNull(data, fieldName, nomination); break;
			}
			if (update.Changed)
				SaveNominationProcess(process);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		public void SubmitNomination(int year, string nominationSoid)
		{
			var process = GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			if (nomination == null)
				return;
			nomination.SubmittedOn = DateTime.UtcNow;
			SaveNominationProcess(process);
			var mgrSchools = new SchoolManager();
			var school = mgrSchools.GetSchool(nomination.SchoolSoid);
			var student = school.Students.FirstOrDefault(s => s.Soid == nomination.Soid);
			if (student != null)
			{
				student.Status = "Nomination Submitted";
				mgrSchools.SaveSchool(school);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.Nomination RevertNomination(int year, string nominationSoid)
		{
			var process = GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			if (nomination == null)
				return null;
			nomination.SubmittedOn = null;
			nomination.CompletedOn = null;
			SaveNominationProcess(process);
			return nomination;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="flag"></param>
		public void ToggleNominationFlag(int year, string nominationSoid, string flag)
		{
			var process = GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			if (nomination == null)
				return;
			switch (flag)
			{
				case "Completed":
					nomination.CompletedOn = (nomination.CompletedOn.HasValue ? (DateTime?)null : DateTime.UtcNow);
					if (nomination.SchoolSoid != null)
					{
						var mgrSchools = new SchoolManager();
						var school = mgrSchools.GetSchool(nomination.SchoolSoid);
						var student = school.Students.FirstOrDefault(s => s.Soid == nomination.Soid);
						if (student != null)
						{
							if (nomination.CompletedOn.HasValue)
								student.Status = "Nomination Completed";
							else
								student.Status = "Nomination Submitted";
							mgrSchools.SaveSchool(school);
						}
					}
					break;
			}
			SaveNominationProcess(process);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		public void AdjustNominations(int year)
		{
			var process = GetNominationProcess(year);
			foreach (var nomination in process.Nominations)
			{
				if (nomination.Password.IsNullOrEmpty())
					nomination.Password = Guid.NewGuid().ToString().Substring(0, 8).Base64Encode();
				if (nomination.AccessCode.IsNullOrEmpty())
					nomination.AccessCode = Guid.NewGuid().ToString();
			}
			SaveNominationProcess(process);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="username"></param>
		/// <param name="userSoid"></param>
		/// <returns></returns>
		public string CopyToApplication(int year, string nominationSoid, string username, string userSoid)
		{
			var process = GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			if (nomination == null)
				return null;
			var mgrApplications = new ApplicationManager();
			var application = mgrApplications.GetApplicationList().FirstOrDefault(a => a.NominationSoid == nominationSoid);
			if (application == null)
			{
				application = new CommonLayer.Data.Model.Nomination.Application();
				application.CreatedOn = DateTime.UtcNow;
				application.CreatedBy = username;
				application.CreatedID = userSoid;
				application.Year = process.Year;
				application.NominationProcessSoid = process.Soid;
				application.NominationSoid = nomination.Soid;
				application.NameFirst = nomination.NameFirst;
				application.NameLast = nomination.NameLast;
				application.NameMiddle = nomination.NameMiddle;
				application.AddrStreet = nomination.AddrStreet;
				application.AddrLine2 = nomination.AddrLine2;
				application.AddrCity = nomination.AddrCity;
				application.AddrState = nomination.AddrState;
				application.AddrZip = nomination.AddrZip;
				application.PhoneNumber = nomination.PhoneNumber;
				application.PhoneType = nomination.PhoneType;
				application.EmailAddress = nomination.EmailAddress.ToEmailAddress();
				if (nomination.EmailAddress == null)
					application.UserName = string.Format("{0}@ncsfscholarships.org", nomination.NameFirst.ToLower());
				else
					application.UserName = nomination.EmailAddress.ToEmailAddress();
				application.GPANonWeighted = nomination.GPANonWeighted;
				application.GPAWeighted = nomination.GPAWeighted;
				if (nomination.Password.IsNullOrEmpty())
					application.Password = Guid.NewGuid().ToString().Substring(0, 8).Base64Encode();
				else
					application.Password = nomination.Password;
				application.Reference = Guid.NewGuid();
				if (nomination.MasonicSponsor.IsNullOrEmpty())
				{
					application.SchoolName = nomination.SchoolName;
					application.SchoolSoid = nomination.SchoolSoid;
				}
				else
				{
					application.MasonicSponsor = nomination.MasonName;
				}
			}
			else
			{
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_NAMEFIRST, nomination.NameFirst);
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_NAMELAST, nomination.NameLast);
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_NAMEMIDDLE, nomination.NameMiddle);
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_ADDRSTREET, nomination.AddrStreet);
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_ADDRLINE2, nomination.AddrLine2);
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_ADDRCITY, nomination.AddrCity);
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_ADDRSTATE, nomination.AddrState);
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_ADDRZIP, nomination.AddrZip);
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_PHONENUMBER, nomination.PhoneNumber);
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_PHONETYPE, nomination.PhoneType);
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_EMAILADDRESS, nomination.EmailAddress);
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_GPANONWEIGHTED, nomination.GPANonWeighted.ToString());
				application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_GPAWEIGHTED, nomination.GPAWeighted.ToString());
				if (nomination.MasonicSponsor.IsNullOrEmpty())
				{
					application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_SCHOOLNAME, nomination.SchoolName);
					application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_SCHOOLSOID, nomination.SchoolSoid);
					application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_MASONICSPONSOR, null);
				}
				else
				{
					application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_MASONICSPONSOR, nomination.MasonName);
					application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_SCHOOLNAME, null);
					application.Update(username, userSoid, CommonLayer.Data.Model.Nomination.Application.FIELD_SCHOOLSOID, null);
				}
			}
			mgrApplications.SaveApplication(application);
			return application.Soid;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="docsSentOn"></param>
		public void SetDocsSentOn(int year, DateTime docsSentOn)
		{
			var process = GetNominationProcess(year);
			foreach (var nomination in process.Nominations.Where(n => n.CompletedOn.HasValue && !n.DocsSentOn.HasValue))
			{
				nomination.DocsSentOn = docsSentOn;
			}
			SaveNominationProcess(process);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateInterview(int year, string fieldName, string data)
		{
			var process = GetNominationProcess(year);
			var interview = process.Interview;
			var update = new UpdateResult();
			fieldName = fieldName.Split('-').First();
			update.Data = data;
			update.Display = data;
			update.Soid = process.Soid;
			update.FieldName = fieldName;
			switch (fieldName)
			{
				case CommonLayer.Data.Model.Nomination.Interview.FIELD_MPG: update.SetFloatValue(data, fieldName, interview, "0.00"); break;
				case CommonLayer.Data.Model.Nomination.Interview.FIELD_FUELPRICE: update.SetFloatValue(data, fieldName, interview, "0.000"); break;
				case CommonLayer.Data.Model.Nomination.Interview.FIELD_TEAMCOUNT:
					update.SetIntValue(data, fieldName, interview);
					interview.InterviewTeams.RemoveAll(x => x.Soid.Length == 24);
					SaveNominationProcess(process);
					AdjustTeamCount(year);
					process = GetNominationProcess(year);
					break;
				case CommonLayer.Data.Model.Nomination.Interview.FIELD_MEALCHOICES:
					string[] choices = data.Split(';');
					data = string.Join(";", choices.Select(c => c.Trim()));
					update.Changed = interview.MealChoices != data;
					interview.MealChoices = data;
					update.Display = data;
					break;
				case CommonLayer.Data.Model.Nomination.Interview.FIELD_NOTES: update.Changed = (interview.Notes != data); interview.Notes = data; update.Display = data; break;
			}
			if (update.Changed)
				SaveNominationProcess(process);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="nomination"></param>
		/// <returns></returns>
		public string CreateMasonicNomination(CommonLayer.Data.Model.Nomination.Nomination nomination)
		{
			nomination.CreatedOn = DateTime.UtcNow;
			nomination.SubmittedOn = DateTime.UtcNow;
			nomination.AddrState = "CA";
			var process = GetCurrentProcess();
			process.Nominations.Add(nomination);
			SaveNominationProcess(process);
			process = GetCurrentProcess();
			return process.Nominations.Last().Soid;
		}

		/// <summary>
		/// Adds a team to the list of interview teams
		/// </summary>
		public void AddInterviewTeam(int year)
		{
			var process = GetNominationProcess(year);
			var interview = process.Interview;
			var team = new CommonLayer.Data.Model.Nomination.InterviewTeam();
			int order = 0;
			if (interview.InterviewTeams.Any())
				order = interview.InterviewTeams.Max(t => t.Order);
			team.Order = order++;
			team.Name = string.Format("Team {0:00}", order);
			interview.InterviewTeams.Add(team);
			SaveNominationProcess(process);
		}

		/// <summary>
		/// Creates all the teams
		/// </summary>
		public void AdjustTeamCount(int year)
		{
			var process = GetNominationProcess(year);
			var interview = process.Interview;
			int order = 0;
			if (interview.InterviewTeams.Any())
				order = interview.InterviewTeams.Max(t => t.Order);
			while (interview.InterviewTeams.Count() < interview.TeamCount)
			{
				var team = new CommonLayer.Data.Model.Nomination.InterviewTeam();
				team.Order = order++;
				team.Name = string.Format("Team {0:00}", order);
				interview.InterviewTeams.Add(team);
			}
			SaveNominationProcess(process);
		}

		/// <summary>
		/// Deletes an interview team
		/// </summary>
		/// <param name="interviewTeamSoid"></param>
		public void DeleteInterviewTeam(int year, string interviewTeamSoid)
		{
			var process = GetNominationProcess(year);
			var interview = process.Interview;
			var team = interview.InterviewTeams.FirstOrDefault(t => t.Soid == interviewTeamSoid);
			if (team == null)
				return;
			interview.InterviewTeams.Remove(team);
			SaveNominationProcess(process);
		}

		/// <summary>
		/// Deletes Nomination
		/// </summary>
		/// <param name="interviewTeamSoid"></param>
		public void DeleteNomination(int year, string nominationSoid)
		{
			var process = GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			process.Nominations.Remove(nomination);
			SaveNominationProcess(process);
		}

		/// <summary>
		/// Adds a member to the team as an interviewer
		/// </summary>
		/// <param name="interviewTeamSoid"></param>
		/// <param name="memberSoid"></param>
		/// <param name="memberName"></param>
		public void AddInterviewer(List<CommonLayer.Data.API.Nomination.TeamMembers> interviewTeams)
		{
			int year = DateTime.Today.AddMonths(2).Year;
			var process = GetNominationProcess(year);
			process.Interview.InterviewTeams.Clear();
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			foreach (var interviewTeam in interviewTeams)
			{
				var team = new CommonLayer.Data.Model.Nomination.InterviewTeam();
				team.Soid = interviewTeam.TeamSoid;
				team.Name = $"Team #{process.Interview.InterviewTeams.Count + 1}";
				foreach (var memberSoid in interviewTeam.MemberSoidList)
				{
					var member = mgrMembers.GetMember(memberSoid);
					var interviewer = new CommonLayer.Data.Model.Nomination.Interviewer();
					interviewer.InterviewTeamSoid = interviewTeam.TeamSoid;
					interviewer.Soid = memberSoid;
					interviewer.IsAdvisor = member.IsAdvisor;
					interviewer.IsTrustee = member.IsTrustee;
					interviewer.MemberName = member.NameFull;
					interviewer.MemberSoid = memberSoid;
					team.Interviewers.Add(interviewer);
				}
				process.Interview.InterviewTeams.Add(team);
			}
			SaveNominationProcess(process);
		}

		/// <summary>
		/// Removes an interviewer from a team
		/// </summary>
		/// <param name="interviewTeamSoid"></param>
		/// <param name="soid"></param>
		public string DeleteInterviewer(string interviewTeamSoid, string soid)
		{
			int year = DateTime.Today.AddMonths(2).Year;
			var process = GetNominationProcess(year);
			var interview = process.Interview;
			var team = interview.InterviewTeams.FirstOrDefault(t => t.Soid == interviewTeamSoid);
			if (team == null)
				throw new Exception("Team not found");
			var interviewer = team.Interviewers.FirstOrDefault(i => i.Soid == soid || i.MemberSoid == soid);
			if (interviewer == null)
				throw new Exception("Interviewer not found");
			team.Interviewers.Remove(interviewer);
			SaveNominationProcess(process);
			return string.Format("{0} has been removed from {1}", interviewer.MemberName, team.Name);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		public void ResetSchedule(int year)
		{
			var process = GetNominationProcess(year);
			var interview = process.Interview;
			interview.Schedules.Clear();
			var mgrCandidates = new CandidateManager();
			foreach (var candidate in mgrCandidates.GetCandidateList())
			{
				candidate.InterviewerNames = null;
				candidate.InterviewTime = process.InterviewOn.Value.Date;
				candidate.Slot = 0;
				mgrCandidates.SaveCandidate(candidate);
			}
			SaveNominationProcess(process);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		public void Resynch(int year)
		{
			var process = GetNominationProcess(year);
			var interview = process.Interview;
			var mgrCandidates = new CandidateManager();
			Dictionary<string, string> teamsMap = new Dictionary<string, string>();
			int order = 0;
			foreach (var team in interview.InterviewTeams)
			{
				team.Order = order++;
				team.Name = string.Format("Team {0:00}", order);
				teamsMap.Add(team.Soid, $"{team.Name} - {string.Join(", ", team.Interviewers.Select(i => i.MemberName))}");
			}
			foreach (var schedule in interview.Schedules)
			{
				schedule.InterviewTeamName = teamsMap[schedule.InterviewTeamSoid];
				if (schedule.CandidateSoid != null)
				{
					var candidate = mgrCandidates.GetCandidate(schedule.CandidateSoid);
					candidate.InterviewerNames = null;
					candidate.InterviewTime = process.InterviewOn.Value.Date;
					candidate.InterviewerNames = teamsMap[schedule.InterviewTeamSoid];
					candidate.Slot = schedule.Slot;
					candidate.InterviewTime = (schedule.Time.HasValue ? schedule.Time.Value.AddHours(1) : new DateTime());
					candidate.InterviewTimestamp = (schedule.Time.HasValue ? schedule.Time.Value.AddHours(1).ToString("HH:mm") : "");
					mgrCandidates.SaveCandidate(candidate);
					schedule.CandidateName = candidate.FullName;
					schedule.Distance = (int)candidate.Distance;
					schedule.Rank = candidate.Rank;
					schedule.GPA = candidate.GPANonWeighted;
				}
			}
			SaveNominationProcess(process);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <exception cref="Exception"></exception>
		public void CreateSchedule(int year)
		{
			ResetSchedule(year);
			var process = GetNominationProcess(year);
			var interview = process.Interview;
			int teamCount = interview.TeamCount;
			Dictionary<string, string> teamsMap = new Dictionary<string, string>();
			foreach (var team in interview.InterviewTeams)
			{
				teamsMap.Add(team.Soid, string.Format("{0} - {1}", team.Name, string.Join(", ", team.Interviewers.Select(i => i.MemberName))));
			}

			if (!process.InterviewOn.HasValue)
				throw new Exception("Interview Date not set");
			// Preparing all the slots
			DateTime start = process.InterviewOn.Value.Date.AddHours(8);
			int j = 0;
			int k = 1; // direction : +1 or -1
			int l = 1; // row index as 30 minutes slice
			var teams = interview.InterviewTeams.ToList();
			for (int i = 0; i < 9 * teamCount; i++) // 9 time slots between 08:00 and 12:30
			{
				var interviewSchedule = new CommonLayer.Data.Model.Nomination.InterviewSchedule();
				interviewSchedule.Time = start;
				interviewSchedule.InterviewTeamSoid = teams[j++].Soid;
				interviewSchedule.InterviewTeamName = teamsMap[interviewSchedule.InterviewTeamSoid];
				if (k > 0)
					interviewSchedule.Slot = i + 1;
				else
					interviewSchedule.Slot = l * teams.Count - j + 1;
				interview.Schedules.Add(interviewSchedule);
				if (j >= teams.Count)
				{
					j = 0;
					start = start.AddMinutes(30);
					l++;
					k = -k;
				}
			}
			SaveNominationProcess(process);

			process = GetNominationProcess(year);
			interview = process.Interview;
			// Building the schedule
			// we will divide the candidates into 3 groups as Far, Near and Medium...
			// each group will have a number of candidates rounded up to the closed multiple of the batch size
			// the batch side is 2 * the team count, so that we can fill an odd number of lines in the schema and keep the average SAT approximately equal
			// we will do schedule only the candidates that were approved (not the Under Achievers, which go to a special schedule)
			var mgrCandidates = new CandidateManager();
			var qryApproved = mgrCandidates.GetCandidateList();
			int candidateCount = qryApproved.Count();
			int batchSize = (teamCount) * 2;
			// far
			int farCount = qryApproved.Count(c => c.Distance >= 150);
			int batchFarCount = (farCount - 1) / batchSize + 1;
			int candidateFarCount = batchFarCount * batchSize;
			// near
			int nearCount = qryApproved.Count(c => c.Distance < 50);
			int batchNearCount = (nearCount - 1) / batchSize + 1;
			int candidateNearCount = batchNearCount * batchSize;
			// medium
			int candidateMediumCount = candidateCount - candidateFarCount - batchNearCount;
			// here we should check that none of these is negative
			int slot = 0;
			decimal limitFar = 150m;
			decimal limitNear = 0m;
			// assign slots to the far candidates
			var qryFarCandidates = qryApproved.OrderByDescending(c => c.Distance).Take(candidateFarCount);
			foreach (var candidate in qryFarCandidates.OrderBy(c => c.Rank))
			{
				slot++;
				//if (slot % teamCount == 0 && (slot / teamCount) % 2 == 1)
				//	slot = slot + 2;
				limitFar = Math.Min(limitFar, (int)candidate.Distance);
				var interviewSchedule = interview.Schedules.First(isch => isch.Slot == slot);
				interviewSchedule.CandidateSoid = candidate.Soid;
				interviewSchedule.CandidateName = candidate.FullName;
				interviewSchedule.Rank = candidate.Rank;
				interviewSchedule.GPA = candidate.GPANonWeighted;
				interviewSchedule.Distance = (int)candidate.Distance;
				candidate.InterviewerNames = teamsMap[interviewSchedule.InterviewTeamSoid];
				candidate.InterviewTime = interviewSchedule.Time.Value;
				candidate.Slot = slot;
				mgrCandidates.SaveCandidate(candidate);
			}
			// assign slots to the near candidates
			var qryNearCandidates = qryApproved.OrderBy(c => c.Distance).Take(candidateNearCount);
			foreach (var candidate in qryNearCandidates.OrderBy(c => c.Rank))
			{
				slot++;
				//if (slot % teamCount == 0 && (slot / teamCount) % 2 == 1)
				//	slot = slot + 2;
				limitNear = Math.Max(limitNear, (int)candidate.Distance);
				var interviewSchedule = interview.Schedules.First(isch => isch.Slot == slot);
				interviewSchedule.CandidateSoid = candidate.Soid;
				interviewSchedule.CandidateName = candidate.FullName;
				interviewSchedule.Rank = candidate.Rank;
				interviewSchedule.GPA = candidate.GPANonWeighted;
				interviewSchedule.Distance = (int)candidate.Distance;
				candidate.InterviewerNames = teamsMap[interviewSchedule.InterviewTeamSoid];
				candidate.InterviewTime = interviewSchedule.Time.Value;
				candidate.Slot = slot;
				mgrCandidates.SaveCandidate(candidate);
			}
			// assign slots to the medium candidates
			var qryMediumCandidates = qryApproved.Where(c => (int)c.Distance > limitNear && (int)c.Distance < limitFar);
			foreach (var candidate in qryMediumCandidates.OrderByDescending(c => c.GPANonWeighted))
			{
				slot++;
				//if (slot % teamCount == 0 && (slot / teamCount) % 2 == 1)
				//	slot = slot + 2;
				var interviewSchedule = interview.Schedules.FirstOrDefault(isch => isch.Slot == slot);
				if (interviewSchedule == null)
					continue;
				interviewSchedule.CandidateSoid = candidate.Soid;
				interviewSchedule.CandidateName = candidate.FullName;
				interviewSchedule.Rank = candidate.Rank;
				interviewSchedule.GPA = candidate.GPANonWeighted;
				interviewSchedule.Distance = (int)candidate.Distance;
				candidate.InterviewerNames = teamsMap[interviewSchedule.InterviewTeamSoid];
				candidate.InterviewTime = interviewSchedule.Time.Value;
				candidate.Slot = slot;
				mgrCandidates.SaveCandidate(candidate);
			}
			SaveNominationProcess(process);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <exception cref="Exception"></exception>
		public void CreateScheduleSideUnderachievers(int year)
		{
			var process = GetNominationProcess(year);
			var interview = process.Interview;
			interview.Schedules.Clear();
			int teamCount = interview.TeamCount;
			Dictionary<string, string> teamsMap = new Dictionary<string, string>();
			foreach (var team in interview.InterviewTeams)
			{
				teamsMap.Add(team.Soid, string.Format("{0} - {1}", team.Name, string.Join(", ", team.Interviewers.Select(i => i.MemberName))));
			}
			if (!process.InterviewOn.HasValue)
				throw new Exception("Interview Date not set");
			// Preparing all the slots
			DateTime start = process.InterviewOn.Value.Date.AddHours(8);
			int j = 0;
			int k = 1; // direction : +1 or -1
			int l = 1; // row index as 30 minutes slice
			var teams = interview.InterviewTeams.ToList();
			for (int i = 0; i < 9 * teamCount; i++) // 9 time slots between 08:00 and 12:30
			{
				var interviewSchedule = new CommonLayer.Data.Model.Nomination.InterviewSchedule();
				interviewSchedule.Time = start;
				interviewSchedule.InterviewTeamSoid = teams[j++].Soid;
				interviewSchedule.InterviewTeamName = teamsMap[interviewSchedule.InterviewTeamSoid];
				if (k > 0)
					interviewSchedule.Slot = i + 1;
				else
					interviewSchedule.Slot = l * teams.Count - j + 1;
				interview.Schedules.Add(interviewSchedule);
				if (j >= teams.Count)
				{
					j = 0;
					start = start.AddMinutes(30);
					l++;
					k = -k;
				}
			}
			SaveNominationProcess(process);
			process = GetNominationProcess(year);
			interview = process.Interview;
			// Building the schedule
			// we will divide the candidates into 3 groups as Far, Near and Medium...
			// each group will have a number of candidates rounded up to the closed multiple of the batch size
			// the batch side is 2 * the team count, so that we can fill an odd number of lines in the schema and keep the average SAT approximately equal
			// we will do schedule only the candidates that were approved (not the Under Achievers, which go to a special schedule)
			var mgrCandidates = new CandidateManager();
			var qryApproved = mgrCandidates.GetCandidateList().Where(c => c.Year == DateTime.Today.Year && c.Status == "Approved");
			int candidateCount = qryApproved.Count();
			int batchSize = (teamCount - 1) * 2;
			// far
			int farCount = qryApproved.Count(c => c.Distance >= 150);
			int batchFarCount = (farCount - 1) / batchSize + 1;
			int candidateFarCount = batchFarCount * batchSize;
			// near
			int nearCount = qryApproved.Count(c => c.Distance < 50);
			int batchNearCount = (nearCount - 1) / batchSize + 1;
			int candidateNearCount = batchNearCount * batchSize;
			// medium
			int candidateMediumCount = candidateCount - candidateFarCount - candidateNearCount;
			// here we should check that none of these is negative
			int slot = 0;
			decimal limitFar = 150m;
			decimal limitNear = 0m;
			// assign slots to the far candidates
			var qryFarCandidates = qryApproved.OrderByDescending(c => c.Distance).Take(candidateFarCount);
			foreach (var candidate in qryFarCandidates.OrderBy(c => c.Rank))
			{
				slot++;
				if (slot % teamCount == 0 && (slot / teamCount) % 2 == 1)
					slot = slot + 2;
				limitFar = Math.Min(limitFar, (int)candidate.Distance);
				var interviewSchedule = interview.Schedules.First(isch => isch.Slot == slot);
				interviewSchedule.CandidateSoid = candidate.Soid;
				interviewSchedule.CandidateName = candidate.FullName;
				interviewSchedule.Rank = candidate.Rank;
				interviewSchedule.GPA = candidate.GPANonWeighted;
				interviewSchedule.Distance = (int)candidate.Distance;
				candidate.InterviewerNames = teamsMap[interviewSchedule.InterviewTeamSoid];
				candidate.InterviewTime = interviewSchedule.Time.Value;
				candidate.Slot = slot;
				mgrCandidates.SaveCandidate(candidate);
			}
			// assign slots to the near candidates
			var qryNearCandidates = qryApproved.OrderBy(c => c.Distance).Take(candidateNearCount);
			foreach (var candidate in qryNearCandidates.OrderBy(c => c.Rank))
			{
				slot++;
				if (slot % teamCount == 0 && (slot / teamCount) % 2 == 1)
					slot = slot + 2;
				limitNear = Math.Max(limitNear, (int)candidate.Distance);
				var interviewSchedule = interview.Schedules.First(isch => isch.Slot == slot);
				interviewSchedule.CandidateSoid = candidate.Soid;
				interviewSchedule.CandidateName = candidate.FullName;
				interviewSchedule.Rank = candidate.Rank;
				interviewSchedule.GPA = candidate.GPANonWeighted;
				interviewSchedule.Distance = (int)candidate.Distance;
				candidate.InterviewerNames = teamsMap[interviewSchedule.InterviewTeamSoid];
				candidate.InterviewTime = interviewSchedule.Time.Value;
				candidate.Slot = slot;
				mgrCandidates.SaveCandidate(candidate);
			}
			// assign slots to the medium candidates
			var qryMediumCandidates = qryApproved.Where(c => (int)c.Distance > limitNear && (int)c.Distance < limitFar);
			foreach (var candidate in qryMediumCandidates.OrderByDescending(c => c.GPANonWeighted))
			{
				slot++;
				if (slot % teamCount == 0 && (slot / teamCount) % 2 == 1)
					slot = slot + 2;
				var interviewSchedule = interview.Schedules.FirstOrDefault(isch => isch.Slot == slot);
				if (interviewSchedule == null)
					continue;
				interviewSchedule.CandidateSoid = candidate.Soid;
				interviewSchedule.CandidateName = candidate.FullName;
				interviewSchedule.Rank = candidate.Rank;
				interviewSchedule.GPA = candidate.GPANonWeighted;
				interviewSchedule.Distance = (int)candidate.Distance;
				candidate.InterviewerNames = teamsMap[interviewSchedule.InterviewTeamSoid];
				candidate.InterviewTime = interviewSchedule.Time.Value;
				candidate.Slot = slot;
				mgrCandidates.SaveCandidate(candidate);
			}
			// Under Achievers
			var qryUnderachievers = mgrCandidates.GetCandidateList().Where(c => c.Year == DateTime.Today.Year && c.Status == "Underachiever").OrderByDescending(c => c.Distance);
			for (int i = 0; i < 9; i++)
			{
				int uaSlot = 0;
				if (i % 2 == 0)
					uaSlot = (i + 1) * teamCount;
				else
					uaSlot = i * teamCount + 1;
				var interviewSchedule = interview.Schedules.FirstOrDefault(isch => isch.Slot == uaSlot);
				if (interviewSchedule == null)
					continue;
				if (qryUnderachievers.Count() > i)
				{
					var underachiever = qryUnderachievers.ElementAt(i);
					interviewSchedule.CandidateSoid = underachiever.Soid;
					interviewSchedule.CandidateName = underachiever.FullName;
					interviewSchedule.Rank = underachiever.Rank;
					interviewSchedule.GPA = underachiever.GPANonWeighted;
					interviewSchedule.Distance = (int)underachiever.Distance;
					underachiever.InterviewerNames = teamsMap[interviewSchedule.InterviewTeamSoid];
					underachiever.InterviewTime = interviewSchedule.Time.Value;
					underachiever.Slot = uaSlot;
					mgrCandidates.SaveCandidate(underachiever);
				}
			}
			SaveNominationProcess(process);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="slot1"></param>
		/// <param name="slot2"></param>
		/// <exception cref="Exception"></exception>
		public void SwitchSlots(int year, int slot1, int slot2)
		{
			var process = GetNominationProcess(year);
			var interview = process.Interview;
			var schedule1 = interview.Schedules.FirstOrDefault(s => s.Slot == slot1);
			if (schedule1 == null)
				throw new Exception("Slot 1 invalid");
			var schedule2 = interview.Schedules.FirstOrDefault(s => s.Slot == slot2);
			if (schedule2 == null)
				throw new Exception("Slot 2 invalid");
			var mgrCandidates = new CandidateManager();
			CommonLayer.Data.Model.Nomination.Candidate candidate1 = null;
			if (schedule1.CandidateSoid != null)
				candidate1 = mgrCandidates.GetCandidate(schedule1.CandidateSoid);
			CommonLayer.Data.Model.Nomination.Candidate candidate2 = null;
			if (schedule2.CandidateSoid != null)
				candidate2 = mgrCandidates.GetCandidate(schedule2.CandidateSoid);
			string candidateName = schedule1.CandidateName;
			string candidateSoid = schedule1.CandidateSoid;
			string interviewTeamName = schedule1.InterviewTeamName;
			string interviewTeamSoid = schedule1.InterviewTeamSoid;
			int rank = schedule1.Rank;
			float gpa = schedule1.GPA;
			int distance = schedule1.Distance;
			//int slot = schedule1.Slot;
			DateTime? time = schedule1.Time;
			schedule1.CandidateName = schedule2.CandidateName;
			schedule1.CandidateSoid = schedule2.CandidateSoid;
			//schedule1.InterviewTeamName = schedule2.InterviewTeamName;
			//schedule1.InterviewTeamSoid = schedule2.InterviewTeamSoid;
			schedule1.Rank = schedule2.Rank;
			schedule1.GPA = schedule2.GPA;
			schedule1.Distance = schedule2.Distance;
			//schedule1.Slot = schedule2.Slot;
			//schedule1.Time = schedule2.Time;
			schedule2.CandidateName = candidateName;
			schedule2.CandidateSoid = candidateSoid;
			//schedule2.InterviewTeamName = interviewTeamName;
			//schedule2.InterviewTeamSoid = interviewTeamSoid;
			schedule2.Rank = rank;
			schedule2.GPA = gpa;
			schedule2.Distance = distance;
			//schedule2.Slot = slot;
			//schedule2.Time = time;
			SaveNominationProcess(process);
			if (candidate1 != null)
			{
				candidate1.Slot = slot2;
				candidate1.InterviewerNames = schedule2.InterviewTeamName;
				mgrCandidates.SaveCandidate(candidate1);
			}
			if (candidate2 != null)
			{
				candidate2.Slot = slot1;
				candidate2.InterviewerNames = schedule1.InterviewTeamName;
				mgrCandidates.SaveCandidate(candidate2);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="candidateSoid"></param>
		/// <param name="slot"></param>
		/// <exception cref="Exception"></exception>
		public void AssignSlot(int year, string candidateSoid, int slot)
		{
			var process = GetNominationProcess(year);
			var interview = process.Interview;
			var schedule = interview.Schedules.FirstOrDefault(s => s.Slot == slot);
			if (schedule == null)
				throw new Exception("Slot invalid");
			var mgrCandidates = new CandidateManager();
			var candidate = mgrCandidates.GetCandidate(candidateSoid);
			schedule.CandidateSoid = candidateSoid;
			schedule.CandidateName = candidate.FullName;
			schedule.Rank = candidate.Rank;
			schedule.GPA = candidate.GPA;
			schedule.Distance = (int)candidate.Distance;
			SaveNominationProcess(process);
			candidate.Slot = slot;
			candidate.InterviewerNames = schedule.InterviewTeamName;
			candidate.InterviewTime = schedule.Time.Value;
			mgrCandidates.SaveCandidate(candidate);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="soid"></param>
		/// <param name="fieldName"></param>
		/// <returns></returns>
		public UpdateResult VoidDate(int year, string soid, string fieldName)
		{
			var update = new UpdateResult();
			update.Data = null;
			update.Display = null;
			update.FieldName = fieldName;
			update.Soid = soid;
			var process = GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == soid);
			if (nomination == null)
				return update;
			switch (fieldName)
			{
				case "SubmittedOn": if (nomination.SubmittedOn.HasValue) { update.Changed = true; nomination.SubmittedOn = null; }; break;
				case "CompletedOn": if (nomination.CompletedOn.HasValue) { update.Changed = true; nomination.CompletedOn = null; }; break;
				case "DocsSentOn": if (nomination.DocsSentOn.HasValue) { update.Changed = true; nomination.DocsSentOn = null; }; break;
			}
			SaveNominationProcess(process);
			return update;
		}

		public void ValidateDates()
		{
			var process = GetCurrentProcess();
			process.ValidateDates();
			SaveNominationProcess(process);
		}
	}
}
