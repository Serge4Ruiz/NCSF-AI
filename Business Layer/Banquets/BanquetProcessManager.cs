using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using MongoDB.Driver.Core.Servers;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.BusinessLayer.Banquets
{
	public partial class BanquetProcessManager
	{
		public object GetBanqu { get; set; }

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public CommonLayer.Data.Model.Banquets.BanquetProcess GetCurrentBanquetProcess()
		{
			var filter = new CommonLayer.Data.Filter.Banquets.BanquetProcess();
			filter.Year = DateTime.Today.Year;
			var banquetProcess = Search(filter);
			if (banquetProcess == null || !banquetProcess.Any())
			{
				CreateBanquets();
				banquetProcess = Search(filter);
			}
			return GetBanquetProcess(banquetProcess.FirstOrDefault().Soid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public CommonLayer.Data.Model.Banquets.BanquetProcess ResetCurrentBanquetProcess()
		{
			var banquetProcess = GetBanquetProcessList().FirstOrDefault(bp => bp.Year == DateTime.Today.Year);
			if (banquetProcess != null)
				DeleteBanquetProcess(banquetProcess.Soid);
			CreateBanquets();
			banquetProcess = GetBanquetProcessList().FirstOrDefault(bp => bp.Year == DateTime.Today.Year);
			return banquetProcess;
		}

		/// <summary>
		/// 
		/// </summary>
		public void CreateBanquets()
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.CreateBanquets();
		}

		/// <summary>
		/// 
		/// </summary>
		public void ResetBanquetProcesses()
		{
			foreach (string soid in GetBanquetProcessList().Select(p => p.Soid))
				DeleteBanquetProcess(soid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		public void SynchronizeBanquetWithArea(string banquetSoid)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.SynchronizeBanquetWithArea(banquetSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		public void ResetAttendance(string banquetSoid)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.ResetAttendance(banquetSoid);
		}

		public CommonLayer.Data.Model.Banquets.BanquetAttendance GetParticipant(string banquetSoid, string attendanceSoid)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgrBanquetProcesses.GetParticipant(banquetSoid, attendanceSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Banquets.Banquet AddMemberToBanquet(string banquetSoid, string memberSoid)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgrBanquetProcesses.AddMemberToBanquet(banquetSoid, memberSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Banquets.Banquet AddGuest(string banquetSoid, string attendanceSoid)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgrBanquetProcesses.AddGuest(banquetSoid, attendanceSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <param name="guestSoid"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Banquets.Banquet RemoveGuest(string banquetSoid, string attendanceSoid, string guestSoid)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgrBanquetProcesses.RemoveGuest(banquetSoid, attendanceSoid, guestSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="memberSoid"></param>
		public void RemoveMemberFromBanquet(string banquetSoid, string memberSoid)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.RemoveMemberFromBanquet(banquetSoid, memberSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		public void AddTable(string banquetSoid)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.AddTable(banquetSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		public void RemoveTable(string banquetSoid)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.RemoveTable(banquetSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoids"></param>
		/// <param name="tableIndex"></param>
		public void AssignTable(string banquetSoid, string attendanceSoids, int tableIndex)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.AssignTable(banquetSoid, attendanceSoids, tableIndex);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoids"></param>
		/// <param name="tableIndex"></param>
		public void UnassignTable(string banquetSoid, string attendanceSoids)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.UnassignTable(banquetSoid, attendanceSoids);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <param name="present"></param>
		public void SetAttendanceStatus(string banquetSoid, string attendanceSoid, bool present)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.SetAttendanceStatus(banquetSoid, attendanceSoid, present);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <param name="guestSoid"></param>
		/// <param name="present"></param>
		public void SetAttendanceGuestStatus(string banquetSoid, string attendanceSoid, string guestSoid, bool present)
		{
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesses.SetAttendanceGuestStatus(banquetSoid, attendanceSoid, guestSoid, present);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateBanquet(ChangeRequest changeRequest)
		{
			var mgrBanquetProcess = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgrBanquetProcess.UpdateBanquet(changeRequest);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="change"></param>
		/// <returns></returns>
		public UpdateResult UpdateBanquetAttendance(string banquetSoid, ChangeRequest change)
		{
			var mgrBanquetAttendance = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgrBanquetAttendance.UpdateBanquetAttendance(banquetSoid, change);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <param name="change"></param>
		/// <returns></returns>
		public UpdateResult UpdateBanquetGuest(string banquetSoid, string attendanceSoid, ChangeRequest change)
		{
			var mgrBanquetAttendance = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgrBanquetAttendance.UpdateBanquetGuest(banquetSoid, attendanceSoid, change);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Banquets.Banquet GetBanquet(string id)
		{
			var mgrBanquetProcesses = new BanquetProcessManager();
			foreach (var process in mgrBanquetProcesses.GetBanquetProcessList())
			{
				foreach (var banquet in process.Banquets)
				{
					if (banquet.Soid == id)
						return banquet;
				}
			}
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		public string ExportBanquetMeals(string banquetSoid)
		{
			var exporter = new ServiceLayer.Exporters.ExcelBanquetMeals(banquetSoid);
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		public int SendEmailBanquetInvitation(string banquetSoid)
		{
			bool isProduction = bool.Parse(Config.Instance.GetAppSetting("IsProduction"));
			Log.Access.Record("RUN", "SendEmailBanquetInvitation", banquetSoid, isProduction ? "Production" : "Test");
			var banquetProcess = GetCurrentBanquetProcess();
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			Log.Access.Record("RUN", "SendEmailBanquetInvitation", banquet.BanquetAreaName);
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			int count = 0;
			foreach (var attendee in banquet.RollCall)
			{
				if (attendee.EmailSoid != null)
					continue;
				var member = mgrMembers.GetMember(attendee.MemberSoid);
				Log.Access.Record("RUN", "SendEmailBanquetInvitation", member.NameFull, member.IsTrustee ? "Trustee" : "", member.IsAdvisor ? "Advisor" : "", member.IsStudent ? "Student" : "");
				if (member.Soid == null)
					continue;
				//var emailCredentials = new ServiceLayer.MailService.Mandrill.NewSiteCredentials(member.Soid);
				//emailCredentials.Send();
				string emailSoid = null;
				ServiceLayer.MailService.Mandrill.EmailTemplate email = null;
				try
				{
					if (member.IsTrustee)
						email = new ServiceLayer.MailService.Mandrill.BanquetInvitationForTrustee(member.Soid, banquet.Soid);
					else if (member.IsAdvisor)
						email = new ServiceLayer.MailService.Mandrill.BanquetInvitationForAdvisor(member.Soid, banquet.Soid);
					else if (member.IsStudent)
						email = new ServiceLayer.MailService.Mandrill.BanquetInvitationForStudent(member.Soid, banquet.Soid);
				}
				catch (Exception ex)
				{
					Log.Access.Record("ERROR", "SendEmailBanquetInvitation", ex.UnpackToString());
				}
				if (!isProduction && !member.IsStaff)
					continue;
				if (email == null)
					continue;
				emailSoid = email.Send();
				// Record email
				var mgrEmailsSent = new ServiceLayer.Communication.EmailSentManager();
				var emailSent = mgrEmailsSent.GetEmailSent(emailSoid);
				if (emailSent.Sent)
				{
					attendee.EmailSoid = emailSent.Soid;
					count++;
				}
			}
			SaveBanquetProcess(banquetProcess);
			return count;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public int SendEmailBanquetInvitation(string memberSoid, string banquetSoid)
		{
			bool isProduction = bool.Parse(Config.Instance.GetAppSetting("IsProduction"));
			//Log.Access.Record("RUN", "SendEmailBanquetInvitation", memberSoid, banquetSoid, isProduction ? "Production" : "Test");
			var banquetProcess = GetCurrentBanquetProcess();
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			//Log.Access.Record("RUN", "SendEmailBanquetInvitation", banquet.BanquetAreaName);
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			if (member.Soid == null)
				throw new Exception("Member not found");
			var attendee = banquet.RollCall.FirstOrDefault(a => a.MemberSoid == memberSoid);
			int count = 0;
			//Log.Access.Record("RUN", "SendEmailBanquetInvitation", member.NameFull, member.IsTrustee ? "Trustee" : "", member.IsAdvisor ? "Advisor" : "", member.IsStudent ? "Student" : "");
			string emailSoid = null;
			ServiceLayer.MailService.Mandrill.EmailTemplate email = null;
			try
			{
				if (member.IsTrustee)
					email = new ServiceLayer.MailService.Mandrill.BanquetInvitationForTrustee(member.Soid, banquet.Soid);
				else if (member.IsAdvisor)
					email = new ServiceLayer.MailService.Mandrill.BanquetInvitationForAdvisor(member.Soid, banquet.Soid);
				else if (member.IsStudent)
					email = new ServiceLayer.MailService.Mandrill.BanquetInvitationForStudent(member.Soid, banquet.Soid);
			}
			catch (Exception ex)
			{
				Log.Access.Record("ERROR", "SendEmailBanquetInvitation", ex.UnpackToString());
			}
			if (!isProduction && !member.IsStaff)
				return 0;
			if (email == null)
				return 0;
			emailSoid = email.Send();
			// Record email
			var mgrEmailsSent = new ServiceLayer.Communication.EmailSentManager();
			var emailSent = mgrEmailsSent.GetEmailSent(emailSoid);
			if (emailSent.Sent)
			{
				attendee.EmailSoid = emailSent.Soid;
				count++;
			}
			SaveBanquetProcess(banquetProcess);
			return count;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		public string TestBanquetEmails(string banquetSoid)
		{
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			var userList = new List<CommonLayer.Data.Model.Admin.User>();
			userList.Add(mgrUsers.GetUserList().FirstOrDefault(u => u.UserName == "SERGE"));
			userList.Add(mgrUsers.GetUserList().FirstOrDefault(u => u.UserName == "CAL"));
			userList.Add(mgrUsers.GetUserList().FirstOrDefault(u => u.UserName == "CERA"));
			var process = GetBanquetProcessList().FirstOrDefault(p => p.Year == DateTime.Today.Year);
			if (process == null)
				return "No process selected";
			var banquet = process.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				return "No banquet found";
			if (banquet.ValidationIssues.IsNullOrEmpty())
			{
				var recipients = new List<string>();
				foreach (var user in userList)
				{
					recipients.Add($"{user.Soid}|{user.ScreenName}|{user.EmailAddress}");
					var emailT = new ServiceLayer.MailService.Mandrill.BanquetInvitationForTrustee(user.Soid, banquet.Soid);
					emailT.Send();
					var emailA = new ServiceLayer.MailService.Mandrill.BanquetInvitationForAdvisor(user.Soid, banquet.Soid);
					emailA.Send();
					var emailS = new ServiceLayer.MailService.Mandrill.BanquetInvitationForStudent(user.Soid, banquet.Soid);
					emailS.Send();
				}
				return $"Test email sent to {string.Join("#", recipients)}";
			}
			else
				return banquet.ValidationIssues;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string RelinkMembersToBanquets()
		{
			var mgrProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgrProcesses.RelinkMembersToBanquets();
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlBanquetProcess();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlBanquetProcess();
			serializer.DeserializeCollection(clearExisting);
		}

		public void RetroVersionBanquets()
		{
			DateTime beginingOfTime = new DateTime(2000, 1, 1);
			var mgrDocuments = new ServiceLayer.Communication.DocumentTypeManager();
			var documentList = mgrDocuments.GetDocumentTypeList();
			foreach (var banquetProcess in GetBanquetProcessList())
			{
				foreach (var banquet in banquetProcess.Banquets)
				{
					if (banquet.BanquetDate >= beginingOfTime)
						banquet.BanquetDateTime = banquet.BanquetDate.ToString("yyyy-MM-ddT18:00");
					if (banquet.ReservationOn.HasValue && banquet.ReservationOn.Value > beginingOfTime)
						banquet.ReservationDate = banquet.ReservationOn.Value.ToString("yyyy-MM-dd");
					if (banquet.ReservedOn.HasValue && banquet.ReservedOn.Value > beginingOfTime)
						banquet.ReservedDate = banquet.ReservedOn.Value.ToString("yyyy-MM-dd");
					if (banquet.RSVPBy.HasValue && banquet.RSVPBy.Value > beginingOfTime)
						banquet.RSVPDate = banquet.RSVPBy.Value.ToString("yyyy-MM-dd");
				}

				SaveBanquetProcess(banquetProcess);
			}
		}

		public void FixBanquetDataOnDocuments()
		{
			var mgrDocuments = new ServiceLayer.Communication.DocumentTypeManager();
			var documentList = mgrDocuments.GetDocumentTypeList();
			foreach (var banquetProcess in GetBanquetProcessList())
			{
				foreach (var banquet in banquetProcess.Banquets)
				{
					if (banquet.DocumentTypeSoid.IsNullOrEmpty())
					{
						var document = documentList.FirstOrDefault(d => d.DocumentName == $"Banquet Invitation - {banquetProcess.Year}");
						if (document == null)
							Console.WriteLine($"Document not found for banquet {banquet.BanquetAreaName} {banquetProcess.Year}");
						else
						{
							banquet.DocumentTypeSoid = document.Soid;
							SaveBanquetProcess(banquetProcess);
						}
					}
				}
			}
		}

		public void FixBanquetDataOnMembers()
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.ClearAllBanquets();
			int year = DateTime.Today.Year;
			foreach (var banquetProcess in GetBanquetProcessList())
			{
				foreach (var banquet in banquetProcess.Banquets)
				{
					foreach (var participant in banquet.RollCall)
					{
						try
						{
							if (banquetProcess.Year < year)
								participant.RSVPTimestamp = banquet.RSVPDate;
							if (participant.Preference != null && participant.Preference.Contains("select"))
								participant.Preference = null;
							mgrMembers.FixBanquet(participant.MemberSoid, banquetProcess.Year, banquet);
						}
						catch (Exception ex)
						{
							Console.WriteLine(ex.Message);
							participant.Comment += ex.Message;
						}
					}
				}
				SaveBanquetProcess(banquetProcess);
			}
		}

		public CommonLayer.Data.API.Membership.BanquetMember GetBanquetMember(string banquetSoid, string memberSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			var banquetMember = new CommonLayer.Data.API.Membership.BanquetMember();
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			var banquetProcess = mgrBanquetProcesses.FindBanquetProcess(banquetSoid);
			if (banquetProcess == null)
				return null;
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			banquetMember.BanquetYear = banquetProcess.Year.ToString();
			banquetMember.BanquetAreaName = banquet.BanquetAreaName;
			banquetMember.BanquetDate = banquet.BanquetDateTime;
			banquetMember.BanquetVenue = banquet.Venue;
			banquetMember.BanquetAddress = banquet.Address;
			banquetMember.BanquetMap = banquet.Map;
			banquetMember.BanquetRSVPDate = banquet.RSVPDate;
			var participant = banquet.RollCall.FirstOrDefault(m => m.MemberSoid == memberSoid);
			banquetMember.ParticipantRSVPDate = participant.RSVPTimestamp;
			banquetMember.WillAttend = participant.Attending;
			banquetMember.MealChoice = participant.Preference;
			banquetMember.IsDriver = participant.Driver;
			var guest = participant.Guests.FirstOrDefault();
			if (guest != null)
				banquetMember.Guest = $"{guest.Name} - Meal preferrance: {guest.MealChoice ?? "not provided"}";
			return banquetMember;
		}

		public IEnumerable<CommonLayer.Data.API.Membership.StudentBanquetDriver> GetBanquetDrivers(string banquetSoid, string studentSoid)
		{
			var banquet = GetCurrentBanquetProcess().Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			var driverSoidList = banquet.RollCall.Where(p => p.Driver).Select(m => m.MemberSoid).ToList();
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var student = mgrMembers.GetMember(studentSoid);
			if (!driverSoidList.Contains(student.Soid))
			{
				foreach (var memberSoid in driverSoidList)
				{
					var member = mgrMembers.GetMember(memberSoid);
					yield return new CommonLayer.Data.API.Membership.StudentBanquetDriver(member);
				}
			}
		}

		public bool HasBanquetRSVP(string userSoid)
		{
			var banquetProcess = GetCurrentBanquetProcess();
			if (banquetProcess == null)
				return false;
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(userSoid);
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

		public Dictionary<string, string> GetBanquetInfo(string userSoid)
		{
			var data = new Dictionary<string, string>();
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(userSoid);
			data.Add("MemberName", member.NameFull);
			data.Add("Driver", member.IsStudent.ToString());
			data.Add("Guests", member.IsTrustee.ToString());
			var mgrBanquets = new BusinessLayer.Banquets.BanquetProcessManager();
			var banquetProcess = mgrBanquets.GetCurrentBanquetProcess();
			if (banquetProcess != null)
			{
				var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.BanquetAreaName == "San Luis Obispo");
				DateTime banquetDate = Convert.ToDateTime(banquet.BanquetDateTime);
				data.Add("BanquetYear", banquetDate.Year.ToString());
				data.Add("BanquetAreaName", banquet.BanquetAreaName);
				data.Add("BanquetDate", banquetDate.ToString("dddd, MMMM d, yyyy"));
				data.Add("BanquetVenue", banquet.Venue);
				data.Add("BanquetAddress", $"{banquet.AddrStreet} - {banquet.AddrCity}, {banquet.AddrState} {banquet.AddrZipCode}");
				DateTime rsvp = DateTime.Now;
				if (DateTime.TryParse(banquet.RSVPDate, out rsvp))
					data.Add("RSVPDate", rsvp.ToString("M/d/yyyy"));
				else
					data.Add("RSVPDate", "not set");
			}
			return data;
		}

		public void RefreshMemberBanquet(string memberSoid, string banquetSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			var memberBanquet = member.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			var mgrBanquetProcesses = new ServiceLayer.Banquets.BanquetProcessManager();
			var banquetProcess = mgrBanquetProcesses.FindBanquetProcess(memberBanquet.BanquetSoid);
			if (banquetProcess == null)
				return;
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == memberBanquet.BanquetSoid);
			var banquetMember = banquet.RollCall.FirstOrDefault(m => m.MemberSoid == memberSoid);
			if (banquetMember == null)
				return;
			if (memberBanquet == null)
			{
				memberBanquet = new CommonLayer.Data.Model.Membership.MemberBanquetAttendance();
				member.Banquets.Add(memberBanquet);
			}
			memberBanquet.AdjustData(banquet, banquetMember);
			mgrMembers.SaveMember(member);
		}
	}
}
