using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess.Model
{
	[BsonIgnoreExtraElements]
	public partial class Candidate : BaseDocument
	{
		#region Variables
		private List<CandidateGuest> _Guests;

		#endregion

		#region Properties
		public string ApprovedOn { set; get; }
		public string AlternateOn { set; get; }
		public string RejectedOn { set; get; }
		public string Status { set; get; }
		public int Slot { set; get; }
		public string InterviewerNames { set; get; }
		public string InterviewTime { set; get; }
		public float Distance { set; get; }
		public float TravelCost { set; get; }
		public float Tolls { set; get; }
		public float Hotel { set; get; }
		public float Payment { set; get; }
		public string Meal { set; get; }
		public List<CandidateGuest> Guests { set { _Guests = value; } get { return _Guests ?? (_Guests = new List<CandidateGuest>()); } }
		public string Notes { set; get; }
		public bool Present { set; get; }
		public string Decision { set; get; }

		#endregion

		public Candidate()
			: base()
		{
		}

		public Candidate(CommonLayer.Data.Model.NominationProcess.Candidate candidate, string userSoid, string userName) : base(candidate)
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
			ApprovedOn = candidate.ApprovedOn;
			AlternateOn = candidate.AlternateOn;
			RejectedOn = candidate.RejectedOn;
			Status = candidate.Status;
			Slot = candidate.Slot;
			InterviewerNames = candidate.InterviewerNames;
			InterviewTime = candidate.InterviewTime;
			Distance = candidate.Distance;
			TravelCost = candidate.TravelCost;
			Tolls = candidate.Tolls;
			Hotel = candidate.Hotel;
			Payment = candidate.Payment;
			Meal = candidate.Meal;
			foreach (var candidateGuest in candidate.Guests)
				Guests.Add(new CandidateGuest(candidateGuest, userSoid, userName));
			Notes = candidate.Notes;
			Present = candidate.Present;
			Decision = candidate.Decision;

		}

		public CommonLayer.Data.Model.NominationProcess.Candidate ToModel()
		{
			var candidate = new CommonLayer.Data.Model.NominationProcess.Candidate();
			candidate.Soid = Id.ToString();
			foreach (var update in Updates)
				candidate.Updates.Add(update.ToModel());
			candidate.CreatedAt = CreatedAt;
			candidate.CreatedBy = CreatedBy;
			candidate.CreatedID = CreatedID;
			candidate.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				candidate.Modifications.Add(update.ToModel());
			candidate.ApprovedOn = ApprovedOn;
			candidate.AlternateOn = AlternateOn;
			candidate.RejectedOn = RejectedOn;
			candidate.Status = Status;
			candidate.Slot = Slot;
			candidate.InterviewerNames = InterviewerNames;
			candidate.InterviewTime = InterviewTime;
			candidate.Distance = Distance;
			candidate.TravelCost = TravelCost;
			candidate.Tolls = Tolls;
			candidate.Hotel = Hotel;
			candidate.Payment = Payment;
			candidate.Meal = Meal;
			foreach (var candidateGuest in Guests)
				candidate.Guests.Add(candidateGuest.ToModel());
			candidate.Notes = Notes;
			candidate.Present = Present;
			candidate.Decision = Decision;

			return candidate;
		}
	}
}
