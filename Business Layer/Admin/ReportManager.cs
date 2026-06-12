using NCSF.Portal.CommonLayer.Data.Model.Admin;
using OfficeOpenXml.ConditionalFormatting;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.BusinessLayer.Admin
{
	public partial class ReportManager
	{
		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlAdminReport();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlAdminReport();
			serializer.DeserializeCollection(clearExisting);
		}

		public string FullDataBackup()
		{
			var package = BackupPackage();
			string fileName = $"Package_Admin_{DateTime.UtcNow:yyyy-MM-dd_HH-mm}";
			var exporter = new ServiceLayer.Exporters.JsonDocument(fileName, "Packages");
			exporter.CreateDocument(package);
			return exporter.FileFullName;
		}

		public FullDataBackUp BackupPackage()
		{
			var package = new CommonLayer.Data.Model.Admin.FullDataBackUp();
			package.Timestamp = DateTime.UtcNow;
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			foreach (var user in mgrUsers.GetUserList())
				package.UserList.Add(user);
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			foreach (var check in mgrChecks.GetCheckList())
				package.CheckList.Add(check);
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			foreach (var member in mgrMembers.GetMemberList())
				package.MemberList.Add(member);
			var mgrNotes = new ServiceLayer.Membership.NoteManager();
			foreach (var note in mgrNotes.GetNoteList())
				package.NoteList.Add(note);
			var mgrUniversities = new ServiceLayer.Membership.UniversityManager();
			foreach (var university in mgrUniversities.GetUniversityList())
				package.UniversityList.Add(university);
			var mgrApplication = new ServiceLayer.Nomination.ApplicationManager();
			foreach (var application in mgrApplication.GetApplicationList())
				package.ApplicationList.Add(application);
			var mgrCandidate = new ServiceLayer.Nomination.CandidateManager();
			foreach (var candidate in mgrCandidate.GetCandidateList())
				package.CandidateList.Add(candidate);
			var mgrNominationProcess = new ServiceLayer.Nomination.NominationProcessManager();
			foreach (var nominationProcess in mgrNominationProcess.GetNominationProcessList())
				package.NominationProcessList.Add(nominationProcess);
			var mgrSchool = new ServiceLayer.Nomination.SchoolManager();
			foreach (var school in mgrSchool.GetSchoolList())
				package.SchoolList.Add(school);
			return package;
		}

	}
}
