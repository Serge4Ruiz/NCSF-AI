using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.API.Nomination;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Nomination
{
	public partial class CandidateManager
	{
		public void CreateCandidates()
		{
			int year = DateTime.Today.Year;
			var mgrApplications = new ApplicationManager();
			var qry = mgrApplications.GetApplicationList().Where(a => a.Year == year && (a.Status == "Approved" || a.Status == "Underachiever"));
			foreach (var application in qry)
			{
				var candidate = new CommonLayer.Data.Model.Nomination.Candidate();
				if (!application.CandidateSoid.IsNullOrEmpty())
					candidate = GetCandidate(application.CandidateSoid);
				candidate.CreatedOn = DateTime.UtcNow;
				candidate.ApplicationSoid = application.Soid;
				candidate.Year = year;
				candidate.Rank = application.Rank;
				candidate.FirstName = application.NameFirst;
				candidate.LastName = application.NameLast;
				candidate.FullName = application.NameFirst + " " + application.NameLast;
				candidate.AddrStreet = application.AddrStreet;
				candidate.AddrCity = application.AddrCity;
				candidate.AddrZipCode = application.AddrZip;
				candidate.GPANonWeighted = application.GPANonWeighted;
				candidate.GPAWeighted = application.GPAWeighted;
				candidate.Status = application.Status;
				candidate.Rank = application.Rank;
				candidate.GPANonWeighted = application.GPANonWeighted;
				candidate.GPAWeighted = application.GPAWeighted;
				candidate.FullName = application.NameFull;
				string candidateSoid = SaveCandidate(candidate);
				application.CandidateSoid = candidateSoid;
				mgrApplications.SaveApplication(application);
			}
		}

		public void FixMissingFields(int year)
		{
			var mgrApplications = new ApplicationManager();
			var applications = mgrApplications.GetApplicationList().Where(a => a.Year == year);
			var candidateList = new List<CommonLayer.Data.API.Nomination.Candidate>();
			var candidates = GetCandidateList().Where(a => a.Year == year);
			var mgrProcesses = new NominationProcessManager();
			var process = mgrProcesses.GetProcess(year);
			foreach (var candidate in candidates)
			{
				var application = applications.FirstOrDefault(a => a.CandidateSoid == candidate.Soid);
				if (application != null)
				{
					candidate.Rank = application.Rank;
					candidate.FirstName = application.NameFirst;
					candidate.LastName = application.NameLast;
					candidate.EmailAddress = application.EmailAddress;
					candidate.PhoneNumber = application.PhoneNumber;
					candidate.GPANonWeighted = application.GPANonWeighted;
					candidate.GPAWeighted = application.GPAWeighted;
					candidate.GPA = application.GPANonWeighted;
					candidate.FullName = application.NameFull;
					SaveCandidate(candidate);
					var slot = process.Interview.Schedules.FirstOrDefault(s => s.CandidateSoid == candidate.Soid);
					if (slot != null)
					{
						slot.CandidateName = candidate.FullName;
						slot.GPA = candidate.GPA;
						slot.Rank = candidate.Rank;
					}
				}
			}
			mgrProcesses.SaveNominationProcess(process);
		}

		public void ResetCandidates()
		{
			int year = DateTime.Today.Year;
			var mgrApplications = new ApplicationManager();
			foreach (var application in mgrApplications.GetApplicationList().Where(a => a.Year == year))
			{
				if (application.CandidateSoid == null)
					continue;
				DeleteCandidate(application.CandidateSoid);
				application.CandidateSoid = null;
				mgrApplications.SaveApplication(application);
			}
			foreach (string candidateSoid in GetCandidateList().Where(c => c.Year == year).Select(c => c.Soid).ToList())
			{
				DeleteCandidate(candidateSoid);
			}
		}

		public void RefreshStatuses()
		{
			int year = DateTime.Today.Year;
			var mgrCandidates = new CandidateManager();
			var mgrApplications = new ApplicationManager();
			foreach (var candidate in mgrCandidates.GetCandidateList().Where(c => c.Year == year))
			{
				var application = mgrApplications.GetApplication(candidate.ApplicationSoid);
				if (application.Soid != null)
				{
					candidate.Status = application.Status;
					mgrCandidates.SaveCandidate(candidate);
				}
			}
		}

		public void ToggleCandidateStatus(string soid, string status)
		{
			var candidate = GetCandidate(soid);
			candidate.Status = status;
			SaveCandidate(candidate);
		}

		public void ToggleCandidateDecision(string soid, string status)
		{
			var candidate = GetCandidate(soid);
			candidate.Decision = status;
			SaveCandidate(candidate);
		}

		public Dictionary<string, int> GetDecisionStatistics()
		{
			Dictionary<string, int> statistics = new Dictionary<string, int>();
			statistics.Add("Approved", 0);
			statistics.Add("Pending", 0);
			statistics.Add("Rejected", 0);
			statistics.Add("Alternate", 0);
			statistics.Add("Underachiever", 0);
			statistics.Add("Declined", 0);
			statistics.Add("NotConsidered", 0);
			foreach (var candidate in GetCandidateList().Where(c => c.Year == DateTime.Today.Year && c.Decision != null))
			{
				string decision = candidate.Decision.Replace(" ", "");
				if (!statistics.ContainsKey(decision))
					statistics.Add(decision, 0);
				statistics[decision]++;
			}
			return statistics;
		}

		public void CreateMembers()
		{
			var qry = GetCandidateList().Where(c => c.Year == DateTime.Today.Year && (c.Decision == "Approved" || c.Decision == "Underachiever"));
			var mgrUsers = new DataAccessLayer.Admin.UserManager();
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var mgrApplications = new ApplicationManager();
			var mgrSchools = new SchoolManager();
			foreach (var candidate in qry)
			{
				var application = mgrApplications.GetApplication(candidate.ApplicationSoid);
				#region User
				var user = mgrUsers.GetUserList().FirstOrDefault(u => u.Soid == candidate.Soid);
				if (user == null)
				{
					user = new CommonLayer.Data.Model.Admin.User();
					user.Soid = candidate.Soid;
					user.CreatedOn = DateTime.UtcNow;
					user.ExpiresOn = DateTime.UtcNow.AddYears(1);
					user.IsNew = true;
					user.Reset = true;
					user.Reference = Guid.NewGuid();
				}
				user.EmailAddress = application.EmailAddress;
				user.Password = application.Password.Base64Encode();
				user.Role = "Candidate";
				user.ScreenName = application.NameFirst;
				user.UserName = application.EmailAddress.ToUpper();
				mgrUsers.SaveUser(user, null, null);
				#endregion
				#region Member
				var member = mgrMembers.GetMemberList().FirstOrDefault(m => m.Soid == candidate.Soid);
				if (member == null)
				{
					member = new CommonLayer.Data.Model.Membership.Member();
					member.Soid = candidate.Soid;
					#region Address
					member.Addresses.Add(new CommonLayer.Data.Model.Membership.Address()
					{
						Active = true,
						City = application.AddrCity,
						Line2 = application.AddrLine2,
						Primary = true,
						State = "CA",
						Street = application.AddrStreet,
						Type = "Home",
						ZipCode = application.AddrZip
					});
					#endregion
					#region Email address
					member.EmailAddresses.Add(new CommonLayer.Data.Model.Membership.EmailAddress()
					{
						Active = true,
						Address = application.EmailAddress,
						Primary = true,
						Type = "Home"
					});
					#endregion
					#region Phone Number
					member.PhoneNumbers.Add(new CommonLayer.Data.Model.Membership.PhoneNumber()
					{
						Active = true,
						Number = application.PhoneNumber,
						Type = "Home"
					});
					#endregion
				}
				member.Type = "Candidate";
				member.NameFirst = application.NameFirst;
				member.NameMiddle = application.NameMiddle;
				member.NameLast = application.NameLast;
				member.NameFull = string.Format("{0} {1}", application.NameFirst, application.NameLast);
				member.AwardedOn = DateTime.Today;
				member.BirthPlace = application.ApplicationSelf.BirthPlace;
				member.BornOn = application.ApplicationSelf.BirthDate;
				member.Citizenship = application.ApplicationSelf.Citizenship;
				member.HighSchool = application.SchoolName;
				member.IsCandidate = true;
				member.EnteredDate = application.SubmittedDate;
				member.AwardedDate = application.ApprovedDate;
				#endregion
				string memberSoid = mgrMembers.SaveMember(member, null, null);
				#region School
				var school = mgrSchools.GetSchoolList().FirstOrDefault(s => s.Soid == application.SchoolSoid);
				if (school != null)
				{
					var student = school.Students.FirstOrDefault(s => s.Soid == candidate.Soid);
					if (student != null)
						student.Status = "Recipient";
					mgrSchools.SaveSchool(school);
				}
				#endregion
				SaveCandidate(candidate);
			}
		}

		public void AdjustTravelCost(int year)
		{
			var mgrProcesses = new NominationProcessManager();
			var mgrApplications = new ApplicationManager();
			float mpg = .0f;
			float fuelPrice = .0f;
			var process = mgrProcesses.GetNominationProcess(year);
			mpg = process.Interview.MPG;
			fuelPrice = process.Interview.FuelPrice;
			foreach (var candidate in GetCandidateList().Where(c => c.Year == process.Year))
			{
				candidate.TravelCost = 2 * candidate.Distance * fuelPrice / mpg;
				int total = (int)(candidate.TravelCost + candidate.Tolls + candidate.Hotel + 0.9f);
				candidate.Payment = float.Parse(string.Format("{0:0.00}", total));
				if (candidate.ApplicationSoid != null)
				{
					var application = mgrApplications.GetApplication(candidate.ApplicationSoid);
					if (application != null)
					{
						if (application.ApprovedDate != null)
						{
							candidate.Status = application.Status;
							if (candidate.FirstName.IsNullOrEmpty()) candidate.FirstName = application.NameFirst;
							if (candidate.LastName.IsNullOrEmpty()) candidate.LastName = application.NameLast;
							if (candidate.EmailAddress.IsNullOrEmpty()) candidate.EmailAddress = application.EmailAddress;
							if (candidate.PhoneNumber.IsNullOrEmpty()) candidate.PhoneNumber = application.PhoneNumber;
						}
					}
					SaveCandidate(candidate);
				}
			}
		}

		public UpdateResult VoidDate(string soid, string fieldName)
		{
			var update = new UpdateResult();
			update.Data = null;
			update.Display = null;
			update.FieldName = fieldName;
			update.Soid = soid;
			var candidate = GetCandidate(soid);
			if (candidate == null)
				return update;
			switch (fieldName)
			{
				case "AlternateOn": if (candidate.AlternateOn.HasValue) { update.Changed = true; candidate.AlternateOn = null; }; break;
				case "ApprovedOn": if (candidate.ApprovedOn.HasValue) { update.Changed = true; candidate.ApprovedOn = null; }; break;
				case "RejectedOn": if (candidate.RejectedOn.HasValue) { update.Changed = true; candidate.RejectedOn = null; }; break;
			}
			SaveCandidate(candidate);
			return update;
		}

		public UpdateResult UpdateGuest(string candidateSoid, string guestSoid, string fieldName, string data)
		{
			var candidate = GetCandidate(candidateSoid);
			var guest = candidate.Guests.FirstOrDefault(g => g.Soid == guestSoid);
			var updateResult = new UpdateResult();
			data = data.Trim();
			updateResult.Data = data;
			updateResult.Display = data;
			updateResult.FieldName = fieldName;
			updateResult.Soid = guestSoid + "-" + candidateSoid;
			switch (fieldName)
			{
				case CommonLayer.Data.Model.Nomination.CandidateGuest.FIELD_MEAL: if (guest.Meal != data) { updateResult.Changed = true; guest.Meal = data; }; break;
				case CommonLayer.Data.Model.Nomination.CandidateGuest.FIELD_NOTES: if (guest.Notes != data) { updateResult.Changed = true; guest.Notes = data; }; break;
				case CommonLayer.Data.Model.Nomination.CandidateGuest.FIELD_RELATIONSHIP: if (guest.Relationship != data) { updateResult.Changed = true; guest.Relationship = data; }; break;
			}
			if (updateResult.Changed)
				SaveCandidate(candidate);
			return updateResult;
		}

		public void ResetDecisions()
		{
			foreach (var candidate in GetCandidateList().Where(c => c.Year == DateTime.Today.Year))
			{
				candidate.Decision = null;
				SaveCandidate(candidate);
			}
		}
	}
}
