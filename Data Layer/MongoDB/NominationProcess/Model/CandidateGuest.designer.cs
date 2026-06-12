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
	public partial class CandidateGuest : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string CandidateSoid { set; get; }
		public string Relationship { set; get; }
		public string Meal { set; get; }
		public string Notes { set; get; }

		#endregion

		public CandidateGuest()
			: base()
		{
		}

		public CandidateGuest(CommonLayer.Data.Model.NominationProcess.CandidateGuest candidateGuest, string userSoid, string userName) : base(candidateGuest)
		{
			if (candidateGuest == null)
				return;
			if (candidateGuest.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(candidateGuest.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			CandidateSoid = candidateGuest.CandidateSoid;
			Relationship = candidateGuest.Relationship;
			Meal = candidateGuest.Meal;
			Notes = candidateGuest.Notes;

		}

		public CommonLayer.Data.Model.NominationProcess.CandidateGuest ToModel()
		{
			var candidateGuest = new CommonLayer.Data.Model.NominationProcess.CandidateGuest();
			candidateGuest.Soid = Id.ToString();
			foreach (var update in Updates)
				candidateGuest.Updates.Add(update.ToModel());
			candidateGuest.CreatedAt = CreatedAt;
			candidateGuest.CreatedBy = CreatedBy;
			candidateGuest.CreatedID = CreatedID;
			candidateGuest.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				candidateGuest.Modifications.Add(update.ToModel());
			candidateGuest.CandidateSoid = CandidateSoid;
			candidateGuest.Relationship = Relationship;
			candidateGuest.Meal = Meal;
			candidateGuest.Notes = Notes;

			return candidateGuest;
		}
	}
}
