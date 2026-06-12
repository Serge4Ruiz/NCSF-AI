using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess
{
	public partial class CandidateDB : DocumentList<Model.Candidate>
	{
		public CandidateDB()
			: base(new Model.Candidate())
		{
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Candidate> Search(CommonLayer.Data.Filter.NominationProcess.Candidate filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Candidate>.Filter;
			var queries = new List<FilterDefinition<Model.Candidate>>();
			if (!filter.ApprovedOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ApprovedOn, "i");
					queries.Add(builder.Regex("ApprovedOn", regex));
			}
			if (!filter.AlternateOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AlternateOn, "i");
					queries.Add(builder.Regex("AlternateOn", regex));
			}
			if (!filter.RejectedOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.RejectedOn, "i");
					queries.Add(builder.Regex("RejectedOn", regex));
			}
			if (!filter.Status.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Status, "i");
					queries.Add(builder.Regex("Status", regex));
			}
			if (filter.Slot.HasValue)
			{
					queries.Add(builder.Eq("Slot", filter.Slot.Value));
			}
			if (!filter.InterviewerNames.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InterviewerNames, "i");
					queries.Add(builder.Regex("InterviewerNames", regex));
			}
			if (!filter.InterviewTime.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InterviewTime, "i");
					queries.Add(builder.Regex("InterviewTime", regex));
			}
			if (filter.Distance.HasValue)
			{
					queries.Add(builder.Eq("Distance", filter.Distance.Value));
			}
			if (filter.TravelCost.HasValue)
			{
					queries.Add(builder.Eq("TravelCost", filter.TravelCost.Value));
			}
			if (filter.Tolls.HasValue)
			{
					queries.Add(builder.Eq("Tolls", filter.Tolls.Value));
			}
			if (filter.Hotel.HasValue)
			{
					queries.Add(builder.Eq("Hotel", filter.Hotel.Value));
			}
			if (filter.Payment.HasValue)
			{
					queries.Add(builder.Eq("Payment", filter.Payment.Value));
			}
			if (!filter.Meal.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Meal, "i");
					queries.Add(builder.Regex("Meal", regex));
			}
			if (!filter.Notes.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Notes, "i");
					queries.Add(builder.Regex("Notes", regex));
			}
			if (filter.Present.HasValue)
			{
					queries.Add(builder.Eq("Present", filter.Present.Value));
			}
			if (!filter.Decision.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Decision, "i");
					queries.Add(builder.Regex("Decision", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.NominationProcess.Candidate(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.NominationProcess.Candidate(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.NominationProcess.Candidate GetCandidate(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new CandidateDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("Candidate not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveCandidate(CommonLayer.Data.Model.NominationProcess.Candidate value, string userSoid, string userName)
		{
			var candidate = new Model.Candidate(value, userSoid, userName);
			var db = new CandidateDB();
			value.Soid = candidate.Id.ToString();
			db.Save(candidate, value.Soid);
			return candidate.Id.ToString();
		}
	}
}
