using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class Candidate : Model
	{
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
		public int GuestsCount { set; get; }


		public Candidate() { }

		public Candidate(Data.Model.Nomination.Candidate candidate)
		{
			Soid = candidate.Soid;
			CreatedOn = candidate.CreatedOn;
			CreatedBy = candidate.CreatedBy;
			CreatedID = candidate.CreatedID;
			CreatedAt = candidate.CreatedAt;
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
			GuestsCount = candidate.Guests.Count();

		}
	}
}
