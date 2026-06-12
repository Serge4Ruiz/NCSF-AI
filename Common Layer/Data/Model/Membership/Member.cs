using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.CommonLayer.Data.Model.Membership
{
	public partial class Member
	{
		public bool IsMember
		{
			get
			{
				if (IsAdvisor)
					return true;
				if (IsCandidate)
					return true;
				if (IsGraduated)
					return true;
				if (IsStudent)
					return true;
				if (IsTrustee)
					return true;
				return false;
			}
		}

		public void AdjustAddress()
		{
			foreach (var address in Addresses.Where(x => !x.Active))
				address.Primary = false;
			var activeAddresses = Addresses.Where(x => x.Active);
			if (activeAddresses.Count() == 1)
			{
				var activeAddress = activeAddresses.First();
				activeAddress.Primary = true;
			}
			else if (activeAddresses.Count() > 1)
			{
				if (!activeAddresses.Any(a => a.Primary))
					activeAddresses.Last().Primary = true;
			}
		}

		public Address PrimaryAddress
		{
			get
			{
				var address = Addresses.FirstOrDefault(x => x.Active && x.Primary);
				if (address == null)
				{
					if (Addresses.Any())
						return Addresses.First();
					return new Address();
				}
				return address;
			}
		}

		public void AdjustPhoneNumber()
		{
			foreach (var phoneNumber in PhoneNumbers.Where(x => !x.Active))
				phoneNumber.Primary = false;
			var activePhoneNumbers = PhoneNumbers.Where(x => x.Active);
			if (activePhoneNumbers.Count() == 1)
			{
				var activePhoneNumber = activePhoneNumbers.First();
				activePhoneNumber.Primary = true;
			}
			else if (activePhoneNumbers.Count() > 1)
			{
				if (!activePhoneNumbers.Any(a => a.Primary))
					activePhoneNumbers.Last().Primary = true;
			}
		}

		public string PrimaryPhoneNumber
		{
			get
			{
				var phoneNumber = PhoneNumbers.FirstOrDefault(x => x.Active && x.Primary);
				if (phoneNumber == null)
				{
					if (PhoneNumbers.Any())
						return PhoneNumbers.First().Number;
					return "-";
				}
				return phoneNumber.Number;
			}
		}

		public void AdjustEmailAddress()
		{
			foreach (var emailAddress in EmailAddresses.Where(x => !x.Active))
				emailAddress.Primary = false;
			var activeEmailAddresses = EmailAddresses.Where(x => x.Active);
			if (activeEmailAddresses.Count() == 1)
			{
				var activeEmailAddress = activeEmailAddresses.First();
				activeEmailAddress.Primary = true;
			}
			else if (activeEmailAddresses.Count() > 1)
			{
				if (!activeEmailAddresses.Any(a => a.Primary))
					activeEmailAddresses.Last().Primary = true;
			}
		}

		public string PrimaryEmailAddress
		{
			get
			{
				var emailAddress = EmailAddresses.FirstOrDefault(x => x.Active && x.Primary);
				if (emailAddress == null)
				{
					if (EmailAddresses.Any())
						return EmailAddresses.First().Address;
					return "-";
				}
				return emailAddress.Address;
			}
		}

		public string DateOfBirth
		{
			get
			{
				if (BornOn.HasValue)
					return BornOn.Value.ToString("MM/dd/yyyy");
				return "n/a";
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ComputedType()
		{
			List<string> types = new List<string>();
			if (IsCandidate)
				types.Add("Candidate");
			if (IsStudent)
				types.Add("Student");
			if (IsAdvisor)
				types.Add("Advisor");
			if (IsTrustee)
				types.Add("Trustee");
			if (IsGraduated)
				types.Add("Graduated");
			if (IsStaff)
				types.Add("Staff");
			if (IsDonor)
				types.Add("Donor");
			if (IsInactive)
				types.Add("Inactive");
			return string.Join(" / ", types);
		}

		public string Status
		{
			get
			{
				var status = Statuses.LastOrDefault();
				if (status == null || status.Status != CurrentStatus)
				{
					status = new StatusHistory();
					status.ChangedOn = DateTime.UtcNow;
					status.Status = CurrentStatus;
					Statuses.Add(status);
					//var mgrMembers = new MemberManager();
					//mgrMembers.SaveMember(this);
				}
				return status.Status;
			}
		}

		public string CurrentStatus
		{
			get
			{
				switch (Type)
				{
					case "Candidate": return "Pending";
					case "Student": return "Enrolled";
					case "Graduated": return "Graduated";
					case "Not NCSF Recipient":
					case "Donor":
						return "Inactive";
					case "Advisor":
					case "Trustee":
					case "Staff":
						return "Active";
				}
				return "Unknown";
			}
		}

		public string GPA
		{
			get
			{
				var transcript = Transcripts.FirstOrDefault(t => t.ReportedOn.Year == DateTime.UtcNow.Year);
				if (transcript == null)
					return "";
				return transcript.GPA.ToString("0.00");
			}
		}

		public void CacheAdvisor(Member advisor)
		{
			AdvisorName = advisor.NameFull;
			AdvisorEmailAddress = advisor.PrimaryEmailAddress;
			AdvisorPhoneNumber = advisor.PrimaryPhoneNumber;
		}

		public void CacheStudents(List<Member> linkedStudents)
		{
			foreach (var advisorStudent in Students)
			{
				var linkedStudent = linkedStudents.FirstOrDefault(s => s.Soid == advisorStudent.MemberSoid);
				if (linkedStudent == null)
				{
					Console.WriteLine($"Missing linked student for {advisorStudent.Soid} : {advisorStudent.MemberName}");
					continue;
				}
				advisorStudent.MemberName = linkedStudent.NameFull;
				advisorStudent.EmailAddress = linkedStudent.PrimaryEmailAddress;
				advisorStudent.PhoneNumber = linkedStudent.PrimaryPhoneNumber;
				advisorStudent.YearInCollege = linkedStudent.YearInCollege;
				advisorStudent.TranscriptList.Clear();
				foreach (var transcript in linkedStudent.Transcripts)
				{
					var advisorStudentTranscript = new CommonLayer.Data.Model.Membership.AdvisorStudentTranscript();
					advisorStudentTranscript.Soid = transcript.Soid;
					advisorStudentTranscript.GPA = transcript.GPA.ToString("0.0000");
					advisorStudentTranscript.PeriodStart = transcript.PeriodStartDate;
					advisorStudentTranscript.PeriodEnd = transcript.PeriodEndDate;
					advisorStudentTranscript.ReportedOn = transcript.ReportedOnDate;
					advisorStudentTranscript.Comment = transcript.Comment;
					advisorStudent.TranscriptList.Add(advisorStudentTranscript);
				}
			}
		}

		public string BanquetAttendance
		{
			get
			{
				if (Banquets.Any(b => b.BanquetDate < DateTime.Today))
				{
					return string.Format("{0} / {1}",
						Banquets.Where(b => b.BanquetDate < DateTime.Today).Count(b => b.Present),
						Banquets.Where(b => b.BanquetDate < DateTime.Today).Count());
				}
				return "";
			}
		}

		public string BanquetLastAttendance
		{
			get
			{
				if (Banquets.Any(b => b.BanquetDate < DateTime.Today))
				{
					return Banquets
						.Where(b => b.BanquetDate < DateTime.Today)
						.Last().BanquetDate.ToString("MM/dd/yyyy");
				}
				return "";
			}
		}

		public string BanquetNextScheduled
		{
			get
			{
				if (Banquets.Any(b => b.BanquetDate > DateTime.Today))
				{
					return Banquets
						.Where(b => b.BanquetDate > DateTime.Today)
						.OrderBy(b => b.BanquetDate)
						.First().BanquetDate.ToString("MM/dd/yyyy");
				}
				return "";
			}
		}

		public string LastCheckOn
		{
			get
			{
				var check = Checks.OrderBy(c => c.PrintedOn).LastOrDefault();
				if (check == null)
					return "";
				if (check.PrintedOn.HasValue)
					return check.PrintedOn.Value.ToString("MM/dd/yyyy");
				return "?";
			}
		}

		public string LastCheckAmount
		{
			get
			{
				var check = Checks.OrderBy(c => c.PrintedOn).LastOrDefault();
				if (check == null)
					return "";
				return check.Amount.ToString("#,##0.00");
			}
		}

		public string CheckCount
		{
			get
			{
				return Checks.Count.ToString();
			}
		}

		public string CheckTotalToDate
		{
			get
			{
				if (Checks.Any())
					return Checks.Sum(c => c.Amount).ToString("#,##0.00");
				return "";
			}
		}

		public string ProbationInfo
		{
			get
			{
				var probation = Probations.FirstOrDefault(p => !p.FinishedOn.HasValue);
				if (probation == null)
					return "";
				return string.Format("Since {0:MM/dd/yyyy}", probation.StartedOn);
			}
		}

		public string LeaveInfo
		{
			get
			{
				var leave = Leaves.FirstOrDefault(l => !l.FinishedOn.HasValue);
				if (leave == null)
					return "";
				return string.Format("Since {0:MM/dd/yyyy}", leave.StartedOn);
			}
		}

		/// <summary>
		/// If a pictureSoid is set, return it. If not, try to find the default. If any, recurse, if not, return the empty default one.
		/// </summary>
		public string ProfilePicture
		{
			get
			{
				if (SelectedPicture != new Guid())
					return SelectedPicture.ToString();
				var defaultPicture = Pictures.LastOrDefault(p => p.ApprovedOn.HasValue);
				if (defaultPicture == null)
					return "";
				else
					SelectedPicture = defaultPicture.Reference;
				//var mgrMembers = new MemberManager();
				//mgrMembers.SaveMember(this);
				return ProfilePicture;
			}
		}

		public int CollegeYear
		{
			get
			{
				if (IsCandidate)
					return 0;
				switch (YearInCollege)
				{
					case "Freshman": return 1;
					case "Sophomore": return 2;
					case "Junior": return 3;
					case "Senior": return 4;
					case "5th Year": return 5;
					case "Graduate": return 6;
					default: return -1;
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		partial void TransformData()
		{
			_data = _data.Trim();
			var typeList = new List<string>();
			string type = (Type ?? "").Replace(" ", "");
			if (!type.IsNullOrEmpty())
				typeList = type.Split('/').ToList();
			switch (_fieldName)
			{
				case "IsCandidate":
				case "IsStudent":
				case "IsGraduated":
				case "IsAdvisor":
				case "IsTrustee":
				case "IsDonor":
				case "IsStaff":
				case "IsInactive":
					type = _fieldName.Replace("Is", "");
					bool add = Convert.ToBoolean(_data);
					if (add)
					{
						if (!typeList.Contains(type))
							typeList.Add(type);
					}
					else
					{
						typeList.Remove(type);
					}
					break;
			}
			Type = string.Join(" / ", typeList);
		}

		/// <summary>
		/// Converts the Birth Date from a Date to a string, avoiding changes due to the time zone
		/// </summary>
		public void StringifyDates()
		{
			if (BornOn.HasValue)
				BirthdayDate = BornOn.Value.ToString("yyyy-MM-dd");
			if (EnteredOn > DateTime.MinValue)
				EnteredDate = EnteredOn.ToString("yyyy-MM-dd");
			if (AwardedOn > DateTime.MinValue)
				AwardedDate = AwardedOn.ToString("yyyy-MM-dd");
		}

		public string AdvanceCollegeYear()
		{
			if (YearChangedOn.HasValue && YearChangedOn.Value.Year == DateTime.Today.Year)
				return $"Already changed this year on {YearChangedOn.Value.ToString("MM/dd/yyyy")}";
			if (Leaves.Any(l => !l.FinishedOn.HasValue))
				return "On Leave";
			string previousYearInCollege = YearInCollege;
			string newYearInCollege = YearInCollege;
			if (IsStudent)
			{
				switch (YearInCollege)
				{
					case "Freshman": YearInCollege = "Sophomore"; newYearInCollege = YearInCollege; break;
					case "Sophomore": YearInCollege = "Junior"; newYearInCollege = YearInCollege; break;
					case "Junior": YearInCollege = "Senior"; newYearInCollege = YearInCollege; break;
					case "Senior":
						YearInCollege = null;
						IsStudent = false;
						IsGraduated = true;
						Type = "Graduated";
						newYearInCollege = "Graduated";
						break;
				}
			}
			else
			{
				IsCandidate = false;
				IsStudent = true;
				Type = "Student";
				YearInCollege = "Freshman";
			}
			YearChangedOn = DateTime.Today;
			return $"Changed from [{previousYearInCollege}] to [{newYearInCollege}]";
		}
	}
}
