using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination.Model
{
	[BsonIgnoreExtraElements]
	public partial class Candidate : BaseDocument
	{
		#region Variables
		private List<CandidateGuest> _Guests;

		#endregion

		#region Properties
		public string ApplicationSoid { set; get; }
		public int Year { set; get; }
		public int Rank { set; get; }
		public float GPA { set; get; }
		public string FirstName { set; get; }
		public string LastName { set; get; }
		public string FullName { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrZipCode { set; get; }
		public string PhoneNumber { set; get; }
		public string EmailAddress { set; get; }
		public string InterviewSoid { set; get; }
		public float Distance { set; get; }
		public float TravelCost { set; get; }
		public float Tolls { set; get; }
		public float Hotel { set; get; }
		public float Payment { set; get; }
		public string Meal { set; get; }
		public string Notes { set; get; }
		public int Slot { set; get; }
		public string InterviewerNames { set; get; }
		public DateTime InterviewTime { set; get; }
		public string InterviewTimestamp { set; get; }
		public DateTime? ApprovedOn { set; get; }
		public string ApprovedDate { set; get; }
		public DateTime? AlternateOn { set; get; }
		public string AlternateDate { set; get; }
		public DateTime? RejectedOn { set; get; }
		public string RejectedDate { set; get; }
		public string MemberSoid { set; get; }
		public string Status { set; get; }
		public string Decision { set; get; }
		public bool Present { set; get; }
		public float GPAWeighted { set; get; }
		public string InterviewTimeSlot { set; get; }
		public float GPANonWeighted { set; get; }
		public List<CandidateGuest> Guests { set { _Guests = value; } get { return _Guests ?? (_Guests = new List<CandidateGuest>()); } }

		#endregion

		public Candidate()
			: base()
		{
		}

		public Candidate(CommonLayer.Data.Model.Nomination.Candidate candidate, string userSoid, string userName) : base(candidate)
		{
			if (candidate == null)
				return;
			if (candidate.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(candidate.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			ApplicationSoid = candidate.ApplicationSoid;
			Year = candidate.Year;
			Rank = candidate.Rank;
			GPA = candidate.GPA;
			FirstName = candidate.FirstName;
			LastName = candidate.LastName;
			FullName = candidate.FullName;
			AddrStreet = candidate.AddrStreet;
			AddrCity = candidate.AddrCity;
			AddrZipCode = candidate.AddrZipCode;
			PhoneNumber = candidate.PhoneNumber;
			EmailAddress = candidate.EmailAddress;
			InterviewSoid = candidate.InterviewSoid;
			Distance = candidate.Distance;
			TravelCost = candidate.TravelCost;
			Tolls = candidate.Tolls;
			Hotel = candidate.Hotel;
			Payment = candidate.Payment;
			Meal = candidate.Meal;
			Notes = candidate.Notes;
			Slot = candidate.Slot;
			InterviewerNames = candidate.InterviewerNames;
			InterviewTime = candidate.InterviewTime;
			InterviewTimestamp = candidate.InterviewTimestamp;
			ApprovedOn = candidate.ApprovedOn;
			ApprovedDate = candidate.ApprovedDate;
			AlternateOn = candidate.AlternateOn;
			AlternateDate = candidate.AlternateDate;
			RejectedOn = candidate.RejectedOn;
			RejectedDate = candidate.RejectedDate;
			MemberSoid = candidate.MemberSoid;
			Status = candidate.Status;
			Decision = candidate.Decision;
			Present = candidate.Present;
			GPAWeighted = candidate.GPAWeighted;
			InterviewTimeSlot = candidate.InterviewTimeSlot;
			GPANonWeighted = candidate.GPANonWeighted;
			foreach (var candidateGuest in candidate.Guests)
				Guests.Add(new CandidateGuest(candidateGuest, userSoid, userName));

		}

		public CommonLayer.Data.Model.Nomination.Candidate ToModel()
		{
			var candidate = new CommonLayer.Data.Model.Nomination.Candidate();
			candidate.Soid = Id.ToString();
			foreach (var update in Updates)
				candidate.Updates.Add(update.ToModel());
			candidate.CreatedAt = CreatedAt;
			candidate.CreatedBy = CreatedBy;
			candidate.CreatedID = CreatedID;
			candidate.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				candidate.Modifications.Add(update.ToModel());
			candidate.ApplicationSoid = ApplicationSoid;
			candidate.Year = Year;
			candidate.Rank = Rank;
			candidate.GPA = GPA;
			candidate.FirstName = FirstName;
			candidate.LastName = LastName;
			candidate.FullName = FullName;
			candidate.AddrStreet = AddrStreet;
			candidate.AddrCity = AddrCity;
			candidate.AddrZipCode = AddrZipCode;
			candidate.PhoneNumber = PhoneNumber;
			candidate.EmailAddress = EmailAddress;
			candidate.InterviewSoid = InterviewSoid;
			candidate.Distance = Distance;
			candidate.TravelCost = TravelCost;
			candidate.Tolls = Tolls;
			candidate.Hotel = Hotel;
			candidate.Payment = Payment;
			candidate.Meal = Meal;
			candidate.Notes = Notes;
			candidate.Slot = Slot;
			candidate.InterviewerNames = InterviewerNames;
			candidate.InterviewTime = InterviewTime;
			candidate.InterviewTimestamp = InterviewTimestamp;
			candidate.ApprovedOn = ApprovedOn;
			candidate.ApprovedDate = ApprovedDate;
			candidate.AlternateOn = AlternateOn;
			candidate.AlternateDate = AlternateDate;
			candidate.RejectedOn = RejectedOn;
			candidate.RejectedDate = RejectedDate;
			candidate.MemberSoid = MemberSoid;
			candidate.Status = Status;
			candidate.Decision = Decision;
			candidate.Present = Present;
			candidate.GPAWeighted = GPAWeighted;
			candidate.InterviewTimeSlot = InterviewTimeSlot;
			candidate.GPANonWeighted = GPANonWeighted;
			foreach (var candidateGuest in Guests)
				candidate.Guests.Add(candidateGuest.ToModel());

			return candidate;
		}
	}
}
