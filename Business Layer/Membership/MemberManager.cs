using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class MemberManager
	{
		#region Lists
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberShort> GetMemberShortList()
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			return mgr.GetMemberShortList();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="filter"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberSummary> SearchSummary(CommonLayer.Data.Filter.Membership.Member filter)
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			return mgr.SearchSummary(filter);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberShort> GetExpertise()
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			return mgr.GetExpertise();
		}
		#endregion

		#region Credentials
		/// <summary>
		/// 
		/// </summary>
		/// <param name="username"></param>
		/// <returns></returns>
		public bool AlreadyExistsUserName(string username)
		{
			bool isExists = false;
			var mgrUser = new ServiceLayer.Admin.UserManager();
			var users = mgrUser.GetUserList();
			if (users.Any(x => !x.UserName.IsNullOrEmpty() && x.UserName.ToLower() == username.ToLower()))
				isExists = true;
			return isExists;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		public void SendEmailPasswordRecovery(string memberSoid)
		{
			var email = new ServiceLayer.MailService.Mandrill.PasswordRecovery(memberSoid);
			email.Send();
		}
		#endregion

		#region Member
		public string Create(CommonLayer.Data.Model.Membership.Member member)
		{
			member.NameFull = $"{member.NameFirst} {member.NameLast}";
			SaveMember(member);
			return member.Soid;
		}

		public void CacheStudentOnAdvisor(string studentSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.CacheStudentOnAdvisor(studentSoid);
		}

		public void CacheAdvisorOnStudents(string advisorSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.CacheAdvisorOnStudents(advisorSoid);
		}

		public void RefreshCache(string memberSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var member = GetMember(memberSoid);
			if (member.IsStudent && !member.AdvisorSoid.IsNullOrEmpty() && member.AdvisorSoid.Length == 24)
				mgrMembers.CacheStudentOnAdvisor(memberSoid);
			if (member.Students.Any())
				mgrMembers.CacheAdvisorOnStudents(memberSoid);
		}

		public void RecacheAll()
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var advisors = GetMemberList().Where(m => m.IsAdvisor).ToList();
			foreach (var advisor in advisors)
				mgrMembers.CacheAdvisorOnStudents(advisor.Soid);
			var students = GetMemberList().Where(m => m.IsStudent).ToList();
			foreach (var student in students)
				mgrMembers.CacheStudentOnAdvisor(student.Soid);
		}
		#endregion

		#region Address
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		public string AddAddress(string memberSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.AddAddress(memberSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		public void SetPrimaryAddress(string memberSoid, string soid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.SetPrimaryAddress(memberSoid, soid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateAddress(ChangeRequest changeRequest)
		{
			var mgrMember = new ServiceLayer.Membership.MemberManager();
			return mgrMember.UpdateAddress(changeRequest);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateAddress(string fieldName, string data)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			string[] bits = fieldName.Split('-');
			return mgrMembers.UpdateAddress(bits[2], bits[1], bits[0], data);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="addressSoid"></param>
		public void DeleteAddress(string memberSoid, string addressSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.DeleteAddress(memberSoid, addressSoid);
		}
		#endregion

		#region Phone Number
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		public string AddPhoneNumber(string memberSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.AddPhoneNumber(memberSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		public void SetPrimaryPhoneNumber(string memberSoid, string soid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.SetPrimaryPhoneNumber(memberSoid, soid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdatePhoneNumber(ChangeRequest changeRequest)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.UpdatePhoneNumber(changeRequest);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="addressSoid"></param>
		public void DeletePhoneNumber(string memberSoid, string addressSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.DeletePhoneNumber(memberSoid, addressSoid);
		}
		#endregion

		#region Email Address
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		public string AddEmailAddress(string memberSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.AddEmailAddress(memberSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		public void SetPrimaryEmailAddress(string memberSoid, string soid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.SetPrimaryEmailAddress(memberSoid, soid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="change"></param>
		/// <returns></returns>
		public UpdateResult UpdateEmailAddress(ChangeRequest change)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.UpdateEmailAddress(change);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="addressSoid"></param>
		public void DeleteEmailAddress(string memberSoid, string addressSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.DeleteEmailAddress(memberSoid, addressSoid);
		}
		#endregion

		#region Probation
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		public string AddProbation(string memberSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.AddProbation(memberSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Membership.Probation> GetProbations()
		{
			foreach (var member in GetMemberList())
			{
				if (member.Probations.Any())
				{
					foreach (var probation in member.Probations)
					{
						if (probation.StudentSoid == null)
						{
							probation.StudentSoid = member.Soid;
							SaveMember(member);
						}
						yield return probation;
					}
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateProbation(string fieldName, string data)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			string[] bits = fieldName.Split('-');
			return mgrMembers.UpdateProbation(bits[2], bits[1], bits[0], data);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateProbation(ChangeRequest changeRequest)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.UpdateProbation(changeRequest);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		public void DeleteProbation(string memberSoid, string soid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.DeleteProbation(memberSoid, soid);
		}
		#endregion

		#region Leave
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		public string AddLeave(string memberSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.AddLeave(memberSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Membership.Leave> GetLeaves()
		{
			foreach (var member in GetMemberList())
			{
				if (member.Leaves.Any())
				{
					foreach (var leave in member.Leaves)
					{
						if (leave.StudentSoid == null)
						{
							leave.StudentSoid = member.Soid;
							SaveMember(member);
						}
						yield return leave;
					}
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateLeave(string fieldName, string data)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			string[] bits = fieldName.Split('-');
			return mgrMembers.UpdateLeave(bits[2], bits[1], bits[0], data);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateLeave(ChangeRequest changeRequest)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.UpdateLeave(changeRequest);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		public void DeleteLeave(string memberSoid, string soid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.DeleteLeave(memberSoid, soid);
		}
		#endregion

		#region Transcripts
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		public string AddTranscript(string memberSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.AddTranscript(memberSoid);
		}

		public IEnumerable<CommonLayer.Data.Model.Membership.Transcript> GetTranscripts(string memberSoid)
		{
			var member = GetMemberList().FirstOrDefault(m => m.Soid == memberSoid);
			if (member != null)
			{
				foreach (var transcript in member.Transcripts.OrderByDescending(t => t.ReportedOn))
					yield return transcript;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateTranscript(ChangeRequest changeRequest)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.UpdateTranscript(changeRequest);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		public void DeleteTranscript(string memberSoid, string soid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.DeleteTranscript(memberSoid, soid);
		}
		#endregion

		#region Checks
		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateCheck(ChangeRequest changeRequest)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.UpdateCheck(changeRequest);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="checkSoid"></param>
		public void DeleteMemberCheck(string memberSoid, string checkSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.DeleteMemberCheck(memberSoid, checkSoid);
		}
		#endregion

		#region Notes
		/// <summary>
		/// Gets the List of Notes
		/// </summary>
		/// <param name="soid"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Membership.Note> GetNoteList(string soid)
		{
			var mgrNote = new ServiceLayer.Membership.NoteManager();
			var notes = mgrNote.GetNoteList().Where(x => x.StudentSoid == soid);
			foreach (var note in notes)
				yield return note;
		}
		#endregion

		#region Pictures
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		public void AssignPicture(string memberSoid, string pictureSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.AssignPicture(memberSoid, pictureSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		/// <param name="status"></param>
		/// <param name="staffSoid"></param>
		/// <returns></returns>
		public string UpdatePicture(string memberSoid, string pictureSoid, string status, string staffSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.UpdatePicture(memberSoid, pictureSoid, status, staffSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		public void DeletePicture(string memberSoid, string pictureSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.DeletePicture(memberSoid, pictureSoid);
		}
		#endregion

		#region Year in College
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberYearChange> GetYearChangeMembers()
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			return mgr.GetYearChangeMembers().OrderBy(m => m.CollegeYear).ThenBy(m => m.NameFull);
		}

		/// <summary>
		/// 
		/// </summary>
		public List<string> AdvanceCollegeYear(string userSoid, string userName)
		{
			var advanceResults = new List<string>();
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var mgrMemberChanges = new ServiceLayer.Membership.MemberChangeManager();
			var students = mgrMembers.GetYearChangeMembers().OrderBy(m => m.CollegeYear).ThenBy(m => m.NameFull).ToList();
			foreach (var student in students)
			{
				string oldYearInCollege = student.YearInCollege;
				if (student.IsCandidate)
					oldYearInCollege = "Candidate";
				advanceResults.Add(mgrMembers.AdvanceCollegeYear(student));
				mgrMemberChanges.RecordChange(userSoid, userName, student.Soid, student.NameFull, "YearInCollege", oldYearInCollege, student.YearInCollege);
			}
			return advanceResults;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportYearChangeMembers()
		{
			var exporter = new ServiceLayer.Exporters.ExcelYearInCollege();
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var students = mgrMembers.GetYearChangeMembers().OrderBy(m => m.CollegeYear).ThenBy(m => m.NameFull).ToList();
			exporter.Students = students;
			exporter.CreateDocument();
			return exporter.FileFullName;
		}
		#endregion

		#region Emails
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		public void SendEmailNewSiteCredentials(string memberSoid)
		{
			var member = GetMember(memberSoid);
			var email = new ServiceLayer.MailService.Mandrill.NewSiteCredentials(member.Soid);
			email.Send();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		public void SendEmailWelcomeNewStudent(string memberSoid)
		{
			var member = GetMember(memberSoid);
			var email = new ServiceLayer.MailService.Mandrill.WelcomeNewStudent(member.Soid);
			email.Send();
		}
		#endregion

		#region Report
		/// <summary>
		/// 
		/// </summary>
		/// <param name="filter"></param>
		/// <param name="columns"></param>
		/// <returns></returns>
		public string RequestReport(List<Dictionary<string, string>> filter, List<Dictionary<string, string>> columns)
		{
			Dictionary<string, string> criteria = new Dictionary<string, string>();
			foreach (var nameValuePair in filter)
			{
				if (nameValuePair["value"] == null || nameValuePair["value"].ToString() == null || nameValuePair["value"].ToString() == "")
					continue;
				string name = nameValuePair["name"];
				string value = nameValuePair["value"];
				if (value == "on" && name.StartsWith("Is"))
					criteria.Add(name, "true");
				else
					criteria.Add(name, value);
			}
			List<string> includedColumns = new List<string>();
			foreach (var nameValuePair in columns)
			{
				if (nameValuePair["value"] == null || nameValuePair["value"].ToString() == null || nameValuePair["value"].ToString() == "")
					continue;
				string value = nameValuePair["value"];
				if (value == "on")
					includedColumns.Add(nameValuePair["name"].ToString().Replace("Col", ""));
			}
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var memberList = mgrMembers.Filter(criteria);
			var exporter = new ServiceLayer.Exporters.ExcelMembershipReport(memberList, includedColumns);
			exporter.CreateDocument();
			return JsonConvert.SerializeObject(new { fileName = exporter.FileFullName, criteria = criteria, fieldNames = includedColumns });
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="title"></param>
		/// <param name="description"></param>
		/// <param name="filters"></param>
		/// <param name="includedColumns"></param>
		/// <returns></returns>
		public string SaveReport(string title, string description, Dictionary<string, string> filters, List<string> includedColumns)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			return mgrMembers.SaveReport(title, description, filters, includedColumns);
		}
		#endregion

		#region Banquets
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="documentSoid"></param>
		public void SetDocumentRSVP(string memberSoid, string documentSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.SetDocumentRSVP(memberSoid, documentSoid);
		}
		#endregion

		#region I/O
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportMembers()
		{
			var exporter = new ServiceLayer.Exporters.ExcelMembers();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportStudents()
		{
			var exporter = new ServiceLayer.Exporters.ExcelStudents();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		/// <param name="path"></param>
		public void ImportMembers(string fileName, string path)
		{
			var importer = new ServiceLayer.Importers.ExcelMembers(fileName, path);
			importer.ReadDocument();
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipMember();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipMember();
			serializer.DeserializeCollection(clearExisting);
		}
		#endregion

		/// <summary>
		/// 
		/// </summary>
		public void RefreshAllMembers()
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.RefreshAllMembers();
			var mgrMembersCache = new ServiceLayer.Membership.MemberCacheManager();
			mgrMembersCache.Refresh();
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			mgrUsers.AdjustUsers();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		public void RefreshMember(string memberSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.RefreshMember(memberSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		public void ArchiveMember(string memberSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.ArchiveMember(memberSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		public void ResetSQLDataAndCandidates()
		{
			var importer = new ServiceLayer.Importers.ExceMembersFromSQL("2015-05-29 SQL Database.xlsx");
			importer.ReadDocument();
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			mgrCandidates.CreateMembers();
			var mgrMembersCache = new ServiceLayer.Membership.MemberCacheManager();
			mgrMembersCache.Refresh();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberName"></param>
		/// <returns></returns>
		public List<CommonLayer.Data.API.Membership.MemberSummary> SearchMember(string memberName)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var filter = new CommonLayer.Data.Filter.Membership.Member();
			filter.NameFull = memberName;
			return mgrMembers.SearchSummary(filter).ToList();
		}

		#region Backup & Restore
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public CommonLayer.Data.Model.Membership.MembershipPackage BackupPackage()
		{
			var membership = new CommonLayer.Data.Model.Membership.MembershipPackage();
			membership.Timestamp = DateTime.UtcNow;
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			foreach (var user in mgrUsers.GetUserList())
				membership.UserList.Add(user);
			foreach (var member in GetMemberList())
				membership.MemberList.Add(member);
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			foreach (var check in mgrChecks.GetCheckList())
				membership.CheckList.Add(check);
			//var mgrMemberChanges = new ServiceLayer.Membership.MemberChangeManager();
			//foreach (var change in mgrMemberChanges.GetMemberChangeList())
			//	membership.MemberChangeList.Add(change);
			//var mgrNotes = new ServiceLayer.Membership.NoteManager();
			//foreach (var note in mgrNotes.GetNoteList())
			//	membership.NoteList.Add(note);
			var mgrUniversities = new ServiceLayer.Membership.UniversityManager();
			foreach (var university in mgrUniversities.GetUniversityList())
				membership.UniversityList.Add(university);
			//var mgrBanquetAreas = new ServiceLayer.Banquets.BanquetAreaManager();
			//foreach (var banquetArea in mgrBanquetAreas.GetBanquetAreaList())
			//	membership.BanquetAreaList.Add(banquetArea);
			//var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			//foreach (var banquetProcess in mgrBanquetProcesses.GetBanquetProcessList())
			//	membership.BanquetProcessList.Add(banquetProcess);
			return membership;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string DownloadBackup()
		{
			var membership = BackupPackage();
			string fileName = $"NCSF_Membership_Package_{DateTime.UtcNow:yyyy-MM-dd_HH-mm}";
			var exporter = new ServiceLayer.Exporters.JsonDocument(fileName, "Packages");
			exporter.CreateDocument(membership);
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="membership"></param>
		public void Restore(CommonLayer.Data.Model.Membership.MembershipPackage membership)
		{
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			foreach (var user in membership.UserList)
				mgrUsers.SaveUser(user);
			ClearMembership();
			foreach (var member in membership.MemberList)
				SaveMember(member);
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			mgrChecks.Clear();
			foreach (var check in membership.CheckList)
				mgrChecks.SaveCheck(check);
			var mgrMemberChanges = new ServiceLayer.Membership.MemberChangeManager();
			//mgrMemberChanges.Clear();
			foreach (var change in membership.MemberChangeList.Where(c => c.LastSavedOn.Year > 2012))
				mgrMemberChanges.SaveMemberChange(change);
			var mgrNotes = new ServiceLayer.Membership.NoteManager();
			//mgrNotes.Clear();
			foreach (var note in membership.NoteList.Where(n => n.ReviewedOn.HasValue && n.ReviewedOn.Value.Year > 2011))
				mgrNotes.SaveNote(note);
			var mgrUniversities = new ServiceLayer.Membership.UniversityManager();
			mgrUniversities.Clear();
			foreach (var university in membership.UniversityList)
				mgrUniversities.SaveUniversity(university);
			//var mgrBanquets = new ServiceLayer.Banquets.BanquetAreaManager();
			//mgrBanquets.Clear();
			//foreach (var banquetArea in membership.BanquetAreaList)
			//	mgrBanquets.SaveBanquetArea(banquetArea);
			//var mgrBanquetsProcess = new ServiceLayer.Banquets.BanquetProcessManager();
			//mgrBanquetsProcess.Clear();
			//foreach (var banquetsProcess in membership.BanquetProcessList)
			//	mgrBanquetsProcess.SaveBanquetProcess(banquetsProcess);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		public void ImportPackage(string fileFullName)
		{
			FileInfo file = new FileInfo(fileFullName);
			string json = "{}";
			using (TextReader rdr = file.OpenText())
				json = rdr.ReadToEnd();
			var membership = JsonConvert.DeserializeObject<CommonLayer.Data.Model.Membership.MembershipPackage>(json);
			Restore(membership);
		}

		/// <summary>
		/// 
		/// </summary>
		public void ClearMembership()
		{
			// Members
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.Clear();
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			mgrChecks.Clear();
			var mgrMemberChanges = new ServiceLayer.Membership.MemberChangeManager();
			//mgrMemberChanges.Clear();
			var mgrNotes = new ServiceLayer.Membership.NoteManager();
			//mgrNotes.Clear();
			var mgrUniversities = new ServiceLayer.Membership.UniversityManager();
			mgrUniversities.Clear();
		}
		#endregion

		#region Fixes
		public void StringifyDates()
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.StringifyDates();
		}

		public string ExcelAdvisorStudentRelationships()
		{
			var exporter = new ServiceLayer.Exporters.ExcelAdvisorStudentRelationships();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		public CommonLayer.Data.API.Admin.LoginUser AccessMember(string token)
		{
			var bits = token.Base64Decode().Split('|');
			var member = GetMember(bits[0]);
			if (member.Reference.ToString() != bits[1])
				throw new Exception($"Invalid Member [err #105] {member.Reference} - {bits[1]}");
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			var user = mgrUsers.GetUser(member.Soid);
			var credentials = new CommonLayer.Data.API.Admin.Credentials();
			credentials.Username = user.UserName;
			credentials.Password = user.Password;
			return mgrUsers.Login(credentials);
		}

		public bool HasBanquetRSVP(string userSoid)
		{
			var member = GetMember(userSoid);
			var mgrBanquets = new ServiceLayer.Banquets.BanquetProcessManager();
			var banquetProcess = mgrBanquets.GetBanquetProcess(DateTime.Today.Year);
			if (banquetProcess == null)
				return false;
			foreach (var banquet in banquetProcess.Banquets.OrderBy(b => b.BanquetDateTime))
			{
				if (banquet.BanquetAreaName == "San Luis Obispo")
				{
					var memberDocument = member.Documents.FirstOrDefault(b => b.DocumentKey.Contains(banquet.Soid));
					if (memberDocument == null)
						return false;
					if (!memberDocument.Replied.HasValue)
						return true;
				}
			}
			return false;
		}

		public void DeleteMemberDocument(string memberSoid, string documentKey)
		{
			var member = GetMember(memberSoid);
			var bits = documentKey.Split('-');
			string documentTypeSoid = bits[1];
			string banquetSoid = bits[2];
			string memberDocumentSoid = bits[3];
			var memberDocument = member.Documents.FirstOrDefault(d => d.DocumentSoid == memberDocumentSoid);
			if (memberDocument != null)
				member.Documents.Remove(memberDocument);
			SaveMember(member);
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			foreach (var banquetProcess in mgrBanquetProcesses.GetBanquetProcessList())
			{
				var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
				if (banquet == null)
					continue;
				var banquetMember = banquet.RollCall.FirstOrDefault(m => m.MemberSoid == memberSoid);
				if (banquetMember == null)
					continue;
				//var banquetDocument = banquetMember.DocumentSoid;
			}
		}

		public void RecordBanquetRSVP(string memberSoid, string banquetSoid, CommonLayer.Data.API.Membership.BanquetRSVP options)
		{
			var member = GetMember(memberSoid);
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			var banquetProcess = mgrBanquetProcesses.FindBanquetProcess(banquetSoid);
			if (banquetProcess == null)
				throw new Exception("No Banquet Process created for this year");
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception($"Banquet not found for [{banquetSoid}]");
			var participant = banquet.RollCall.FirstOrDefault(r => r.MemberSoid == memberSoid);
			if (participant == null)
				throw new Exception($"Banquet Participant not found for [{memberSoid}]");
			participant.Attending = options.Attendance == "yes";
			participant.Preference = options.MealChoice;
			participant.Driver = options.Driver == "yes";
			participant.RSVPTimestamp = DateTime.UtcNow.ToPST().ToString("MM/dd/yyyy HH:mm");
			participant.RSVP = true;
			mgrBanquetProcesses.SaveBanquetProcess(banquetProcess);
			var memberBanquet = member.Banquets.FirstOrDefault(b => b.BanquetSoid == banquet.Soid);
			if (memberBanquet == null)
			{
				memberBanquet = new CommonLayer.Data.Model.Membership.MemberBanquetAttendance();
				memberBanquet.CreatedOn = DateTime.UtcNow;
				memberBanquet.BanquetSoid = banquet.Soid;
				memberBanquet.BanquetName = banquet.BanquetAreaName;
				member.Banquets.Add(memberBanquet);
			}
			memberBanquet.BanquetDate = banquet.BanquetDate;
			memberBanquet.Attending = participant.Attending;
			memberBanquet.RSVP = participant.RSVP;
			memberBanquet.RSVPTimestamp = participant.RSVPTimestamp;
			memberBanquet.YearInCollege = participant.YearInCollege;
			memberBanquet.MealChoice = participant.Preference;
			memberBanquet.IsDriver = participant.Driver;
			var memberDocument = member.Documents.FirstOrDefault(d => d.DocumentKey.Contains(banquet.Soid));
			if (memberDocument != null)
				memberDocument.Replied = DateTime.UtcNow;
			SaveMember(member);
		}
		#endregion
	}
}
