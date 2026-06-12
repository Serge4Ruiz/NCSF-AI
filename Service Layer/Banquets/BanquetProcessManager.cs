using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.ServiceLayer.Banquets
{
	public partial class BanquetProcessManager
	{
		/// <summary>
		/// 
		/// </summary>
		public void CreateBanquets()
		{
			var banquetProcess = GetBanquetProcess();
			var mgrBanquetAreas = new BanquetAreaManager();
			var banquetAreas = mgrBanquetAreas.GetBanquetAreaList().Where(b => b.Active).ToList();
			foreach (var area in banquetAreas)
			{
				var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.BanquetAreaSoid == area.Soid);
				if (banquet == null)
				{
					banquet = CreateBanquet(area);
					banquet.BanquetProcessSoid = banquetProcess.Soid;
					banquetProcess.Banquets.Add(banquet);
					SaveBanquetProcess(banquetProcess);
					banquetProcess = GetBanquetProcess(banquetProcess.Soid);
					banquet = banquetProcess.Banquets.FirstOrDefault(b => b.BanquetAreaSoid == area.Soid);
					ResetAttendance(banquet);
				}
			}
			SaveBanquetProcess(banquetProcess);
		}

		public CommonLayer.Data.Model.Banquets.BanquetProcess FindBanquetProcess(string banquetSoid)
		{
			foreach (var banquetProcess in GetBanquetProcessList())
			{
				if (banquetProcess.Banquets.Any(b => b.Soid == banquetSoid))
					return banquetProcess;
			}
			return null;
		}

		public CommonLayer.Data.Model.Banquets.BanquetProcess GetBanquetProcess(int year)
		{
			var process = GetBanquetProcessList().FirstOrDefault(bp => bp.Year == year);
			if (process == null)
				throw new Exception("Banquet process not yet available for this year.");
			return process;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <exception cref="Exception"></exception>
		public void SynchronizeBanquetWithArea(string banquetSoid)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			var mgrBanquetAreas = new BanquetAreaManager();
			var area = mgrBanquetAreas.GetBanquetArea(banquet.BanquetAreaSoid);
			SynchronizeBanquetWithArea(banquet, area);
			SaveBanquetProcess(banquetProcess);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <exception cref="Exception"></exception>
		public void ResetAttendance(string banquetSoid)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			var mgrBanquetAreas = new BanquetAreaManager();
			var area = mgrBanquetAreas.GetBanquetArea(banquet.BanquetAreaSoid);
			ResetAttendance(banquet);
			SaveBanquetProcess(banquetProcess);
		}

		public CommonLayer.Data.Model.Banquets.BanquetAttendance GetParticipant(string banquetSoid, string attendanceSoid)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			var participant = banquet.RollCall.FirstOrDefault(a => a.Soid == attendanceSoid);
			if (participant == null)
				throw new Exception("Member Attendance not found");
			return participant;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public CommonLayer.Data.Model.Banquets.Banquet AddMemberToBanquet(string banquetSoid, string memberSoid)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			AddMemberToBanquet(banquet, memberSoid);
			SaveBanquetProcess(banquetProcess);
			return GetBanquetProcessForBanquet(banquetSoid).Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Banquets.Banquet AddGuest(string banquetSoid, string attendanceSoid)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			var attendance = banquet.RollCall.FirstOrDefault(a => a.Soid == attendanceSoid);
			attendance.Guests.Add(new CommonLayer.Data.Model.Banquets.BanquetGuest() { BanquetSoid = banquetSoid, BanquetAttendanceSoid = attendanceSoid });
			SaveBanquetProcess(banquetProcess);
			return GetBanquetProcessForBanquet(banquetSoid).Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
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
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			var attendance = banquet.RollCall.FirstOrDefault(a => a.Soid == attendanceSoid);
			var guest = attendance.Guests.FirstOrDefault(g => g.Soid == guestSoid);
			attendance.Guests.Remove(guest);
			SaveBanquetProcess(banquetProcess);
			return banquet;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="memberSoid"></param>
		/// <exception cref="Exception"></exception>
		public void RemoveMemberFromBanquet(string banquetSoid, string memberSoid)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			var attendance = banquet.RollCall.FirstOrDefault(g => g.MemberSoid == memberSoid);
			if (attendance == null)
				return;
			banquet.RollCall.Remove(attendance);
			SaveBanquetProcess(banquetProcess);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="userSoid"></param>
		/// <param name="userName"></param>
		/// <exception cref="Exception"></exception>
		public void CreateDocument(string banquetSoid, string userSoid, string userName)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			if (banquetProcess == null)
				throw new Exception("Banquet Process not found");
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			var mgrDocumentTypes = new DataAccessLayer.Communication.DocumentTypeManager();
			var documentType = mgrDocumentTypes.GetDocumentTypeList().FirstOrDefault(d => d.DocumentName == "Banquet Invitation");
			if (documentType == null)
				documentType = mgrDocumentTypes.CreateBanquetInvitation(userSoid, userName);
			//var documentBatch = documentType.GetBanquetInvitationBatch(documentType.Soid, banquetSoid);
			foreach (var attendee in banquet.RollCall)
			{
				if (attendee.DocumentSoid != null)
					continue;
				//attendee.DocumentSoid = documentBatch.CreateDocument(attendee.MemberSoid);
			}
			SaveBanquetProcess(banquetProcess);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <exception cref="Exception"></exception>
		public void AddTable(string banquetSoid)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			if (banquetProcess == null)
				throw new Exception("Banquet Process not found");
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			banquet.TableCount++;
			SaveBanquetProcess(banquetProcess);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <exception cref="Exception"></exception>
		public void RemoveTable(string banquetSoid)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			if (banquetProcess == null)
				throw new Exception("Banquet Process not found");
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			int lastIndex = banquet.TableCount;
			if (banquet.RollCall.Any(g => g.TableNumber == lastIndex))
				throw new Exception("You cannot remove the last table when people are assigned to it");
			banquet.TableCount--;
			SaveBanquetProcess(banquetProcess);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoids"></param>
		/// <param name="tableIndex"></param>
		/// <exception cref="Exception"></exception>
		public void AssignTable(string banquetSoid, string attendanceSoids, int tableIndex)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			if (banquetProcess == null)
				throw new Exception("Banquet Process not found");
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			foreach (var attendance in banquet.RollCall.Where(a => a.TableNumber == tableIndex + 1))
			{
				attendance.TableNumber = 0;
				attendance.Order = 0;
				foreach (var guest in attendance.Guests)
				{
					guest.TableNumber = 0;
					guest.Order = 0;
				}
			}
			if (!attendanceSoids.IsNullOrEmpty())
			{
				int order = 0;
				foreach (var attendanceSoid in attendanceSoids.Split(','))
				{
					var attendance = banquet.RollCall.FirstOrDefault(a => a.Soid == attendanceSoid);
					if (attendance == null)
						continue;
					attendance.TableNumber = tableIndex + 1;
					attendance.Order = order++;
					foreach (var guest in attendance.Guests)
					{
						guest.TableNumber = tableIndex + 1;
						guest.Order = order++;
					}
				}
			}
			SaveBanquetProcess(banquetProcess);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoids"></param>
		/// <param name="tableIndex"></param>
		/// <exception cref="Exception"></exception>
		public void UnassignTable(string banquetSoid, string attendanceSoid)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			if (banquetProcess == null)
				throw new Exception("Banquet Process not found");
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			var attendent = banquet.RollCall.FirstOrDefault(a => a.Soid == attendanceSoid);
			if (attendent == null)
				return;
			attendent.TableNumber = 0;
			attendent.Order = 0;
			if (attendent.Guests.Any())
			{
				foreach (var guest in attendent.Guests)
				{
					guest.TableNumber = 0;
					guest.Order = 0;
				}
			}
			SaveBanquetProcess(banquetProcess);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <param name="present"></param>
		/// <exception cref="Exception"></exception>
		public void SetAttendanceStatus(string banquetSoid, string attendanceSoid, bool present)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			if (banquetProcess == null)
				throw new Exception("Banquet Process not found");
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			var attendance = banquet.RollCall.FirstOrDefault(a => a.Soid == attendanceSoid);
			if (attendance == null)
				throw new Exception("Attendance not found");
			attendance.Present = present;
			SaveBanquetProcess(banquetProcess);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <param name="guestSoid"></param>
		/// <param name="present"></param>
		/// <exception cref="Exception"></exception>
		public void SetAttendanceGuestStatus(string banquetSoid, string attendanceSoid, string guestSoid, bool present)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			if (banquetProcess == null)
				throw new Exception("Banquet Process not found");
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			var attendance = banquet.RollCall.FirstOrDefault(a => a.Soid == attendanceSoid);
			if (attendance == null)
				throw new Exception("Attendance not found");
			var guest = attendance.Guests.FirstOrDefault(g => g.Soid == guestSoid);
			guest.Present = present;
			SaveBanquetProcess(banquetProcess);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public UpdateResult UpdateBanquet(ChangeRequest changeRequest)
		{
			var fieldName = changeRequest.FieldName;
			var banquetSoid = changeRequest.ObjectSoid;
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			UpdateResult updateResult = new UpdateResult();
			updateResult.FieldName = fieldName;
			updateResult.Soid = banquet.Soid;
			switch (fieldName)
			{
				case CommonLayer.Data.Model.Banquets.Banquet.FIELD_EMAILADDRESS: changeRequest.Data = changeRequest.Data.ToEmailAddress(); break;
				case CommonLayer.Data.Model.Banquets.Banquet.FIELD_MEALCHOICES:
					if (changeRequest.Data.IsNullOrEmpty())
						break;
					string[] meals = changeRequest.Data.Split(',');
					List<string> fixedMeals = new List<string>();
					foreach (string meal in meals)
					{
						string fixedMeal = meal.Trim().ToCamelCasing();
						if (fixedMeal.IsNullOrEmpty())
							continue;
						if (fixedMeals.Contains(fixedMeal))
							continue;
						fixedMeals.Add(fixedMeal);
					}
					changeRequest.Data = string.Join(",", fixedMeals);
					break;
				case CommonLayer.Data.Model.Banquets.Banquet.FIELD_PHONENUMBER: changeRequest.Data = changeRequest.Data.ToPhoneNumber(); break;
			}
			updateResult.SetValue(fieldName, changeRequest.Data, banquet);
			switch (fieldName)
			{
				case CommonLayer.Data.Model.Banquets.Banquet.FIELD_BANQUETDATE: updateResult.Display = banquet.BanquetDate > DateTime.MinValue ? banquet.BanquetDate.ToString("MM/dd/yyyy") : ""; break;
				case CommonLayer.Data.Model.Banquets.Banquet.FIELD_MEALINFOSENTON: updateResult.Display = banquet.MealInfoSentOn.HasValue ? banquet.MealInfoSentOn.Value.ToString("MM/dd/yyyy") : ""; break;
				case CommonLayer.Data.Model.Banquets.Banquet.FIELD_RESERVATIONON: updateResult.Display = banquet.ReservationOn.HasValue ? banquet.ReservationOn.Value.ToString("MM/dd/yyyy") : ""; break;
				case CommonLayer.Data.Model.Banquets.Banquet.FIELD_RESERVEDON: updateResult.Display = banquet.ReservedOn.HasValue ? banquet.ReservedOn.Value.ToString("MM/dd/yyyy") : ""; break;
				case CommonLayer.Data.Model.Banquets.Banquet.FIELD_RSVPBY: updateResult.Display = banquet.RSVPBy.HasValue ? banquet.RSVPBy.Value.ToString("MM/dd/yyyy") : ""; break;
			}
			SaveBanquetProcess(banquetProcess);
			return updateResult;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="change"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public UpdateResult UpdateBanquetAttendance(string banquetSoid, ChangeRequest change)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			var attendance = banquet.RollCall.FirstOrDefault(a => a.Soid == change.ObjectSoid);
			UpdateResult updateResult = new UpdateResult();
			updateResult.FieldName = change.FieldName;
			updateResult.Soid = banquet.Soid + "-" + attendance.Soid;
			updateResult.SetValue(change.FieldName, change.Data, (IModel)attendance);
			SaveBanquetProcess(banquetProcess);
			return updateResult;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <param name="change"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public UpdateResult UpdateBanquetGuest(string banquetSoid, string attendanceSoid, ChangeRequest change)
		{
			var banquetProcess = GetBanquetProcessForBanquet(banquetSoid);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			var attendance = banquet.RollCall.FirstOrDefault(a => a.Soid == attendanceSoid);
			if (attendance == null)
				throw new Exception("Attendance not found");
			var guest = attendance.Guests.FirstOrDefault(g => g.Soid == change.ObjectSoid);
			UpdateResult updateResult = new UpdateResult();
			updateResult.FieldName = change.Data;
			updateResult.Soid = banquet.Soid + "-" + attendance.Soid;
			updateResult.SetValue(change.FieldName, change.Data, (IModel)guest);
			SaveBanquetProcess(banquetProcess);
			return updateResult;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string RelinkMembersToBanquets()
		{
			StringBuilder sb = new StringBuilder();
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			foreach (var process in GetBanquetProcessList())
			{
				sb.AppendLine("Process for year: " + process.Year);
				foreach (var banquet in process.Banquets)
				{
					sb.AppendLine("Banquet for Area: " + banquet.BanquetAreaName);
					foreach (var attendee in banquet.RollCall)
					{
						var members = mgrMembers.GetMemberList().Where(m => m.NameFull == attendee.MemberName).ToList();
						if (members.Count == 1)
						{
							var member = members.First();
							sb.AppendFormat("{0}\t{1}\t{2}", attendee.MemberName, attendee.MemberSoid, member.Soid).AppendLine();
							attendee.MemberSoid = member.Soid;
							attendee.DocumentSoid = null;
						}
						else
							sb.AppendFormat("{0}\t{1}", attendee.MemberName, members.Count);
					}
				}
				SaveBanquetProcess(process);
			}
			return sb.ToString();
		}

		#region Helper Methods
		/// <summary>
		/// 
		/// </summary>
		/// <param name="area"></param>
		/// <returns></returns>
		private CommonLayer.Data.Model.Banquets.Banquet CreateBanquet(CommonLayer.Data.Model.Banquets.BanquetArea area)
		{
			var banquet = new CommonLayer.Data.Model.Banquets.Banquet();
			SynchronizeBanquetWithArea(banquet, area);
			if (banquet.Soid != null)
				ResetAttendance(banquet);
			return banquet;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquet"></param>
		/// <param name="area"></param>
		private void SynchronizeBanquetWithArea(CommonLayer.Data.Model.Banquets.Banquet banquet, CommonLayer.Data.Model.Banquets.BanquetArea area)
		{
			banquet.BanquetAreaSoid = area.Soid;
			banquet.BanquetAreaName = area.Area;
			banquet.AddrCity = area.AddrCity;
			banquet.AddrState = area.AddrState;
			banquet.AddrStreet = area.AddrStreet;
			banquet.AddrZipCode = area.AddrZipCode;
			banquet.Contact = area.Contact;
			banquet.EmailAddress = area.EmailAddress;
			banquet.Map = area.Map;
			banquet.PhoneNumber = area.PhoneNumber;
			banquet.Url = area.Url;
			banquet.Venue = area.Venue;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquet"></param>
		private void ResetAttendance(CommonLayer.Data.Model.Banquets.Banquet banquet)
		{
			banquet.RollCall.Clear();
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var memberSoidList = new List<string>();
			var studentList = mgrMembers.GetMemberList().Where(m => m.IsStudent && m.BanquetAreaName == banquet.BanquetAreaName).ToList();
			foreach (var member in studentList)
				memberSoidList.Add(member.Soid);
			var trusteeList = mgrMembers.GetMemberList().Where(m => m.IsTrustee).ToList();
			foreach (var member in trusteeList)
				memberSoidList.Add(member.Soid);
			var allList = mgrMembers.GetMemberList().Where(m => m.BanquetAreaName == "All");
			foreach (var member in allList)
				memberSoidList.Add(member.Soid);
			foreach (string soid in memberSoidList)
				AddMemberToBanquet(banquet, soid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquet"></param>
		/// <param name="memberSoid"></param>
		private void AddMemberToBanquet(CommonLayer.Data.Model.Banquets.Banquet banquet, string memberSoid)
		{
			if (memberSoid == null)
				return;
			if (banquet.RollCall.Any(g => g.MemberSoid == memberSoid))
				return;
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			var attendance = new CommonLayer.Data.Model.Banquets.BanquetAttendance();
			attendance.BanquetSoid = banquet.Soid;
			attendance.IsStudent = member.IsStudent;
			attendance.IsAdvisor = member.IsAdvisor;
			attendance.IsTrustee = member.IsTrustee;
			attendance.MemberName = member.NameFull;
			attendance.MemberSoid = member.Soid;
			if (member.IsStudent)
			{
				attendance.AdvisorName = member.AdvisorName;
				attendance.AdvisorSoid = member.AdvisorSoid;
				attendance.YearInCollege = member.YearInCollege;
				AddMemberToBanquet(banquet, member.AdvisorSoid);
			}
			banquet.RollCall.Add(attendance);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		private CommonLayer.Data.Model.Banquets.BanquetProcess GetBanquetProcess()
		{
			var banquetProcess = GetBanquetProcessList().FirstOrDefault(b => b.Year == DateTime.Today.Year);
			if (banquetProcess == null)
			{
				banquetProcess = new CommonLayer.Data.Model.Banquets.BanquetProcess();
				banquetProcess.Year = DateTime.Today.Year;
				banquetProcess.Soid = SaveBanquetProcess(banquetProcess);
			}
			banquetProcess.Soid = SaveBanquetProcess(banquetProcess);
			return banquetProcess;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		private CommonLayer.Data.Model.Banquets.BanquetProcess GetBanquetProcessForBanquet(string banquetSoid)
		{
			foreach (var process in GetBanquetProcessList())
			{
				if (process.Banquets.Any(b => b.Soid == banquetSoid))
					return process;
			}
			return GetBanquetProcess();
		}
		#endregion
	}
}
