using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using LC.Core.Engine.Extensions;

namespace NCSF.Portal.Web.MvcApp.Controllers
{
	public class AjaxController : Controller
	{
		public JsonResult LoginAdmin(string userName, string password)
		{
			try
			{
				var mgrUsers = new BusinessLayer.Admin.UserManager();
				string soid = mgrUsers.LoginAdmin(userName, password.Base64Encode());
				var user = mgrUsers.GetUser(soid);
				Session["User"] = user;
				return Json(new { ok = true, data = soid, message = "" });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, data = ex.Message, message = ex.StackTrace });
			}
		}

		public JsonResult LoginMembership(string userName, string password)
		{
			try
			{
				var mgrUsers = new BusinessLayer.Admin.UserManager();
				string soid = mgrUsers.LoginMembership(userName, password.Base64Encode());
				Session["MemberSoid"] = soid;
				return Json(new { ok = true, data = soid, message = "" });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, data = ex.Message, message = ex.StackTrace });
			}
		}

		public JsonResult LogoutAdmin()
		{
			Session.Remove("User");
			return Json(new { ok = true });
		}

		public JsonResult LogoutMember()
		{
			Session.Remove("MemberSoid");
			return Json(new { ok = true });
		}

		public JsonResult RecoverPassword(string emailAddress)
		{
			try
			{
				string token = null;
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				var member = mgrMembers.GetMemberList().FirstOrDefault(m => m.EmailAddresses.Any(e => e.Address == emailAddress.ToEmailAddress()));
				if (member == null)
					throw new Exception("No email address match");
				token = string.Format("{0}-{1}", member.Soid, member.Reference.ToString()).Base64Encode();
				mgrMembers.SendEmailPasswordRecovery(member.Soid);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, data = ex.Message, message = ex.StackTrace });
			}
		}

		public JsonResult PasswordReset(string memberSoid, string password)
		{
			try
			{
				var mgrUsers = new BusinessLayer.Admin.UserManager();
				var user = mgrUsers.GetUser(memberSoid);
				user.Password = password.Base64Encode();
				mgrUsers.SaveUser(user);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, data = ex.Message, message = ex.StackTrace });
			}
		}

		#region Admin Home
		public JsonResult NominationMetrics()
		{
			var mgrNominationProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			var process = mgrNominationProcesses.GetCurrentProcess();
			return Json(new { ok = true, data = new { GreenSize = process.NominationCountCompleted, YellowSize = process.NominationCountSubmitted, RedSize = process.NominationCountInProcess } });
		}

		public JsonResult ApplicationMetrics()
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			return Json(new { ok = true, data = new { GreenSize = mgrApplications.ApplicationCountCompleted, YellowSize = mgrApplications.ApplicationCountSubmitted, RedSize = mgrApplications.ApplicationCountInProcess } });
		}
		#endregion

		#region Members
		public JsonResult AddMember()
		{
			var user = Session["User"] as CommonLayer.Model.Admin.User;
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			string memberSoid = mgrMembers.SaveMember(new CommonLayer.Model.Membership.Member());
			return Json(new { ok = true, data = memberSoid, message = "" });
		}

		public JsonResult DeleteMember(string soid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.DeleteMember(soid);
			var mgrMembersCache = new BusinessLayer.Membership.MemberCacheManager();
			mgrMembersCache.DeleteMemberCache(soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult SaveCredentials(string memberSoid, string userName, string password)
		{
			try
			{
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				var mgrUsers = new BusinessLayer.Admin.UserManager();
				userName = mgrUsers.SaveCredentials(memberSoid, userName, password);
				return Json(new { ok = true, data = userName });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult AddMemberAddress(string memberSoid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			string addressSoid = mgrMembers.AddAddress(memberSoid);
			return Json(new { ok = true, data = addressSoid, message = "" });
		}

		public JsonResult DeleteMemberAddress(string memberSoid, string soid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.DeleteAddress(memberSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult AddMemberPhoneNumber(string memberSoid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			string phoneNumberSoid = mgrMembers.AddPhoneNumber(memberSoid);
			return Json(new { ok = true, data = phoneNumberSoid, message = "" });
		}

		public JsonResult DeleteMemberPhoneNumber(string memberSoid, string soid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.DeletePhoneNumber(memberSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult AddMemberEmailAddress(string memberSoid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			string emailAddressSoid = mgrMembers.AddEmailAddress(memberSoid);
			return Json(new { ok = true, data = emailAddressSoid, message = "" });
		}

		public JsonResult DeleteMemberEmailAddress(string memberSoid, string soid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.DeleteEmailAddress(memberSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult AddMemberProbation(string memberSoid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			string soid = mgrMembers.AddProbation(memberSoid);
			return Json(new { ok = true, data = soid, message = "" });
		}

		public JsonResult DeleteMemberProbation(string memberSoid, string soid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.DeleteProbation(memberSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult AddMemberLeave(string memberSoid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			string soid = mgrMembers.AddLeave(memberSoid);
			return Json(new { ok = true, data = soid, message = "" });
		}

		public JsonResult DeleteMemberLeave(string memberSoid, string soid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.DeleteLeave(memberSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult AddMemberTranscript(string memberSoid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			string soid = mgrMembers.AddTranscript(memberSoid);
			return Json(new { ok = true, data = soid, message = "" });
		}

		public JsonResult DeleteMemberTranscript(string memberSoid, string soid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.DeleteTranscript(memberSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult DeleteMemberCheck(string memberSoid, string soid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.DeleteMemberCheck(memberSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult ImportMembers(string fileWebName)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.ImportMembers(fileWebName.SubstringFromLast("/"), fileWebName.SubstringToLast("/"));
			return Json(new { ok = true });
		}

		public JsonResult RefreshMembersCache()
		{
			var mgrMembersCache = new BusinessLayer.Membership.MemberCacheManager();
			mgrMembersCache.Refresh();
			return Json(new { ok = true });
		}

		public JsonResult RefreshUniversities()
		{
			var mgrUniversities = new BusinessLayer.Membership.UniversityManager();
			mgrUniversities.Refresh();
			return Json(new { ok = true });
		}

		public JsonResult RefreshAllMembers()
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.RefreshAllMembers();
			return Json(new { ok = true });
		}

		public JsonResult RefreshMember(string memberSoid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.RefreshMember(memberSoid);
			return Json(new { ok = true });
		}

		public JsonResult ArchiveMember(string memberSoid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.ArchiveMember(memberSoid);
			return Json(new { ok = true });
		}

		public JsonResult ChangePassword(string userSoid, string password)
		{
			try
			{
				var mgrUsers = new BusinessLayer.Admin.UserManager();
				mgrUsers.ChangePassword(userSoid, password);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult AdvanceCollegeYear()
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.AdvanceCollegeYear();
			return Json(new { ok = true });
		}

		public JsonResult ResetSQLDataAndCandidates()
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.ResetSQLDataAndCandidates();
			return Json(new { ok = true });
		}

		public JsonResult DeleteBatch(string date)
		{
			try
			{
				var mgrChecks = new BusinessLayer.Membership.CheckManager();
				mgrChecks.DeleteBatch(DateTime.Parse(date));
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult RemoveCheck(string checkSoid)
		{
			try
			{
				var mgrChecks = new BusinessLayer.Membership.CheckManager();
				mgrChecks.RemoveCheck(checkSoid);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult RefreshCheck(string checkSoid)
		{
			try
			{
				var mgrChecks = new BusinessLayer.Membership.CheckManager();
				mgrChecks.RefreshCheck(checkSoid);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult FixChecks()
		{
			try
			{
				var mgrChecks = new BusinessLayer.Membership.CheckManager();
				mgrChecks.FixChecks();
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult RefreshChecks()
		{
			try
			{
				var mgrChecks = new BusinessLayer.Membership.CheckManager();
				mgrChecks.AssociateChecks();
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult ImportChecks(string fileName)
		{
			try
			{
				var mgrChecks = new BusinessLayer.Membership.CheckManager();
				mgrChecks.ImportChecks(fileName);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult CreateCheck(string studentSoid, string checkDate, float checkAmount, string checkNumber)
		{
			try
			{
				var mgrChecks = new BusinessLayer.Membership.CheckManager();
				mgrChecks.CreateCheck(studentSoid, checkDate, checkAmount, checkNumber);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult SaveCheck(string checkSoid, string checkDate, string checkAmount, string checkNumber)
		{
			float amount = float.Parse(checkAmount, System.Globalization.NumberStyles.Any);
			var mgrChecks = new BusinessLayer.Membership.CheckManager();
			mgrChecks.SaveCheck(checkSoid, checkDate, amount, checkNumber);
			return Json(new { ok = true });
		}

		public JsonResult AddNote(string memberSoid, string content)
		{
			try
			{
				var mgrNotes = new BusinessLayer.Membership.NoteManager();
				mgrNotes.AddNote(memberSoid, HttpUtility.UrlDecode(content, Encoding.UTF7));
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}

		public JsonResult DeleteMemberNote(string memberSoid, string soid)
		{
			try
			{
				var mgrNotes = new BusinessLayer.Membership.NoteManager();
				mgrNotes.DeleteNote(soid);
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				var member = mgrMembers.GetMember(memberSoid);
				member.NoteSoids.Remove(soid);
				mgrMembers.SaveMember(member);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}

		public JsonResult DeletePicture(string memberSoid, string pictureSoid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.DeletePicture(memberSoid, pictureSoid);
			var member = mgrMembers.GetMember(memberSoid);
			string pictureName = member.ProfilePicture;
			var pictureInfo = new { PictureUrl = pictureName };
			return Json(new { ok = true, data = pictureInfo });
		}

		public JsonResult UpdatePicture(string memberSoid, string pictureSoid, string status, string staffSoid)
		{
			try
			{
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				status = mgrMembers.UpdatePicture(memberSoid, pictureSoid, status, staffSoid);
				var member = mgrMembers.GetMember(memberSoid);
				string pictureName = member.ProfilePicture;
				var pictureInfo = new { Status = status, PictureUrl = pictureName };
				return Json(new { ok = true, data = pictureInfo });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult AssignPicture(string memberSoid, string pictureSoid)
		{
			try
			{
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.AssignPicture(memberSoid, pictureSoid);
				var member = mgrMembers.GetMember(memberSoid);
				string pictureName = member.ProfilePicture;
				var pictureInfo = new { PictureUrl = pictureName };
				return Json(new { ok = true, data = pictureInfo });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult SubmitReport(string filter, string columns)
		{
			string report = "";
			try
			{
				Dictionary<string, string> filters = new Dictionary<string, string>();
				dynamic f = JsonConvert.DeserializeObject(filter);
				foreach (var nameValuePair in f)
				{
					if (nameValuePair.value == null || nameValuePair.value.ToString() == null || nameValuePair.value.ToString() == "")
						continue;
					string name = nameValuePair.name;
					string value = nameValuePair.value;
					if (value == "on" && name.StartsWith("Is"))
						filters.Add(name, "true");
					else
						filters.Add(name, value);
				}
				List<string> includedColumns = new List<string>();
				dynamic c = JsonConvert.DeserializeObject(columns);
				foreach (var nameValuePair in c)
				{
					if (nameValuePair.value == null || nameValuePair.value.ToString() == null || nameValuePair.value.ToString() == "")
						continue;
					string value = nameValuePair.value;
					if (value == "on")
						includedColumns.Add(nameValuePair.name.ToString());
				}
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				report = mgrMembers.RequestReport(filters, includedColumns);
				var file = new FileInfo(mgrMembers.ExportmembersReport(filters, includedColumns));
				report = report.Replace("RESULT", "Download the report <a href='FILE_NAME'>here</a>".Replace("FILE_NAME", "/Documents/Membership/" + file.Name));
				return Json(new { ok = true, data = report, fileName = file.Name });
			}
			catch (Exception ex)
			{
				report = report.Replace("RESULT", "<span style='color: #ff0000;'>" + ex.Message + "</span>");
				return Json(new { ok = false, data = report, message = ex.Message });
			}
		}

		public JsonResult SaveReport(string title, string description, string filter, string columns)
		{
			string report = "";
			try
			{
				Dictionary<string, string> filters = new Dictionary<string, string>();
				dynamic f = JsonConvert.DeserializeObject(filter);
				foreach (var nameValuePair in f)
				{
					if (nameValuePair.value == null || nameValuePair.value.ToString() == null || nameValuePair.value.ToString() == "")
						continue;
					string name = nameValuePair.name;
					string value = nameValuePair.value;
					if (value == "on" && name.StartsWith("Is"))
						filters.Add(name, "true");
					else
						filters.Add(name, value);
				}
				List<string> includedColumns = new List<string>();
				dynamic c = JsonConvert.DeserializeObject(columns);
				foreach (var nameValuePair in c)
				{
					if (nameValuePair.value == null || nameValuePair.value.ToString() == null || nameValuePair.value.ToString() == "")
						continue;
					string value = nameValuePair.value;
					if (value == "on")
						includedColumns.Add(nameValuePair.name.ToString());
				}
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				report = mgrMembers.RequestReport(filters, includedColumns);
				var file = new FileInfo(mgrMembers.ExportmembersReport(filters, includedColumns));
				report = report.Replace("RESULT", "Download the report <a href='FILE_NAME'>here</a>".Replace("FILE_NAME", "/Documents/Membership/" + file.Name));
				return Json(new { ok = true, data = report, fileName = file.Name });
			}
			catch (Exception ex)
			{
				report = report.Replace("RESULT", "<span style='color: #ff0000;'>" + ex.Message + "</span>");
				return Json(new { ok = false, data = report, message = ex.Message });
			}
		}

		public JsonResult SetDocumentRSVP(string memberSoid, string documentSoid)
		{
			try
			{
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.SetDocumentRSVP(memberSoid, documentSoid);
				return Json(new { ok = true, data = DateTime.UtcNow.ToPST().ToString("MM/dd/yyyy") });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult SetPrimaryAddress(string memberSoid, string soid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.SetPrimaryAddress(memberSoid, soid);
			return Json(new { ok = true });
		}

		public JsonResult SetPrimaryPhoneNumber(string memberSoid, string soid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.SetPrimaryPhoneNumber(memberSoid, soid);
			return Json(new { ok = true });
		}

		public JsonResult SetPrimaryEmailAddress(string memberSoid, string soid)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.SetPrimaryEmailAddress(memberSoid, soid);
			return Json(new { ok = true });
		}

		/// <summary>
		/// Archives a Member Change
		/// </summary>
		/// <param name="soid"></param>
		/// <returns></returns>
		public JsonResult Archive(string soid)
		{
			try
			{
				var user = Session["User"] as CommonLayer.Model.Admin.User;
				var mgrMemberChanges = new BusinessLayer.Membership.MemberChangeManager();
				mgrMemberChanges.Archive(soid, user.Soid, user.ScreenName);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult SampleCheckFile(string fileName)
		{
			try
			{
				string root = ConfigurationManager.AppSettings["SourceRoot"];
				DirectoryInfo dirInfo = new DirectoryInfo(root);
				dirInfo = dirInfo.CreateSubdirectory("Checks");
				string fileFullName = Path.Combine(dirInfo.FullName, fileName + ".xlsx");
				var mgrChecks = new BusinessLayer.Membership.CheckManager();
				string sample = mgrChecks.SampleCheckFile(fileFullName);
				return Json(new { ok = true, data = sample });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult DeleteCheckFile(string fileName)
		{
			try
			{
				string root = ConfigurationManager.AppSettings["SourceRoot"];
				DirectoryInfo dirInfo = new DirectoryInfo(root);
				dirInfo = dirInfo.CreateSubdirectory("Checks");
				if (fileName.StartsWith("#"))
				{
					dirInfo = dirInfo.CreateSubdirectory("Archive");
					fileName = fileName.Substring(1);
				}
				string fileFullName = Path.Combine(dirInfo.FullName, fileName + ".xlsx");
				var mgrChecks = new BusinessLayer.Membership.CheckManager();
				mgrChecks.DeleteCheckFile(fileFullName);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult FixMemberLinks()
		{
			try
			{
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.FixLinks();
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}
		#endregion

		#region Schools
		public JsonResult LoginSchool(string userName, string password)
		{
			try
			{
				var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
				string soid = mgrSchools.Login(userName, password);
				var school = mgrSchools.GetSchool(soid);
				Session["School"] = school;
				return Json(new { ok = true, data = soid, message = "" });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, data = ex.Message, message = ex.StackTrace });
			}
		}

		public JsonResult AddSchool()
		{
			var user = Session["User"] as CommonLayer.Model.Admin.User;
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			string schoolSoid = mgrSchools.AddSchool();
			return Json(new { ok = true, data = schoolSoid, message = "" });
		}

		public JsonResult DeleteSchool(string soid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.DeleteSchool(soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult ToggleSchool(string schoolSoid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.ToggleSchool(schoolSoid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult AddSchoolAddress(string schoolSoid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			string addressSoid = mgrSchools.AddAddress(schoolSoid);
			return Json(new { ok = true, data = addressSoid, message = "" });
		}

		public JsonResult DeleteSchoolAddress(string schoolSoid, string soid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.DeleteAddress(schoolSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult SetPrimarySchoolAddress(string schoolSoid, string soid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.SetPrimaryAddress(schoolSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult AddSchoolPhoneNumber(string schoolSoid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			string phoneNumberSoid = mgrSchools.AddPhoneNumber(schoolSoid);
			return Json(new { ok = true, data = phoneNumberSoid, message = "" });
		}

		public JsonResult DeleteSchoolPhoneNumber(string schoolSoid, string soid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.DeletePhoneNumber(schoolSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult SetPrimarySchoolPhoneNumber(string schoolSoid, string soid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.SetPrimaryPhoneNumber(schoolSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult AddSchoolEmailAddress(string schoolSoid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			string emailAddressSoid = mgrSchools.AddEmailAddress(schoolSoid);
			return Json(new { ok = true, data = emailAddressSoid, message = "" });
		}

		public JsonResult DeleteSchoolEmailAddress(string schoolSoid, string soid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.DeleteEmailAddress(schoolSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult SetPrimarySchoolEmailAddress(string schoolSoid, string soid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.SetPrimaryEmailAddress(schoolSoid, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult ResetSchools()
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.ResetSchools();
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult VerifySchool(string schoolSoid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.Verify(schoolSoid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult CreateNomination(int year, string schoolSoid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.Nominate(year, schoolSoid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult LogoutSchool()
		{
			Session.Remove("School");
			return Json(new { ok = true });
		}

		public JsonResult ImportSchools()
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.ImportSchools();
			return Json(new { ok = true });
		}

		public JsonResult DeleteAllSchools()
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			mgrSchools.DeleteAllSchools();
			return Json(new { ok = true });
		}
		#endregion

		#region Nominations
		public JsonResult SubmitNomination(int year, string soid)
		{
			var mgrNominationProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			mgrNominationProcesses.SubmitNomination(year, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult RevertNomination(int year, string soid)
		{
			var mgrNominationProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			mgrNominationProcesses.RevertNomination(year, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult ToggleNomineeFlag(int year, string nominationSoid, string flag)
		{
			var mgrNominationProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			mgrNominationProcesses.ToggleNominationFlag(year, nominationSoid, flag);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult DeleteNomination(int year, string soid)
		{
			var mgrNominationProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			mgrNominationProcesses.DeleteNomination(year, soid);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult ImportNominations(string fileWebName)
		{
			var mgrNominationProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			mgrNominationProcesses.ImportNominations(fileWebName.SubstringFromLast("/"), fileWebName.SubstringToLast("/"));
			return Json(new { ok = true });
		}

		public JsonResult DeleteAllNominations(int year)
		{
			var mgrNominationProcess = new BusinessLayer.Nomination.NominationProcessManager();
			mgrNominationProcess.DeleteAllNominations(year);
			return Json(new { ok = true });
		}

		public JsonResult SetDocsSentOn(int year, DateTime docsSentOn)
		{
			var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			mgrProcesses.SetDocsSentOn(year, docsSentOn);
			return Json(new { ok = true });
		}

		public JsonResult CopyToApplication(int year, string nominationSoid)
		{
			var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			mgrProcesses.CopyToApplication(year, nominationSoid);
			return Json(new { ok = true });
		}

		public JsonResult CreateMasonicNomination()
		{
			var mgrNominations = new BusinessLayer.Nomination.NominationProcessManager();
			string nominationSoid = mgrNominations.CreateMasonicNomination();
			return Json(new { ok = true, data = nominationSoid });
		}

		public JsonResult RefreshSchoolUserName(string soid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			var school = mgrSchools.GetSchool(soid);
			school.UserName = school.Name.ToUpper().Replace(" ", "").Substring(0, 8);
			mgrSchools.SaveSchool(school);
			return Json(new { ok = true });
		}

		public JsonResult RefreshSchoolPassword(string soid)
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			var school = mgrSchools.GetSchool(soid);
			school.Password = Guid.NewGuid().ToString().Substring(0, 8);
			mgrSchools.SaveSchool(school);
			return Json(new { ok = true });
		}
		#endregion

		#region Application Form
		public JsonResult AdjustApplicationForm()
		{
			var mgrFields = new BusinessLayer.Nomination.ApplicationFieldManager();
			mgrFields.AdjustApplicationForm();
			return Json(new { ok = true });
		}

		public JsonResult DeleteApplicationField(string soid)
		{
			var mgrApplicationFields = new BusinessLayer.Nomination.ApplicationFieldManager();
			mgrApplicationFields.DeleteApplicationField(soid);
			return Json(new { ok = true });
		}

		public JsonResult ImportApplicationForm()
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.ImportApplicationForm();
			return Json(new { ok = true });
		}
		#endregion

		#region Applications
		public JsonResult CreateApplications()
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.CreateApplications();
			return Json(new { ok = true });
		}

		public JsonResult LoginApplicant(string userName, string password)
		{
			try
			{
				var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
				string soid = mgrApplications.LoginApplicant(userName, password);
				Session["Applicant"] = mgrApplications.GetApplication(soid);
				return Json(new { ok = true, data = soid, message = "" });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, data = ex.Message, message = ex.StackTrace });
			}
		}

		public JsonResult LogoutApplicant()
		{
			Session.Remove("Applicant");
			return Json(new { ok = true });
		}

		public JsonResult AddDependent(string applicationSoid)
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.AddDependent(applicationSoid);
			Session["Applicant"] = mgrApplications.GetApplication(applicationSoid);
			return Json(new { ok = true });
		}

		public JsonResult ImportApplications(string fileWebName)
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.ImportApplications(fileWebName.SubstringFromLast("/"), fileWebName.SubstringToLast("/"));
			return Json(new { ok = true });
		}

		public JsonResult DeleteApplication(string soid)
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.DeleteApplication(soid);
			return Json(new { ok = true });
		}

		public JsonResult DeleteDependent(string applicationSoid, string dependentSoid)
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.DeleteDependent(applicationSoid, dependentSoid);
			Session["Applicant"] = mgrApplications.GetApplication(applicationSoid);
			return Json(new { ok = true });
		}

		public JsonResult DeleteAllApplications()
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.DeleteAllApplications();
			return Json(new { ok = true });
		}

		public JsonResult SubmitApplication(string applicationSoid)
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.SubmitApplication(applicationSoid);
			return Json(new { ok = true });
		}

		public JsonResult RankApplicants(int year)
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.RankApplicants(year);
			return Json(new { ok = true });
		}

		public JsonResult DownloadSelectionPackage()
		{
			var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			string fileName = mgrProcesses.BuildSelectionPackage();
			return Json(new { ok = true, data = fileName, message = "" });
		}

		public JsonResult ToggleApplicationFlag(string applicationSoid, string flag)
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.ToggleApplicationFlag(applicationSoid, flag);
			return Json(new { ok = true, data = "", message = "" });
		}

		public JsonResult ToggleApplicationStatus(string soid, string status)
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.ToggleApplicationStatus(soid, status);
			var report = new
			{
				Approved = mgrApplications.ApplicationCountByStatus("Approved"),
				Pending = mgrApplications.ApplicationCountByStatus("Pending"),
				Rejected = mgrApplications.ApplicationCountByStatus("Rejected"),
				Alternate = mgrApplications.ApplicationCountByStatus("Alternate"),
				Underachiever = mgrApplications.ApplicationCountByStatus("Underachiever"),
				Declined = mgrApplications.ApplicationCountByStatus("Declined"),
				NotConsidered = mgrApplications.ApplicationCountByStatus("Not Considered")
			};
			return Json(new { ok = true, data = report, message = "" });
		}

		public JsonResult ResetApplicantStatus()
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplications.ResetApplicantStatus();
			var report = new
			{
				Approved = mgrApplications.ApplicationCountByStatus("Approved"),
				Pending = mgrApplications.ApplicationCountByStatus("Pending"),
				Rejected = mgrApplications.ApplicationCountByStatus("Rejected"),
				Alternate = mgrApplications.ApplicationCountByStatus("Alternate"),
				Underachiever = mgrApplications.ApplicationCountByStatus("Underachiever"),
				Declined = mgrApplications.ApplicationCountByStatus("Declined"),
				NotConsidered = mgrApplications.ApplicationCountByStatus("Not Considered")
			};
			return Json(new { ok = true, data = report, message = "" });
		}

		public JsonResult SelectionMetrics()
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			var report = new
			{
				Approved = mgrApplications.ApplicationCountByStatus("Approved"),
				Pending = mgrApplications.ApplicationCountByStatus("Pending"),
				Rejected = mgrApplications.ApplicationCountByStatus("Rejected"),
				Alternate = mgrApplications.ApplicationCountByStatus("Alternate"),
				Underachiever = mgrApplications.ApplicationCountByStatus("Underachiever"),
				Declined = mgrApplications.ApplicationCountByStatus("Declined"),
				NotConsidered = mgrApplications.ApplicationCountByStatus("Not Considered")
			};
			return Json(new { ok = true, data = report, message = "" });
		}

		public JsonResult DownloadNotifications()
		{
			var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
			string fileName = mgrApplications.BuildNotifications();
			return Json(new { ok = true, data = fileName, message = "" });
		}

		public JsonResult FixMomDad()
		{
			try
			{
				var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
				foreach (var application in mgrApplications.GetApplicationList().Where(a => a.Year == DateTime.Today.Year))
				{
					foreach (var dependent in application.ApplicationDependents)
					{
						float buffer = dependent.MotherDegree;
						dependent.MotherDegree = dependent.FatherDegree;
						dependent.FatherDegree = buffer;
					}
					mgrApplications.SaveApplication(application);
				}
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}
		#endregion

		#region Candidates
		public JsonResult CreateCandidates()
		{
			var mgrCandidates = new BusinessLayer.Nomination.CandidateManager();
			mgrCandidates.CreateCandidates();
			return Json(new { ok = true });
		}

		public JsonResult ResetCandidates()
		{
			var mgrCandidates = new BusinessLayer.Nomination.CandidateManager();
			mgrCandidates.ResetCandidates();
			return Json(new { ok = true });
		}

		public JsonResult RefreshStatuses()
		{
			var mgrCandidates = new BusinessLayer.Nomination.CandidateManager();
			mgrCandidates.RefreshStatuses();
			return Json(new { ok = true });
		}

		public JsonResult CreateMembers()
		{
			var mgrCandidates = new BusinessLayer.Nomination.CandidateManager();
			mgrCandidates.CreateMembers();
			return Json(new { ok = true });
		}

		public JsonResult ImportCandidates(string fileWebName)
		{
			var mgrCandidates = new BusinessLayer.Nomination.CandidateManager();
			mgrCandidates.ImportCandidates(fileWebName.SubstringFromLast("/"), fileWebName.SubstringToLast("/"));
			return Json(new { ok = true });
		}

		public JsonResult ToggleCandidateStatus(string soid, string status)
		{
			var mgrCandidates = new BusinessLayer.Nomination.CandidateManager();
			mgrCandidates.ToggleCandidateStatus(soid, status);
			var report = new
			{
				Approved = mgrCandidates.CandidateCountByStatus("Approved"),
				Pending = mgrCandidates.CandidateCountByStatus("Pending"),
				Rejected = mgrCandidates.CandidateCountByStatus("Rejected"),
				Alternate = mgrCandidates.CandidateCountByStatus("Alternate"),
				Underachiever = mgrCandidates.CandidateCountByStatus("Underachiever"),
			};
			return Json(new { ok = true, data = report, message = "" });
		}

		public JsonResult AdjustTravelCost(int year)
		{
			var mgrCandidates = new BusinessLayer.Nomination.CandidateManager();
			mgrCandidates.AdjustTravelCost(year);
			return Json(new { ok = true });
		}
		#endregion

		#region Interview
		public JsonResult AddInterviewTeam(int year)
		{
			var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			mgrProcesses.AddInterviewTeam(year);
			return Json(new { ok = true });
		}

		public JsonResult AdjustTeamCount(int year)
		{
			var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			mgrProcesses.AdjustTeamCount(year);
			return Json(new { ok = true });
		}

		public JsonResult DeleteInterviewTeam(int year, string interviewTeamSoid)
		{
			var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
			mgrProcesses.DeleteInterviewTeam(year, interviewTeamSoid);
			return Json(new { ok = true });
		}

		public JsonResult AddInterviewer(int year, string interviewTeamSoid, string memberSoid, string memberName, bool isTrustee, bool isAdvisor)
		{
			try
			{
				var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
				string message = mgrProcesses.AddInterviewer(year, interviewTeamSoid, memberSoid, memberName, isTrustee, isAdvisor);
				return Json(new { ok = true, message = message });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}

		public JsonResult DeleteInterviewer(int year, string interviewTeamSoid, string interviewerSoid)
		{
			try
			{
				var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
				string message = mgrProcesses.DeleteInterviewer(year, interviewTeamSoid, interviewerSoid);
				return Json(new { ok = true, message = message });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}

		public JsonResult ResetSchedule(int year)
		{
			try
			{
				var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
				mgrProcesses.ResetSchedule(year);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}

		public JsonResult Resynch(int year)
		{
			try
			{
				var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
				mgrProcesses.Resynch(year);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}

		public JsonResult CreateSchedule(int year)
		{
			try
			{
				var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
				mgrProcesses.CreateSchedule(year);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}

		public JsonResult SwitchSlots(int year, int slot1, int slot2)
		{
			try
			{
				var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
				mgrProcesses.SwitchSlots(year, slot1, slot2);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}
		#endregion

		#region Decision
		public JsonResult ToggleDecisionStatus(string soid, string status)
		{
			var mgrCandidates = new BusinessLayer.Nomination.CandidateManager();
			mgrCandidates.ToggleCandidateDecision(soid, status);
			var report = new
			{
				Approved = mgrCandidates.CandidateCountByStatus("Approved"),
				Pending = mgrCandidates.CandidateCountByStatus("Pending"),
				Rejected = mgrCandidates.CandidateCountByStatus("Rejected"),
				Alternate = mgrCandidates.CandidateCountByStatus("Alternate"),
				Underachiever = mgrCandidates.CandidateCountByStatus("Underachiever"),
			};
			return Json(new { ok = true, data = report, message = "" });
		}

		public JsonResult ResetDecision()
		{
			var mgrCandidates = new BusinessLayer.Nomination.CandidateManager();
			mgrCandidates.ResetDecisions();
			return Json(new { ok = true });
		}
		#endregion

		#region Banquets
		public JsonResult AddBanquetArea()
		{
			var mgrBanquetAreas = new BusinessLayer.Banquets.BanquetAreaManager();
			mgrBanquetAreas.AddBanquetArea();
			return Json(new { ok = true });
		}

		public JsonResult DeleteBanquetArea(string id)
		{
			var mgrBanquetAreas = new BusinessLayer.Banquets.BanquetAreaManager();
			mgrBanquetAreas.DeleteBanquetArea(id);
			return Json(new { ok = true });
		}

		public JsonResult CreateBanquets()
		{
			var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.CreateBanquets();
			return Json(new { ok = true });
		}

		public JsonResult ResetBanquetProcesses()
		{
			var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.ResetBanquetProcesses();
			return Json(new { ok = true });
		}

		public JsonResult SynchronizeBanquetWithArea(string banquetSoid)
		{
			var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.SynchronizeBanquetWithArea(banquetSoid);
			return Json(new { ok = true });
		}

		public JsonResult ResetAttendance(string banquetSoid)
		{
			var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.ResetAttendance(banquetSoid);
			return Json(new { ok = true });
		}

		public JsonResult AddMemberToBanquet(string banquetSoid, string memberSoid)
		{
			var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.AddMemberToBanquet(banquetSoid, memberSoid);
			return Json(new { ok = true });
		}

		public JsonResult AddGuest(string banquetSoid, string attendanceSoid)
		{
			var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
			int count = mgrBanquetProcesses.AddGuest(banquetSoid, attendanceSoid);
			return Json(new { ok = true, data = count });
		}

		public JsonResult RemoveGuest(string banquetSoid, string attendanceSoid, string guestSoid)
		{
			var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
			int count = mgrBanquetProcesses.RemoveGuest(banquetSoid, attendanceSoid, guestSoid);
			return Json(new { ok = true, data = count });
		}

		public JsonResult RemoveMemberFromBanquet(string banquetSoid, string memberSoid)
		{
			var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.RemoveMemberFromBanquet(banquetSoid, memberSoid);
			return Json(new { ok = true });
		}

		public JsonResult SearchMember(string memberName)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberCacheManager();
			var qry = mgrMembers.GetMemberCacheList().Where(m => m.NameFull.ToLower().Contains(memberName.ToLower())).OrderBy(m => m.NameFull);
			return Json(new { ok = true, data = qry });
		}

		public JsonResult AddTable(string banquetSoid)
		{
			try
			{
				var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
				mgrBanquetProcesses.AddTable(banquetSoid);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult RemoveTable(string banquetSoid)
		{
			try
			{
				var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
				mgrBanquetProcesses.RemoveTable(banquetSoid);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult AssignTable(string banquetSoid, string attendanceSoids, int tableIndex)
		{
			try
			{
				var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
				mgrBanquetProcesses.AssignTable(banquetSoid, attendanceSoids, tableIndex);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult SetStatus(string banquetSoid, string attendanceSoid, bool present)
		{
			try
			{
				var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
				if (attendanceSoid.IndexOf("-") < 0)
					mgrBanquetProcesses.SetAttendanceStatus(banquetSoid, attendanceSoid, present);
				else
				{
					string guestSoid = attendanceSoid.SubstringFrom("-", false);
					attendanceSoid = attendanceSoid.SubstringTo("-", false);
					mgrBanquetProcesses.SetAttendanceGuestStatus(banquetSoid, attendanceSoid, guestSoid, present);
				}
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult CreateDocuments(string banquetSoid)
		{
			try
			{
				var mgrDocumentTypes = new BusinessLayer.Communication.DocumentTypeManager();
				mgrDocumentTypes.CreateBanquetInvitationDocuments(banquetSoid);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult RelinkMembersToBanquets()
		{
			var mgrProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
			return Json(new { ok = true, data = mgrProcesses.RelinkMembersToBanquets() });
		}
		#endregion

		#region Emails
		public JsonResult SendEmailPasswordRecovery(string emailAddress)
		{
			try
			{
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.SendEmailPasswordRecovery(emailAddress);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult SendEmailNewSiteCredentials(string memberSoid)
		{
			try
			{
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.SendEmailWelcomeNewStudent(memberSoid);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		public JsonResult SendEmailBanquetInvitation(string banquetSoid)
		{
			try
			{
				var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
				int count = mgrBanquetProcesses.SendEmailBanquetInvitation(banquetSoid, IsProduction);
				return Json(new { ok = true, data = string.Format("{0} sent", count) });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}

		public JsonResult SendEmailBanquetInvitation1(string memberSoid, string banquetSoid)
		{
			try
			{
				var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
				int count = mgrBanquetProcesses.SendEmailBanquetInvitation(memberSoid, banquetSoid, IsProduction);
				return Json(new { ok = true, data = string.Format("{0} sent", count) });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}

		public JsonResult SentBanquetTestEmails(string banquetSoid)
		{
			try
			{
				var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
				mgrBanquetProcesses.TestBanquetEmails(banquetSoid);
				return Json(new { ok = true });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message, data = ex.StackTrace });
			}
		}

		public JsonResult SendEmailOneTimeBonus()
		{
			try
			{
				var mgrEmailsSent = new BusinessLayer.Communication.EmailSentManager();
				int count = mgrEmailsSent.SendEmailOneTimeBonus();
				return Json(new { ok = true, data = string.Format("{0} sent", count) });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, message = ex.Message });
			}
		}

		private bool IsProduction
		{
			get
			{
				if (ConfigurationManager.AppSettings.AllKeys.Contains("Production"))
					return ConfigurationManager.AppSettings["Production"] == "yes";
				return true;
			}
		}
		#endregion

		#region Serialization
		#region Admin
		public JsonResult BackupAdminReportDefinitionToXml()
		{
			var mgrReportDefinitions = new BusinessLayer.Admin.ReportDefinitionManager();
			mgrReportDefinitions.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreAdminReportDefinitionFromXml(bool clearExisting)
		{
			var mgrReportDefinitions = new BusinessLayer.Admin.ReportDefinitionManager();
			mgrReportDefinitions.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupAdminReportToXml()
		{
			var mgrReport = new BusinessLayer.Admin.ReportManager();
			mgrReport.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreAdminReportFromXml(bool clearExisting)
		{
			var mgrReport = new BusinessLayer.Admin.ReportManager();
			mgrReport.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupAdminTaskToXml()
		{
			var mgrTask = new BusinessLayer.Admin.TaskManager();
			mgrTask.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreAdminTaskFromXml(bool clearExisting)
		{
			var mgrTask = new BusinessLayer.Admin.TaskManager();
			mgrTask.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupAdminUserToXml()
		{
			var mgrUser = new BusinessLayer.Admin.UserManager();
			mgrUser.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreAdminUserFromXml(bool clearExisting)
		{
			var mgrUser = new BusinessLayer.Admin.UserManager();
			mgrUser.Restore(clearExisting);
			return Json(new { ok = true });
		}
		#endregion

		#region Analytics
		public JsonResult BackupAnalyticsAccountLoginToXml()
		{
			var mgrAccountLogin = new BusinessLayer.Analytics.AccountUsageManager();
			mgrAccountLogin.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreAnalyticsAccountLoginFromXml(bool clearExisting)
		{
			var mgrAccountLogin = new BusinessLayer.Analytics.AccountLoginManager();
			mgrAccountLogin.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupAnalyticsAccountUsageToXml()
		{
			var mgrAccountUsage = new BusinessLayer.Analytics.AccountUsageManager();
			mgrAccountUsage.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreAnalyticsAccountUsageFromXml(bool clearExisting)
		{
			var mgrAccountUsage = new BusinessLayer.Analytics.AccountUsageManager();
			mgrAccountUsage.Restore(clearExisting);
			return Json(new { ok = true });
		}
		#endregion

		#region Banquets
		public JsonResult BackupBanquetAreaToXml()
		{
			var mgrBanquetAreaes = new BusinessLayer.Banquets.BanquetAreaManager();
			mgrBanquetAreaes.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreBanquetAreaFromXml(bool clearExisting)
		{
			var mgrBanquetAreaes = new BusinessLayer.Banquets.BanquetAreaManager();
			mgrBanquetAreaes.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupBanquetProcessToXml()
		{
			var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreBanquetProcessFromXml(bool clearExisting)
		{
			var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.Restore(clearExisting);
			return Json(new { ok = true });
		}
		#endregion

		#region Comminucation
		public JsonResult BackupCommunicationAdvisorEvaluationToXml()
		{
			var mgrAdvisorEvaluation = new BusinessLayer.Communication.AdvisorEvaluationManager();
			mgrAdvisorEvaluation.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreCommunicationAdvisorEvaluationFromXml(bool clearExisting)
		{
			var mgrAdvisorEvaluation = new BusinessLayer.Communication.AdvisorEvaluationManager();
			mgrAdvisorEvaluation.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupCommunicationBlogPostToXml()
		{
			var mgrBlogPost = new BusinessLayer.Communication.BlogPostManager();
			mgrBlogPost.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreCommunicationBlogPostFromXml(bool clearExisting)
		{
			var mgrBlogPost = new BusinessLayer.Communication.BlogPostManager();
			mgrBlogPost.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupCommunicationDocumentTypeToXml()
		{
			var mgrDocumentType = new BusinessLayer.Communication.DocumentTypeManager();
			mgrDocumentType.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreCommunicationDocumentTypeFromXml(bool clearExisting)
		{
			var mgrDocumentType = new BusinessLayer.Communication.DocumentTypeManager();
			mgrDocumentType.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupCommunicationEmailSentToXml()
		{
			var mgrEmailSent = new BusinessLayer.Communication.EmailSentManager();
			mgrEmailSent.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreCommunicationEmailSentFromXml(bool clearExisting)
		{
			var mgrEmailSent = new BusinessLayer.Communication.EmailSentManager();
			mgrEmailSent.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupCommunicationGraduateFormToXml()
		{
			var mgrGraduateForm = new BusinessLayer.Communication.GraduateFormManager();
			mgrGraduateForm.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreCommunicationGraduateFormFromXml(bool clearExisting)
		{
			var mgrGraduateForm = new BusinessLayer.Communication.GraduateFormManager();
			mgrGraduateForm.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupCommunicationNoteToXml()
		{
			var mgrNote = new BusinessLayer.Communication.NoteManager();
			mgrNote.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreCommunicationNoteFromXml(bool clearExisting)
		{
			var mgrNote = new BusinessLayer.Communication.NoteManager();
			mgrNote.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupCommunicationStudentEvaluationToXml()
		{
			var mgrStudentEvaluation = new BusinessLayer.Communication.StudentEvaluationManager();
			mgrStudentEvaluation.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreCommunicationStudentEvaluationFromXml(bool clearExisting)
		{
			var mgrStudentEvaluation = new BusinessLayer.Communication.StudentEvaluationManager();
			mgrStudentEvaluation.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupCommunicationTranscriptFormToXml()
		{
			var mgrTranscriptForm = new BusinessLayer.Communication.TranscriptFormManager();
			mgrTranscriptForm.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreCommunicationTranscriptFormFromXml(bool clearExisting)
		{
			var mgrTranscriptForm = new BusinessLayer.Communication.TranscriptFormManager();
			mgrTranscriptForm.Restore(clearExisting);
			return Json(new { ok = true });
		}
		#endregion

		#region Membership
		public JsonResult BackupMembershipCheckToXml()
		{
			var mgrMembershipCheckes = new BusinessLayer.Membership.CheckManager();
			mgrMembershipCheckes.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreMembershipCheckFromXml(bool clearExisting)
		{
			var mgrMembershipCheckes = new BusinessLayer.Membership.CheckManager();
			mgrMembershipCheckes.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupMembershipMemberCacheToXml()
		{
			var mgrMemberCachees = new BusinessLayer.Membership.MemberCacheManager();
			mgrMemberCachees.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreMembershipMemberCacheFromXml(bool clearExisting)
		{
			var mgrMemberCaches = new BusinessLayer.Membership.MemberCacheManager();
			mgrMemberCaches.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupMembershipMemberToXml()
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreMembershipMemberFromXml(bool clearExisting)
		{
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			mgrMembers.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupMembershipAlumniGroupToXml()
		{
			var mgrAlumniGroup = new BusinessLayer.Membership.AlumniGroupManager();
			mgrAlumniGroup.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreMembershipAlumniGroupFromXml(bool clearExisting)
		{
			var mgrAlumniGroup = new BusinessLayer.Membership.AlumniGroupManager();
			mgrAlumniGroup.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupMembershipMemberChangeToXml()
		{
			var mgrMemberChange = new BusinessLayer.Membership.MemberChangeManager();
			mgrMemberChange.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreMembershipMemberChangeFromXml(bool clearExisting)
		{
			var mgrMemberChange = new BusinessLayer.Membership.MemberChangeManager();
			mgrMemberChange.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupMembershipNoteToXml()
		{
			var mgrNote = new BusinessLayer.Membership.NoteManager();
			mgrNote.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreMembershipNoteFromXml(bool clearExisting)
		{
			var mgrNote = new BusinessLayer.Membership.NoteManager();
			mgrNote.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupMembershipUniversityToXml()
		{
			var mgrUniversity = new BusinessLayer.Membership.UniversityManager();
			mgrUniversity.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreMembershipUniversityFromXml(bool clearExisting)
		{
			var mgrUniversity = new BusinessLayer.Membership.UniversityManager();
			mgrUniversity.Restore(clearExisting);
			return Json(new { ok = true });
		}
		#endregion

		#region Nomination
		public JsonResult BackupNominationApplicationFieldToXml()
		{
			var mgrApplicationField = new BusinessLayer.Nomination.ApplicationFieldManager();
			mgrApplicationField.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreNominationApplicationFieldFromXml(bool clearExisting)
		{
			var mgrApplicationField = new BusinessLayer.Nomination.ApplicationFieldManager();
			mgrApplicationField.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupNominationApplicationToXml()
		{
			var mgrApplication = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplication.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreNominationApplicationFromXml(bool clearExisting)
		{
			var mgrApplication = new BusinessLayer.Nomination.ApplicationManager();
			mgrApplication.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupNominationCandidateToXml()
		{
			var mgrCandidate = new BusinessLayer.Nomination.CandidateManager();
			mgrCandidate.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreNominationCandidateFromXml(bool clearExisting)
		{
			var mgrCandidate = new BusinessLayer.Nomination.CandidateManager();
			mgrCandidate.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupNominationNominationProcessToXml()
		{
			var mgrNominationProcess = new BusinessLayer.Nomination.NominationProcessManager();
			mgrNominationProcess.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreNominationNominationProcessFromXml(bool clearExisting)
		{
			var mgrNominationProcess = new BusinessLayer.Nomination.NominationProcessManager();
			mgrNominationProcess.Restore(clearExisting);
			return Json(new { ok = true });
		}

		public JsonResult BackupNominationSchoolToXml()
		{
			var mgrSchool = new BusinessLayer.Nomination.SchoolManager();
			mgrSchool.Backup();
			return Json(new { ok = true });
		}

		public JsonResult RestoreNominationSchoolFromXml(bool clearExisting)
		{
			var mgrSchool = new BusinessLayer.Nomination.SchoolManager();
			mgrSchool.Restore(clearExisting);
			return Json(new { ok = true });
		}
		#endregion

		public JsonResult ArchiveBackup()
		{
			try
			{
				var mgrSerialization = new BusinessLayer.Admin.SerializationManager();
				string fileName = mgrSerialization.ArchiveBackup();
				string message = "archiving...";
				return Json(new { ok = true, data = fileName, message = message });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, data = ex.StackTrace, message = ex.Message });
			}
		}

		public JsonResult GetBackupArchives()
		{
			try
			{
				var mgrSerialization = new BusinessLayer.Admin.SerializationManager();
				List<string> fileNames = mgrSerialization.GetBackupArchives();
				return Json(new { ok = true, data = fileNames.OrderByDescending(x => x) });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, data = ex.StackTrace, message = ex.Message });
			}
		}

		public JsonResult ExtractBackup(string fileName)
		{
			try
			{
				var mgrSerialization = new BusinessLayer.Admin.SerializationManager();
				string message = mgrSerialization.ExtractBackup(fileName);
				return Json(new { ok = true, data = fileName, message = message });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, data = ex.StackTrace, message = ex.Message });
			}
		}

		public JsonResult GetZippingProgress()
		{
			try
			{
				var mgrSerialization = new BusinessLayer.Admin.SerializationManager();
				int progress = mgrSerialization.Progress();
				string fileName = mgrSerialization.FileZipping();
				return Json(new { ok = true, data = progress, message = fileName });
			}
			catch (Exception ex)
			{
				return Json(new { ok = false, data = ex.StackTrace, message = ex.Message });
			}
		}
		#endregion

		public JsonResult Update(string pageName, string controlName, string data)
		{
			var user = Session["User"] as CommonLayer.Model.Admin.User;
			string userName = user.ScreenName;
			string userSoid = user.Soid;
			string ipAddress = Request.ServerVariables["REMOTE_ADDR"];
			data = HttpUtility.UrlDecode(data);
			string[] bits = pageName.Split('/');
			string[] memberBits = controlName.Split('-');
			string soid = memberBits.First();
			string fieldName = memberBits.Last();
			LC.Core.Engine.Utility.UpdateResult updateResult = null;
			switch (pageName)
			{
				case "Member":
				case "Member1":
				case "Member2":
				case "Member3":
					var mgrMember = new BusinessLayer.Membership.MemberManager();
					var member = mgrMember.GetMember(memberBits.Last());
					string oldValue = string.Format("{0}", member.GetValue(memberBits.First()));
					updateResult = mgrMember.Update(userName, userSoid, ipAddress, memberBits.First(), memberBits.Last(), data);
					if (updateResult.Changed)
					{
						var mgrMemberCache = new BusinessLayer.Membership.MemberCacheManager();
						mgrMemberCache.Refresh();
						var mgrMemberChange = new BusinessLayer.Membership.MemberChangeManager();
						mgrMemberChange.RecordChange(updateResult, oldValue);
					}
					break;
				case "MemberAddress":
					var mgrMemberAddress = new BusinessLayer.Membership.MemberManager();
					updateResult = mgrMemberAddress.UpdateAddress(fieldName, data);
					break;
				case "MemberPhoneNumber":
					var mgrMemberPhoneNumber = new BusinessLayer.Membership.MemberManager();
					updateResult = mgrMemberPhoneNumber.UpdatePhoneNumber(fieldName, data);
					break;
				case "MemberEmailAddress":
					var mgrMemberEmailAddress = new BusinessLayer.Membership.MemberManager();
					updateResult = mgrMemberEmailAddress.UpdateEmailAddress(fieldName, data);
					break;
				case "MemberProbation":
					var mgrMemberProbation = new BusinessLayer.Membership.MemberManager();
					updateResult = mgrMemberProbation.UpdateProbation(fieldName, data);
					break;
				case "MemberLeave":
					var mgrMemberLeave = new BusinessLayer.Membership.MemberManager();
					updateResult = mgrMemberLeave.UpdateLeave(fieldName, data);
					break;
				case "MemberTranscript":
					var mgrMemberTranscripts = new BusinessLayer.Membership.MemberManager();
					updateResult = mgrMemberTranscripts.UpdateTranscript(fieldName, data);
					break;
				case "Check":
					var mgrChecks = new BusinessLayer.Membership.CheckManager();
					updateResult = mgrChecks.Update(userName, userSoid, ipAddress, soid, fieldName, data);
					mgrChecks.RefreshCheck(updateResult.Soid);
					break;
				case "School":
					var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
					updateResult = mgrSchools.Update(userName, userSoid, ipAddress, soid, fieldName, data);
					break;
				case "SchoolAddress":
					var mgrSchoolAddress = new BusinessLayer.Nomination.SchoolManager();
					updateResult = mgrSchoolAddress.UpdateAddress(fieldName, data);
					break;
				case "SchoolPhoneNumber":
					var mgrSchoolPhoneNumber = new BusinessLayer.Nomination.SchoolManager();
					updateResult = mgrSchoolPhoneNumber.UpdatePhoneNumber(fieldName, data);
					break;
				case "SchoolEmailAddress":
					var mgrSchoolEmailAddress = new BusinessLayer.Nomination.SchoolManager();
					updateResult = mgrSchoolEmailAddress.UpdateEmailAddress(fieldName, data);
					break;
				case "Process":
					var mgrProcesses = new BusinessLayer.Nomination.NominationProcessManager();
					updateResult = mgrProcesses.Update(userName, userSoid, ipAddress, soid, fieldName, data);
					break;
				case "Interview":
					var mgrInterview = new BusinessLayer.Nomination.NominationProcessManager();
					//updateResult = mgrInterview.UpdateInterview(fieldName, data);
					break;
				case "Nomination":
					var mgrNominationProcesses = new BusinessLayer.Nomination.NominationProcessManager();
					//updateResult = mgrNominationProcesses.UpdateNomination(fieldName, data);
					break;
				case "ApplicationFields":
					var mgrApplicationFields = new BusinessLayer.Nomination.ApplicationFieldManager();
					updateResult = mgrApplicationFields.Update(userName, userSoid, ipAddress, soid, fieldName, data);
					break;
				case "Application":
					var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
					updateResult = mgrApplications.Update(userName, userSoid, ipAddress, soid, fieldName, data);
					break;
				case "ApplicationSelf":
					var mgrApplicationsS = new BusinessLayer.Nomination.ApplicationManager();
					updateResult = mgrApplicationsS.UpdateApplicationSelf(fieldName, data);
					break;
				case "ApplicationParent":
					var mgrApplicationsP = new BusinessLayer.Nomination.ApplicationManager();
					updateResult = mgrApplicationsP.UpdateApplicationParents(fieldName, data);
					break;
				case "ApplicationDependent":
					var mgrApplicationsD = new BusinessLayer.Nomination.ApplicationManager();
					updateResult = mgrApplicationsD.UpdateApplicationDependent(fieldName, data);
					break;
				case "CandidateDistance":
					var mgrCandidateAddress = new BusinessLayer.Nomination.CandidateManager();
					updateResult = mgrCandidateAddress.Update(userName, userSoid, ipAddress, soid, fieldName, data);
					break;
				case "Candidate":
					var mgrCandidate = new BusinessLayer.Nomination.CandidateManager();
					updateResult = mgrCandidate.Update(userName, userSoid, ipAddress, soid, fieldName, data);
					break;
				case "CandidateGuest":
					var mgrCandidateGuest = new BusinessLayer.Nomination.CandidateManager();
					updateResult = mgrCandidateGuest.UpdateGuest(fieldName, data);
					break;
				case "BanquetArea":
					var mgrBanquetArea = new BusinessLayer.Banquets.BanquetAreaManager();
					updateResult = mgrBanquetArea.Update(userName, userSoid, ipAddress, soid, fieldName, data);
					break;
				case "BanquetProcess":
					var mgrBanquetProcess = new BusinessLayer.Banquets.BanquetProcessManager();
					updateResult = mgrBanquetProcess.Update(userName, userSoid, ipAddress, soid, fieldName, data);
					break;
				case "Banquet":
					var mgrBanquet = new BusinessLayer.Banquets.BanquetProcessManager();
					updateResult = mgrBanquet.UpdateBanquet(fieldName, data);
					break;
				case "BanquetAttendance":
					var mgrBanquetAttendance = new BusinessLayer.Banquets.BanquetProcessManager();
					updateResult = mgrBanquetAttendance.UpdateBanquetAttendance(fieldName, data);
					break;
				case "BanquetGuest":
					var mgrBanquetGuest = new BusinessLayer.Banquets.BanquetProcessManager();
					updateResult = mgrBanquetGuest.UpdateBanquetGuest(fieldName, data);
					break;
			}
			string message = null;
			if (updateResult == null)
				message = string.Format("Page '{0}' not found", pageName);
			return Json(new { ok = true, data = updateResult, message = message });
		}

		public JsonResult VoidDate(int year, string objectName, string fieldName, string soid)
		{
			var user = Session["User"] as CommonLayer.Model.Admin.User;
			LC.Core.Engine.Utility.UpdateResult updateResult = null;
			switch (objectName)
			{
				case "Nomination":
					var mgrNominationProcesses = new BusinessLayer.Nomination.NominationProcessManager();
					updateResult = mgrNominationProcesses.VoidDate(year, soid, fieldName);
					break;
				case "Application":
					var mgrApplications = new BusinessLayer.Nomination.ApplicationManager();
					updateResult = mgrApplications.VoidDate(soid, fieldName);
					break;
			}
			return Json(new { ok = true, data = updateResult, message = "" });
		}
	}
}
