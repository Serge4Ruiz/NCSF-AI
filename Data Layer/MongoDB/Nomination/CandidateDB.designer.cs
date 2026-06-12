using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination
{
	public partial class CandidateDB : DocumentList<Model.Candidate>
	{
		public CandidateDB()
			: base(new Model.Candidate())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.Candidate> Search(CommonLayer.Data.Filter.Nomination.Candidate filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Candidate>.Filter;
			var queries = new List<FilterDefinition<Model.Candidate>>();
			if (!filter.ApplicationSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ApplicationSoid, "i");
					queries.Add(builder.Regex("ApplicationSoid", regex));
			}
			if (filter.Year.HasValue)
			{
					queries.Add(builder.Eq("Year", filter.Year.Value));
			}
			if (filter.Rank.HasValue)
			{
					queries.Add(builder.Eq("Rank", filter.Rank.Value));
			}
			if (filter.GPA.HasValue)
			{
					queries.Add(builder.Eq("GPA", filter.GPA.Value));
			}
			if (!filter.FirstName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.FirstName, "i");
					queries.Add(builder.Regex("FirstName", regex));
			}
			if (!filter.LastName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.LastName, "i");
					queries.Add(builder.Regex("LastName", regex));
			}
			if (!filter.FullName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.FullName, "i");
					queries.Add(builder.Regex("FullName", regex));
			}
			if (!filter.AddrStreet.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrStreet, "i");
					queries.Add(builder.Regex("AddrStreet", regex));
			}
			if (!filter.AddrCity.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrCity, "i");
					queries.Add(builder.Regex("AddrCity", regex));
			}
			if (!filter.AddrZipCode.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrZipCode, "i");
					queries.Add(builder.Regex("AddrZipCode", regex));
			}
			if (!filter.PhoneNumber.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.PhoneNumber, "i");
					queries.Add(builder.Regex("PhoneNumber", regex));
			}
			if (!filter.EmailAddress.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.EmailAddress, "i");
					queries.Add(builder.Regex("EmailAddress", regex));
			}
			if (!filter.InterviewSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InterviewSoid, "i");
					queries.Add(builder.Regex("InterviewSoid", regex));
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
			if (filter.Slot.HasValue)
			{
					queries.Add(builder.Eq("Slot", filter.Slot.Value));
			}
			if (!filter.InterviewerNames.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InterviewerNames, "i");
					queries.Add(builder.Regex("InterviewerNames", regex));
			}
			if (filter.InterviewTime.HasValue)
			{
					queries.Add(builder.Eq("InterviewTime", new BsonDateTime(filter.InterviewTime.Value)));
			}
			if (!filter.InterviewTimestamp.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InterviewTimestamp, "i");
					queries.Add(builder.Regex("InterviewTimestamp", regex));
			}
			if (filter.ApprovedOn.HasValue)
			{
					queries.Add(builder.Eq("ApprovedOn", new BsonDateTime(filter.ApprovedOn.Value)));
			}
			if (!filter.ApprovedDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ApprovedDate, "i");
					queries.Add(builder.Regex("ApprovedDate", regex));
			}
			if (filter.AlternateOn.HasValue)
			{
					queries.Add(builder.Eq("AlternateOn", new BsonDateTime(filter.AlternateOn.Value)));
			}
			if (!filter.AlternateDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AlternateDate, "i");
					queries.Add(builder.Regex("AlternateDate", regex));
			}
			if (filter.RejectedOn.HasValue)
			{
					queries.Add(builder.Eq("RejectedOn", new BsonDateTime(filter.RejectedOn.Value)));
			}
			if (!filter.RejectedDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.RejectedDate, "i");
					queries.Add(builder.Regex("RejectedDate", regex));
			}
			if (!filter.MemberSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MemberSoid, "i");
					queries.Add(builder.Regex("MemberSoid", regex));
			}
			if (!filter.Status.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Status, "i");
					queries.Add(builder.Regex("Status", regex));
			}
			if (!filter.Decision.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Decision, "i");
					queries.Add(builder.Regex("Decision", regex));
			}
			if (filter.Present.HasValue)
			{
					queries.Add(builder.Eq("Present", filter.Present.Value));
			}
			if (filter.GPAWeighted.HasValue)
			{
					queries.Add(builder.Eq("GPAWeighted", filter.GPAWeighted.Value));
			}
			if (!filter.InterviewTimeSlot.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InterviewTimeSlot, "i");
					queries.Add(builder.Regex("InterviewTimeSlot", regex));
			}
			if (filter.GPANonWeighted.HasValue)
			{
					queries.Add(builder.Eq("GPANonWeighted", filter.GPANonWeighted.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Nomination.Candidate(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Nomination.Candidate(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Nomination.Candidate GetCandidate(string soid)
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

		public string SaveCandidate(CommonLayer.Data.Model.Nomination.Candidate value, string userSoid, string userName)
		{
			var candidate = new Model.Candidate(value, userSoid, userName);
			var db = new CandidateDB();
			value.Soid = candidate.Id.ToString();
			db.Save(candidate, value.Soid);
			return candidate.Id.ToString();
		}
	}
}
