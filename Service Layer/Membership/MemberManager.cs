using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.ServiceLayer.Membership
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
			var mgr = new DataAccessLayer.Membership.MemberManager();
			return mgr.GetMemberShortList();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="filter"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberSummary> SearchSummary(CommonLayer.Data.Filter.Membership.Member filter)
		{
			var mgr = new DataAccessLayer.Membership.MemberManager();
			return mgr.SearchSummary(filter);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberYearChange> GetYearChangeMembers()
		{
			var mgr = new DataAccessLayer.Membership.MemberManager();
			return mgr.GetYearChangeMembers();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberShort> GetExpertise()
		{
			var mgr = new DataAccessLayer.Membership.MemberManager();
			return mgr.GetExpertise();
		}
		#endregion
		public IEnumerable<CommonLayer.Data.API.Membership.MemberReportItem> Filter(Dictionary<string, string> criteria)
		{
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			return mgrMembers.Filter(criteria);
		}

		#region Member
		public void CacheStudentOnAdvisor(string studentSoid)
		{
			var student = GetMember(studentSoid);
			if (student.AdvisorSoid.IsNullOrEmpty())
				return;
			var advisor = GetMember(student.AdvisorSoid);
			var advisorStudent = advisor.Students.FirstOrDefault(s => s.MemberSoid == studentSoid);
			advisorStudent.MemberName = student.NameFull;
			advisorStudent.EmailAddress = student.PrimaryEmailAddress;
			advisorStudent.PhoneNumber = student.PrimaryPhoneNumber;
			advisorStudent.YearInCollege = student.YearInCollege;
			SaveMember(advisor);
		}

		public void CacheAdvisorOnStudents(string advisorSoid)
		{
			var advisor = GetMember(advisorSoid);
			foreach (var advisorStudent in advisor.Students)
			{
				try
				{
					var student = GetMember(advisorStudent.MemberSoid);
					student.AdvisorSoid = advisorSoid;
					student.AdvisorName = advisor.NameFull;
					student.AdvisorEmailAddress = advisor.PrimaryEmailAddress;
					student.AdvisorPhoneNumber = advisor.PrimaryPhoneNumber;
					SaveMember(student);
				}
				catch
				{
					Console.WriteLine($"Student {advisorStudent.MemberName} [{advisorStudent.MemberSoid}] is not found");
				}
			}
		}
		#endregion

		#region Sub Objects
		#region Address
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		public string AddAddress(string memberSoid)
		{
			var member = GetMember(memberSoid);
			var address = new CommonLayer.Data.Model.Membership.Address();
			member.Addresses.Add(address);
			SaveMember(member);
			return address.Soid;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateAddress(ChangeRequest changeRequest)
		{
			var memberSoid = changeRequest.ObjectSoid.Split("|").First();
			var addressSoid = changeRequest.ObjectSoid.Split("|").Last();
			var member = GetMember(memberSoid);
			var address = member.Addresses.FirstOrDefault(a => a.Soid == addressSoid);
			var update = address.Update(changeRequest.UserName, changeRequest.UserSoid, changeRequest.FieldName, changeRequest.Data);
			SaveMember(member);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateAddress(string memberSoid, string soid, string fieldName, string data)
		{
			var member = GetMember(memberSoid);
			var address = member.Addresses.FirstOrDefault(a => a.Soid == soid);
			var update = new UpdateResult();
			if (address == null)
				return update;
			update.Data = data;
			update.Display = data;
			try
			{
				switch (fieldName)
				{
					case CommonLayer.Data.Model.Membership.Address.FIELD_ACTIVE: update.SetBoolValue(data, fieldName, address); break;
					case CommonLayer.Data.Model.Membership.Address.FIELD_PRIMARY: update.SetBoolValue(data, fieldName, address); break;
					case CommonLayer.Data.Model.Membership.Address.FIELD_VERIFIED: update.SetBoolValue(data, fieldName, address); break;
					case CommonLayer.Data.Model.Membership.Address.FIELD_CITY: update.SetStringValue(data, fieldName, address); break;
					case CommonLayer.Data.Model.Membership.Address.FIELD_LINE2: update.SetStringValue(data, fieldName, address); break;
					case CommonLayer.Data.Model.Membership.Address.FIELD_STATE: update.SetStringValue(data, fieldName, address); break;
					case CommonLayer.Data.Model.Membership.Address.FIELD_STREET: update.SetStringValue(data, fieldName, address); break;
					case CommonLayer.Data.Model.Membership.Address.FIELD_TYPE: update.SetStringValue(data, fieldName, address); break;
					case CommonLayer.Data.Model.Membership.Address.FIELD_ZIPCODE: update.SetStringValue(data, fieldName, address); break;
					case CommonLayer.Data.Model.Membership.Address.FIELD_NOTES: update.SetStringValue(data, fieldName, address); break;
				}
			}
			catch
			{
				var obj = address.GetValue(fieldName);
				if (obj == null)
					update.Display = null;
				else
					update.Display = obj.ToString();
			}
			DateTime date = new DateTime();
			if (DateTime.TryParse(update.Display, out date))
				update.Display = date.ToString("MM/dd/yyyy");
			if (update.Changed)
				SaveMember(member);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <exception cref="Exception"></exception>
		public void SetPrimaryAddress(string memberSoid, string soid)
		{
			var member = GetMember(memberSoid);
			if (member == null)
				throw new Exception("Member not found");
			foreach (var address in member.Addresses)
				address.Primary = (address.Soid == soid);
			SaveMember(member);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="addressSoid"></param>
		public void DeleteAddress(string memberSoid, string addressSoid)
		{
			var member = GetMember(memberSoid);
			var address = member.Addresses.FirstOrDefault(a => a.Soid == addressSoid);
			if (address == null)
				return;
			member.Addresses.Remove(address);
			SaveMember(member);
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
			var member = GetMember(memberSoid);
			var phoneNumber = new CommonLayer.Data.Model.Membership.PhoneNumber();
			member.PhoneNumbers.Add(phoneNumber);
			SaveMember(member);
			return phoneNumber.Soid;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdatePhoneNumber(ChangeRequest changeRequest)
		{
			var memberSoid = changeRequest.ObjectSoid.Split("|").First();
			var phoneNumberSoid = changeRequest.ObjectSoid.Split("|").Last();
			var member = GetMember(memberSoid);
			var phoneNumber = member.PhoneNumbers.FirstOrDefault(a => a.Soid == phoneNumberSoid);
			var update = phoneNumber.Update(changeRequest.UserName, changeRequest.UserSoid, changeRequest.FieldName, changeRequest.Data);
			SaveMember(member);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <exception cref="Exception"></exception>
		public void SetPrimaryPhoneNumber(string memberSoid, string soid)
		{
			var member = GetMember(memberSoid);
			if (member == null)
				throw new Exception("Member not found");
			foreach (var phoneNumber in member.PhoneNumbers)
				phoneNumber.Primary = (phoneNumber.Soid == soid);
			SaveMember(member);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="phoneNumberSoid"></param>
		public void DeletePhoneNumber(string memberSoid, string phoneNumberSoid)
		{
			var member = GetMember(memberSoid);
			var phoneNumber = member.PhoneNumbers.FirstOrDefault(a => a.Soid == phoneNumberSoid);
			if (phoneNumber == null)
				return;
			member.PhoneNumbers.Remove(phoneNumber);
			SaveMember(member);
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
			var member = GetMember(memberSoid);
			var emailAddress = new CommonLayer.Data.Model.Membership.EmailAddress();
			member.EmailAddresses.Add(emailAddress);
			SaveMember(member);
			return emailAddress.Soid;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateEmailAddress(ChangeRequest changeRequest)
		{
			var memberSoid = changeRequest.ObjectSoid.Split("|").First();
			var emailAddressSoid = changeRequest.ObjectSoid.Split("|").Last();
			var member = GetMember(memberSoid);
			var emailAddress = member.EmailAddresses.FirstOrDefault(a => a.Soid == emailAddressSoid);
			var update = emailAddress.Update(changeRequest.UserName, changeRequest.UserSoid, changeRequest.FieldName, changeRequest.Data);
			SaveMember(member);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <exception cref="Exception"></exception>
		public void SetPrimaryEmailAddress(string memberSoid, string soid)
		{
			var member = GetMember(memberSoid);
			if (member == null)
				throw new Exception("Member not found");
			foreach (var emailAddress in member.EmailAddresses)
				emailAddress.Primary = (emailAddress.Soid == soid);
			SaveMember(member);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="emailAddressSoid"></param>
		public void DeleteEmailAddress(string memberSoid, string emailAddressSoid)
		{
			var member = GetMember(memberSoid);
			var emailAddress = member.EmailAddresses.FirstOrDefault(a => a.Soid == emailAddressSoid);
			if (emailAddress == null)
				return;
			member.EmailAddresses.Remove(emailAddress);
			SaveMember(member);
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
			var member = GetMember(memberSoid);
			var probation = new CommonLayer.Data.Model.Membership.Probation();
			probation.StartedOn = DateTime.Today;
			probation.StudentSoid = memberSoid;
			member.Probations.Add(probation);
			SaveMember(member);
			return probation.Soid;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateProbation(ChangeRequest changeRequest)
		{
			var memberSoid = changeRequest.ObjectSoid.Split("|").First();
			var CheckSoid = changeRequest.ObjectSoid.Split("|").Last();
			var member = GetMember(memberSoid);
			var probation = member.Probations.FirstOrDefault(a => a.Soid == CheckSoid);
			var update = probation.Update(changeRequest.UserName, changeRequest.UserSoid, changeRequest.FieldName, changeRequest.Data);
			SaveMember(member);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateProbation(string memberSoid, string soid, string fieldName, string data)
		{
			var member = GetMember(memberSoid);
			var probation = member.Probations.FirstOrDefault(x => x.Soid == soid);
			var update = new UpdateResult();
			if (probation == null)
				return update;
			update.Data = data;
			update.Display = data;
			try
			{
				switch (fieldName)
				{
					case CommonLayer.Data.Model.Membership.Leave.FIELD_COMMENTS: update.SetStringValue(data, fieldName, probation); break;
					case CommonLayer.Data.Model.Membership.Leave.FIELD_FINISHEDON: update.SetDateTimeNull(data, fieldName, probation); break;
					case CommonLayer.Data.Model.Membership.Leave.FIELD_REASON: update.SetStringValue(data, fieldName, probation); break;
					case CommonLayer.Data.Model.Membership.Leave.FIELD_STARTEDON: update.SetDateTime(data, fieldName, probation); break;
				}
			}
			catch
			{
				var obj = probation.GetValue(fieldName);
				if (obj == null)
					update.Display = null;
				else
					update.Display = obj.ToString();
			}
			DateTime date = new DateTime();
			if (DateTime.TryParse(update.Display, out date))
				update.Display = date.ToString("MM/dd/yyyy");
			if (update.Changed)
				SaveMember(member);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		public void DeleteProbation(string memberSoid, string soid)
		{
			var member = GetMember(memberSoid);
			var probation = member.Probations.FirstOrDefault(a => a.Soid == soid);
			if (probation == null)
				return;
			member.Probations.Remove(probation);
			SaveMember(member);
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
			var member = GetMember(memberSoid);
			var leave = new CommonLayer.Data.Model.Membership.Leave();
			leave.StartedOn = DateTime.Today;
			leave.StudentSoid = memberSoid;
			member.Leaves.Add(leave);
			SaveMember(member);
			return leave.Soid;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateLeave(ChangeRequest changeRequest)
		{
			var memberSoid = changeRequest.ObjectSoid.Split("|").First();
			var CheckSoid = changeRequest.ObjectSoid.Split("|").Last();
			var member = GetMember(memberSoid);
			var leaves = member.Leaves.FirstOrDefault(a => a.Soid == CheckSoid);
			var update = leaves.Update(changeRequest.UserName, changeRequest.UserSoid, changeRequest.FieldName, changeRequest.Data);
			SaveMember(member);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateLeave(string memberSoid, string soid, string fieldName, string data)
		{
			var member = GetMember(memberSoid);
			var leave = member.Leaves.FirstOrDefault(x => x.Soid == soid);
			var update = new UpdateResult();
			if (leave == null)
				return update;
			update.Data = data;
			update.Display = data;
			try
			{
				switch (fieldName)
				{
					case CommonLayer.Data.Model.Membership.Leave.FIELD_COMMENTS: update.SetStringValue(data, fieldName, leave); break;
					case CommonLayer.Data.Model.Membership.Leave.FIELD_FINISHEDON: update.SetDateTimeNull(data, fieldName, leave); break;
					case CommonLayer.Data.Model.Membership.Leave.FIELD_REASON: update.SetStringValue(data, fieldName, leave); break;
					case CommonLayer.Data.Model.Membership.Leave.FIELD_STARTEDON: update.SetDateTime(data, fieldName, leave); break;
				}
			}
			catch
			{
				var obj = leave.GetValue(fieldName);
				if (obj == null)
					update.Display = null;
				else
					update.Display = obj.ToString();
			}
			DateTime date = new DateTime();
			if (DateTime.TryParse(update.Display, out date))
				update.Display = date.ToString("MM/dd/yyyy");
			if (update.Changed)
				SaveMember(member);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		public void DeleteLeave(string memberSoid, string soid)
		{
			var member = GetMember(memberSoid);
			var leave = member.Leaves.FirstOrDefault(a => a.Soid == soid);
			if (leave == null)
				return;
			member.Leaves.Remove(leave);
			SaveMember(member);
		}
		#endregion

		#region Transcript
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		public string AddTranscript(string memberSoid)
		{
			var member = GetMember(memberSoid);
			var transcript = new CommonLayer.Data.Model.Membership.Transcript();
			member.Transcripts.Add(transcript);
			SaveMember(member);
			return transcript.Soid;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateTranscript(ChangeRequest changeRequest)
		{
			var memberSoid = changeRequest.ObjectSoid.Split("|").First();
			var transcriptSoid = changeRequest.ObjectSoid.Split("|").Last();
			var member = GetMember(memberSoid);
			var transcript = member.Transcripts.FirstOrDefault(a => a.Soid == transcriptSoid);
			var update = transcript.Update(changeRequest.UserName, changeRequest.UserSoid, changeRequest.FieldName, changeRequest.Data);
			SaveMember(member);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		public void DeleteTranscript(string memberSoid, string soid)
		{
			var member = GetMember(memberSoid);
			var transcript = member.Transcripts.FirstOrDefault(a => a.Soid == soid);
			if (transcript == null)
				return;
			member.Transcripts.Remove(transcript);
			SaveMember(member);
		}
		#endregion

		#region (bank) Check
		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateCheck(ChangeRequest changeRequest)
		{
			var memberSoid = changeRequest.ObjectSoid.Split("|").First();
			var CheckSoid = changeRequest.ObjectSoid.Split("|").Last();
			var member = GetMember(memberSoid);
			var check = member.Checks.FirstOrDefault(a => a.Soid == CheckSoid);
			var update = check.Update(changeRequest.UserName, changeRequest.UserSoid, changeRequest.FieldName, changeRequest.Data);
			SaveMember(member);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="checkSoid"></param>
		public void DeleteMemberCheck(string memberSoid, string checkSoid)
		{
			var member = GetMember(memberSoid);
			var memberCheck = member.Checks.FirstOrDefault(c => c.Soid == checkSoid);
			if (memberCheck == null)
				return;
			var mgrChecks = new CheckManager();
			mgrChecks.DeleteCheck(memberCheck.CheckSoid);
			mgrChecks.DeleteCheck(checkSoid);
			member.Checks.Remove(memberCheck);
			SaveMember(member);
		}
		#endregion

		#region Picture
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		public void DeletePicture(string memberSoid, string pictureSoid)
		{
			var member = GetMember(memberSoid);
			if (member == null)
				return;
			var picture = member.Pictures.FirstOrDefault(p => p.Soid == pictureSoid);
			if (picture == null)
				return;
			var pictureReference = picture.Reference;
			member.Pictures.Remove(picture);
			if (member.SelectedPicture == pictureReference)
			{
				var defaultPicture = member.Pictures.LastOrDefault(p => p.ApprovedOn.HasValue);
				if (defaultPicture == null)
					member.SelectedPicture = new Guid();
				else
					member.SelectedPicture = defaultPicture.Reference;
			}
			SaveMember(member);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		/// <param name="status"></param>
		/// <param name="staffSoid"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public string UpdatePicture(string memberSoid, string pictureSoid, string status, string staffSoid)
		{
			var member = GetMember(memberSoid);
			if (member == null)
				throw new Exception("Member not found");
			var picture = member.Pictures.FirstOrDefault(p => p.Soid == pictureSoid);
			if (picture == null)
				throw new Exception("Picture not found");
			switch (status)
			{
				case "A":
					picture.ApprovedOn = DateTime.UtcNow;
					picture.ApprovedBySoid = staffSoid;
					picture.RejectedOn = null;
					picture.RejectedBySoid = null;
					picture.Status = 1;
					member.SelectedPicture = picture.Reference;
					status = string.Format("Approved on {0:MM/dd/yyyy}", picture.ApprovedOn);
					break;
				case "R":
					picture.ApprovedOn = null;
					picture.ApprovedBySoid = null;
					picture.RejectedOn = DateTime.UtcNow;
					picture.RejectedBySoid = staffSoid;
					picture.Status = -1;
					if (member.SelectedPicture == picture.Reference)
					{
						var defaultPicture = member.Pictures.LastOrDefault(p => p.ApprovedOn.HasValue);
						if (defaultPicture == null)
							member.SelectedPicture = new Guid();
						else
							member.SelectedPicture = defaultPicture.Reference;
					}
					status = string.Format("Rejected on {0:MM/dd/yyyy}", picture.RejectedOn);
					break;
			}
			SaveMember(member);
			return status;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		/// <exception cref="Exception"></exception>
		public void AssignPicture(string memberSoid, string pictureSoid)
		{
			var member = GetMember(memberSoid);
			if (member == null)
				throw new Exception("Member not found");
			var picture = member.Pictures.FirstOrDefault(p => p.Soid == pictureSoid);
			if (picture == null)
				throw new Exception("Picture not found");
			member.SelectedPicture = picture.Reference;
			SaveMember(member);
		}
		#endregion
		#endregion

		#region Refresh
		/// <summary>
		/// 
		/// </summary>
		public void Refresh()
		{
			foreach (var member in GetMemberList())
			{
				if (member.NameFull.IsNullOrEmpty())
				{
					member.NameFull = string.Format("{0} {1}", member.NameFirst, member.NameLast);
					SaveMember(member);
				}
				if (member.Reference == new Guid())
				{
					member.Reference = Guid.NewGuid();
					SaveMember(member);
				}
				List<string> addresses = new List<string>();
				foreach (string soid in member.Addresses.Select(a => a.Soid).ToList())
				{
					var address = member.Addresses.FirstOrDefault(x => x.Soid == soid);
					if (!addresses.Contains(address.Full))
						addresses.Add(address.Full);
					else
						member.Addresses.Remove(address);
				}
				List<string> phoneNumbers = new List<string>();
				foreach (string soid in member.PhoneNumbers.Select(x => x.Soid).ToList())
				{
					var phoneNumber = member.PhoneNumbers.FirstOrDefault(a => a.Soid == soid);
					if (!phoneNumbers.Contains(phoneNumber.Full))
						phoneNumbers.Add(phoneNumber.Full);
					else
						member.PhoneNumbers.Remove(phoneNumber);
				}
				List<string> emailAddresses = new List<string>();
				foreach (string soid in member.EmailAddresses.Select(x => x.Soid).ToList())
				{
					var emailAddress = member.EmailAddresses.FirstOrDefault(a => a.Soid == soid);
					if (!emailAddresses.Contains(emailAddress.Full))
						emailAddresses.Add(emailAddress.Full);
					else
						member.EmailAddresses.Remove(emailAddress);
				}
				SaveMember(member);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		public void RefreshAllMembers()
		{
			foreach (string memberSoid in GetMemberList().Select(x => x.Soid).ToList())
				RefreshMember(memberSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		public void RefreshMember(string memberSoid)
		{
			var member = GetMember(memberSoid);
			member.Type = member.ComputedType();
			member.AdjustAddress();
			member.AdjustPhoneNumber();
			member.AdjustEmailAddress();
			if (!member.AdvisorSoid.IsNullOrEmpty())
			{
				var advisor = GetMember(member.AdvisorSoid);
				member.CacheAdvisor(advisor);
			}
			if (member.Students.Any())
			{
				var qryStudents = GetMemberList().Where(m => m.AdvisorSoid == memberSoid);
				member.CacheStudents(qryStudents.ToList());
			}
			SaveMember(member);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		public void ArchiveMember(string memberSoid)
		{
			var member = GetMember(memberSoid);
			member.Type = "Inactive";
			member.IsInactive = true;
			member.IsAdvisor = false;
			member.IsCandidate = false;
			member.IsDonor = false;
			member.IsGraduated = false;
			member.IsStaff = false;
			member.IsStudent = false;
			member.IsTrustee = false;
			member.YearInCollege = null;
		}

		/// <summary>
		/// 
		/// </summary>
		public string AdvanceCollegeYear(CommonLayer.Data.API.Membership.MemberYearChange student)
		{
			var member = GetMember(student.Soid);
			string advanceResult = member.AdvanceCollegeYear();
			SaveMember(member);
			student.YearInCollege = member.YearInCollege;
			if (!member.AdvisorSoid.IsNullOrEmpty())
			{
				var advisor = GetMember(member.AdvisorSoid);
				var advisorStudent = advisor.Students.FirstOrDefault(s => s.MemberSoid == student.Soid);
				if (advisorStudent != null)
				{
					advisorStudent.YearInCollege = student.YearInCollege;
					SaveMember(advisor);
				}
			}
			return advanceResult;
		}

		/// <summary>
		/// Refreshes the student cache on an Advisor
		/// </summary>
		/// <param name="memberSoid"></param>
		public void AdjustAdvisorStudentCache(string memberSoid)
		{
			var advisor = GetMember(memberSoid);
			if (advisor.Students.Any())
			{
				foreach (var student in advisor.Students)
				{
					var member = GetMember(student.Soid);
					student.MemberName = member.NameFull;
					student.PhoneNumber = member.PrimaryPhoneNumber;
					student.EmailAddress = member.PrimaryEmailAddress;
					student.YearInCollege = member.YearInCollege;
				}
			}
			SaveMember(advisor);
		}

		/// <summary>
		/// Refreshes the Advisor cache on a Student
		/// </summary>
		/// <param name="memberSoid"></param>
		public void AdjustStudentAdvisorCache(string memberSoid)
		{
			var student = GetMember(memberSoid);
			if (student.AdvisorSoid.IsNullOrEmpty())
				return;
			var advisor = GetMember(student.AdvisorSoid);
			student.AdvisorName = advisor.NameFull;
			student.AdvisorPhoneNumber = advisor.PrimaryPhoneNumber;
			student.AdvisorEmailAddress = advisor.PrimaryEmailAddress;
			SaveMember(student);
		}
		#endregion

		#region Reports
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
			StringBuilder sb = new StringBuilder();
			sb.Append("<h3>Result</h3>");
			sb.Append("<div>RESULT</div>");
			sb.Append("<div><b>Filter</b></div><ul>");
			foreach (string field in filters.Keys)
				sb.AppendFormat("<li>{0} = {1}</li>", field, filters[field]);
			sb.Append("</ul><div><b>Columns</b></div><ul>");
			foreach (string column in includedColumns)
				sb.AppendFormat("<li>{0}</li>", column.Substring(3));
			sb.Append("</ul>");
			return sb.ToString();
		}
		#endregion

		#region Banquet
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="documentSoid"></param>
		/// <exception cref="Exception"></exception>
		public void SetDocumentRSVP(string memberSoid, string documentSoid)
		{
			var member = GetMember(memberSoid);
			var memberDocument = member.Documents.FirstOrDefault(d => d.DocumentSoid == documentSoid);
			if (memberDocument == null)
				throw new Exception("Document not found");
			memberDocument.Replied = DateTime.UtcNow;
			SaveMember(member);
		}

		public void FixBanquet(string memberSoid, int year, CommonLayer.Data.Model.Banquets.Banquet banquet)
		{
			var member = GetMember(memberSoid);
			var participant = banquet.RollCall.FirstOrDefault(p => p.MemberSoid == memberSoid);
			if (member == null)
			{
				participant.RSVPTimestamp = "Not found";
				return;
			}
			var memberBanquet = member.Banquets.FirstOrDefault(b => b.BanquetSoid == banquet.Soid);
			if (memberBanquet == null)
			{
				memberBanquet = new CommonLayer.Data.Model.Membership.MemberBanquetAttendance();
				memberBanquet.BanquetSoid = banquet.Soid;
				member.Banquets.Add(memberBanquet);
			}
			memberBanquet.BanquetName = banquet.BanquetAreaName;
			memberBanquet.BanquetDateTime = banquet.BanquetDateTime;
			memberBanquet.YearInCollege = participant.YearInCollege;
			if (participant.RSVPTimestamp != null)
				memberBanquet.RSVPTimestamp = participant.RSVPTimestamp;
			else
			{
				if (year < DateTime.Today.Year)
				{

					memberBanquet.RSVPTimestamp = banquet.RSVPTimestamp;
				}
			}
			memberBanquet.RSVP = participant.RSVP;
			memberBanquet.Attending = participant.Attending;
			memberBanquet.MealChoice = participant.Preference;
			memberBanquet.IsDriver = participant.Driver;
			memberBanquet.Present = participant.Present;
			SaveMember(member);
			//var memberDocument = member.Documents.FirstOrDefault(d => d.DocumentKey.Contains(banquet.DocumentTypeSoid));
			//if (memberDocument == null)
			//{
			//	memberDocument = new CommonLayer.Data.Model.Membership.MemberDocument();
			//	memberDocument.DocumentSoid = participant.DocumentSoid;
			//	memberDocument.DocumentKey = $"{banquet.DocumentTypeSoid}-{banquet.Soid}-{participant.Soid}";
			//	member.Documents.Add(memberDocument);
			//}
			//memberDocument.Name = $"Banquet Invitation - {banquet.BanquetAreaName}, {banquet.BanquetDate.Year}";
			//memberDocument.EmailedOn = null;
			//SaveMember(member);
		}

		public Dictionary<string, string> GetMembersMap()
		{
			var map = new Dictionary<string, string>();
			foreach (var member in GetMemberList())
				map.Add(member.Soid, member.NameFull);
			return map;
		}

		public void ClearAllBanquets()
		{
			foreach (var member in GetMemberList())
			{
				member.Banquets.Clear();
				SaveMember(member);
			}
		}

		public void ClearBanquets(string memberSoid)
		{
			var member = GetMemberList().FirstOrDefault(m => m.Soid == memberSoid);
			if (member == null)
			{
				member.Banquets.Clear();
				SaveMember(member);
			}
		}
		#endregion

		#region Fixes
		public void StringifyDates()
		{
			foreach (var member in GetMemberList())
			{
				member.StringifyDates();
				SaveMember(member);
			}
		}
		#endregion
	}
}
