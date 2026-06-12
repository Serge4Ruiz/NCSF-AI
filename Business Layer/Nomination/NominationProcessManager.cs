using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.BusinessLayer.Nomination
{
	public partial class NominationProcessManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.NominationProcess GetProcess(int year)
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var process = mgrNominationProcesses.GetProcess(year);
			return process;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public CommonLayer.Data.API.Nomination.NominationProcess GetCurrentProcess()
		{
			int year = DateTime.Today.AddMonths(2).Year;
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var currentProcess = mgrNominationProcesses.GetProcess(year);
			var process = new CommonLayer.Data.API.Nomination.NominationProcess(currentProcess);
			process.Interview = new CommonLayer.Data.API.Nomination.Interview(currentProcess.Interview);
			process.GrabNominationMetrics(currentProcess);
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			var applications = mgrApplications.GetApplicationList().Where(x => x.Year == year).ToList();
			process.GrabApplicationMetrics(applications);
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			var candidates = mgrCandidates.GetCandidateList().Where(x => x.Year == year).ToList();
			process.GrabCandidateMetrics(candidates);
			return process;
		}

		public string GetCurrentState()
		{
			return GetCurrentProcess().GetState();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.NominationProcess CurrentModelProcess()
		{
			int year = DateTime.Today.AddMonths(2).Year;
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var currentProcess = mgrNominationProcesses.GetProcess(year);
			return currentProcess;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.Nomination GetCurrentNomination(string schoolSoid)
		{
			int year = DateTime.Today.AddMonths(2).Year;
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var currentProcess = mgrNominationProcesses.GetProcess(year);
			var nomination = currentProcess.Nominations.FirstOrDefault(n => n.SchoolSoid == schoolSoid);
			return nomination;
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
		public UpdateResult UpdateCurrentProcessParameter(string userSoid, string username, string applicationSoid, string fieldName, string data)
		{
			var mgrNominationProcess = new ServiceLayer.Nomination.NominationProcessManager();
			var updateResult = mgrNominationProcess.UpdateCurrentProcess(userSoid, username, applicationSoid, fieldName, data);
			mgrNominationProcess.ValidateDates();
			return updateResult;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public List<CommonLayer.Data.Model.Nomination.InterviewerTeam> GetCurrentInterviewers()
		{
			var interviewerTeams = new List<CommonLayer.Data.Model.Nomination.InterviewerTeam>();
			var interview = CurrentModelProcess().Interview;
			foreach (var team in interview.InterviewTeams)
			{
				foreach (var interviewer in team.Interviewers)
				{
					var interviewerTeam = new CommonLayer.Data.Model.Nomination.InterviewerTeam()
					{
						MemberName = interviewer.MemberName,
						MemberSoid = interviewer.MemberSoid,
						TeamName = team.Name,
						TeamSoid = team.Soid,
						IsTrustee = interviewer.IsTrustee,
						IsAdvisor = interviewer.IsAdvisor
					};
					interviewerTeams.Add(interviewerTeam);
				}
			}
			return interviewerTeams.OrderBy(m => m.MemberName).ToList();
		}

		/// <summary>
		/// Calls the calendar for the current Nomination year - the year starts 2 months before January 1 of the year for which we want to run Nominations
		/// </summary>
		/// <returns></returns>
		public List<CommonLayer.Data.Model.Nomination.NominationProcess.CalendarDay> GetCurrentCalendar()
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var currentCalendar = GetCalendar(DateTime.Today.AddMonths(2).Year);
			return currentCalendar;
		}

		/// <summary>
		/// Calls the calendar for a given year
		/// </summary>
		/// <param name="year"></param>
		/// <returns></returns>
		public List<CommonLayer.Data.Model.Nomination.NominationProcess.CalendarDay> GetCalendar(int year)
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var calendar = mgrNominationProcesses.GetCalendar(year);
			return calendar;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public CommonLayer.Data.API.Nomination.CurrrentMetrics GetCurrrentMetrics()
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var process = mgrNominationProcesses.GetCurrentProcess();
			return new CommonLayer.Data.API.Nomination.CurrrentMetrics()
			{
				GreenSize = process.Nominations.Count(x => x.Status == "Nomination Accepted"),
				YellowSize = process.Nominations.Count(x => x.Status == "Nomination Submitted (not verified)"),
				RedSize = process.Nominations.Count(x => x.Status == "In Progress (incomplete)")
			};
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Nomination.Nomination> GetCurrrentNominations()
		{
			int year = DateTime.Today.AddMonths(2).Year;
			var process = GetProcess(year);
			foreach (var nomination in process.Nominations)
				yield return new CommonLayer.Data.API.Nomination.Nomination(nomination);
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
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var updateResult = mgrNominationProcesses.UpdateNomination(year, nominationSoid, fieldName, data);
			var nomination = mgrNominationProcesses.GetCurrentProcess().Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			if (nomination != null && !nomination.SchoolSoid.IsNullOrEmpty())
			{
				var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
				var school = mgrSchools.GetSchool(nomination.SchoolSoid);
				var schoolStudent = school.Students.FirstOrDefault(s => s.NominationSoid == nominationSoid);
				if (schoolStudent != null)
				{
					schoolStudent.FullName = nomination.FullName;
					mgrSchools.SaveSchool(school);
				}
			}
			return updateResult;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="flag"></param>
		public void ToggleNominationFlag(int year, string nominationSoid, string flag)
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrNominationProcesses.ToggleNominationFlag(year, nominationSoid, flag);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		public void DeleteNomination(int year, string nominationSoid)
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrNominationProcesses.DeleteNomination(year, nominationSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		public void SubmitNomination(int year, string nominationSoid)
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrNominationProcesses.SubmitNomination(year, nominationSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="username"></param>
		/// <param name="userSoid"></param>
		public void RevertNomination(int year, string nominationSoid, string username, string userSoid)
		{
			Log.Access.Record("Revert Nomination", "Nomination Soid", nominationSoid, username);
			// Free up the nomination
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var nomination = mgrNominationProcesses.RevertNomination(year, nominationSoid);
			if (nomination == null)
				return;
			// adjust the school
			var mgrSchools = new SchoolManager();
			var school = mgrSchools.GetSchool(nomination.SchoolSoid);
			var student = school.Students.FirstOrDefault(s => s.Soid == nomination.Soid);
			if (student != null)
			{
				student.Status = "Nomination In Progress";
				mgrSchools.SaveSchool(school);
			}
			// remove the application - this should never happen
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			var application = mgrApplications.GetApplicationList().FirstOrDefault(a => a.NominationSoid == nominationSoid);
			if (application != null)
				mgrApplications.DeleteApplication(application.Soid);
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
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			return mgrNominationProcesses.UpdateInterview(year, fieldName, data);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string BuildSelectionPackage()
		{
			var exporter = new ServiceLayer.Exporters.ExcelSelectionPackage();
			exporter.CreateDocument();
			return exporter.WebPath;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportNominations()
		{
			var exporter = new ServiceLayer.Exporters.ExcelNominations();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportNominees()
		{
			var exporter = new ServiceLayer.Exporters.ExcelNominees();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		/// <param name="path"></param>
		public void ImportNominations(string fileFullName, string path)
		{
			var importer = new ServiceLayer.Importers.ExcelNominations(fileFullName, path.Split('/'));
			importer.ReadDocument();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		public void DeleteAllNominations(int year)
		{
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			var process = mgr.GetCurrentProcess();
			foreach (string soid in process.Nominations.Select(n => n.Soid).ToList())
			{
				DeleteNomination(year, soid);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="docsSentOn"></param>
		public void SetDocsSentOn(int year, DateTime docsSentOn)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrProcesses.SetDocsSentOn(year, docsSentOn);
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
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			return mgrProcesses.CopyToApplication(year, nominationSoid, username, userSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="nomination"></param>
		/// <returns></returns>
		public string CreateMasonicNomination(CommonLayer.Data.Model.Nomination.Nomination nomination)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			return mgrProcesses.CreateMasonicNomination(nomination);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Nomination.InterviewTeam> GetCurrentInterviewTeams()
		{
			int year = DateTime.Now.AddMonths(2).Year;
			var process = GetProcess(year);
			int teamCount = process.Interview.TeamCount;
			int interviewTeamCount = process.Interview.InterviewTeams.Count;
			if (teamCount != interviewTeamCount)
			{
				while (teamCount > process.Interview.InterviewTeams.Count)
				{
					var team = new CommonLayer.Data.Model.Nomination.InterviewTeam();
					team.Order = process.Interview.InterviewTeams.Count;
					team.Name = $"Team {process.Interview.InterviewTeams.Count + 1}";
					process.Interview.InterviewTeams.Add(team);
				}
				while (teamCount < process.Interview.InterviewTeams.Count)
					process.Interview.InterviewTeams.RemoveAt(process.Interview.InterviewTeams.Count - 1);
				SaveNominationProcess(process);
			}
			foreach (var team in process.Interview.InterviewTeams)
				yield return team;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		public void AddInterviewTeam(int year)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrProcesses.AddInterviewTeam(year);
		}

		/// <summary>
		/// Creates all the teams
		/// </summary>
		public void AdjustTeamCount(int year)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrProcesses.AdjustTeamCount(year);
		}

		/// <summary>
		/// Deletes an interview team
		/// </summary>
		/// <param name="interviewTeamSoid"></param>
		public void DeleteInterviewTeam(int year, string interviewTeamSoid)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrProcesses.DeleteInterviewTeam(year, interviewTeamSoid);
		}

		/// <summary>
		/// Adds a member to the team as an interviewer
		/// </summary>
		/// <param name="interviewTeamSoid"></param>
		/// <param name="userSoid"></param>
		/// <param name="memberName"></param>
		public void AddInterviewer(List<CommonLayer.Data.API.Nomination.TeamMembers> teams)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrProcesses.AddInterviewer(teams);
		}

		/// <summary>
		/// Removes an interviewer from a team
		/// </summary>
		/// <param name="interviewTeamSoid"></param>
		/// <param name="soid"></param>
		public string DeleteInterviewer(string interviewTeamSoid, string interviewerSoid)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			return mgrProcesses.DeleteInterviewer(interviewTeamSoid, interviewerSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		public void ResetSchedule(int year)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrProcesses.ResetSchedule(year);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		public void Resynch(int year)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrProcesses.Resynch(year);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		public void CreateSchedule(int year)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrProcesses.CreateScheduleSideUnderachievers(year);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="slot1"></param>
		/// <param name="slot2"></param>
		public void SwitchSlots(int year, int slot1, int slot2)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrProcesses.SwitchSlots(year, slot1, slot2);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="candidateSoid"></param>
		/// <param name="slot"></param>
		public void AssignSlot(int year, string candidateSoid, int slot)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			mgrProcesses.AssignSlot(year, candidateSoid, slot);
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
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			return mgrProcesses.VoidDate(year, soid, fieldName);
		}

		/// <summary>
		/// 
		/// </summary>
		public void FixStudentPasswords()
		{
			var process = GetNominationProcessList().FirstOrDefault(p => p.Year == DateTime.Now.Year);
			foreach (var nomination in process.Nominations)
			{
				nomination.Password = nomination.Password.Base64Encode();
			}
			SaveNominationProcess(process);
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlNominationNominationProcess();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlNominationNominationProcess();
			serializer.DeserializeCollection(clearExisting);
		}

	}
}
