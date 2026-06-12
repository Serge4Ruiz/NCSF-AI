using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination
{
	public partial class NominationProcessDB : DocumentList<Model.NominationProcess>
	{
		public NominationProcessDB()
			: base(new Model.NominationProcess())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.NominationProcess> Search(CommonLayer.Data.Filter.Nomination.NominationProcess filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.NominationProcess>.Filter;
			var queries = new List<FilterDefinition<Model.NominationProcess>>();
			if (filter.Year.HasValue)
			{
					queries.Add(builder.Eq("Year", filter.Year.Value));
			}
			if (filter.NominationStartOn.HasValue)
			{
					queries.Add(builder.Eq("NominationStartOn", new BsonDateTime(filter.NominationStartOn.Value)));
			}
			if (!filter.NominationStartDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NominationStartDate, "i");
					queries.Add(builder.Regex("NominationStartDate", regex));
			}
			if (filter.NominationEndOn.HasValue)
			{
					queries.Add(builder.Eq("NominationEndOn", new BsonDateTime(filter.NominationEndOn.Value)));
			}
			if (!filter.NominationEndDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NominationEndDate, "i");
					queries.Add(builder.Regex("NominationEndDate", regex));
			}
			if (filter.ApplicationStartOn.HasValue)
			{
					queries.Add(builder.Eq("ApplicationStartOn", new BsonDateTime(filter.ApplicationStartOn.Value)));
			}
			if (!filter.ApplicationStartDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ApplicationStartDate, "i");
					queries.Add(builder.Regex("ApplicationStartDate", regex));
			}
			if (filter.ApplicationEndOn.HasValue)
			{
					queries.Add(builder.Eq("ApplicationEndOn", new BsonDateTime(filter.ApplicationEndOn.Value)));
			}
			if (!filter.ApplicationEndDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ApplicationEndDate, "i");
					queries.Add(builder.Regex("ApplicationEndDate", regex));
			}
			if (filter.SelectionPkgDueOn.HasValue)
			{
					queries.Add(builder.Eq("SelectionPkgDueOn", new BsonDateTime(filter.SelectionPkgDueOn.Value)));
			}
			if (!filter.SelectionPkgDueDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SelectionPkgDueDate, "i");
					queries.Add(builder.Regex("SelectionPkgDueDate", regex));
			}
			if (filter.SelectionMtgOn.HasValue)
			{
					queries.Add(builder.Eq("SelectionMtgOn", new BsonDateTime(filter.SelectionMtgOn.Value)));
			}
			if (!filter.SelectionMtgDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SelectionMtgDate, "i");
					queries.Add(builder.Regex("SelectionMtgDate", regex));
			}
			if (filter.InterviewPkgDueOn.HasValue)
			{
					queries.Add(builder.Eq("InterviewPkgDueOn", new BsonDateTime(filter.InterviewPkgDueOn.Value)));
			}
			if (!filter.InterviewPkgDueDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InterviewPkgDueDate, "i");
					queries.Add(builder.Regex("InterviewPkgDueDate", regex));
			}
			if (filter.InvitationsDueOn.HasValue)
			{
					queries.Add(builder.Eq("InvitationsDueOn", new BsonDateTime(filter.InvitationsDueOn.Value)));
			}
			if (!filter.InvitationsDueDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InvitationsDueDate, "i");
					queries.Add(builder.Regex("InvitationsDueDate", regex));
			}
			if (filter.InterviewOn.HasValue)
			{
					queries.Add(builder.Eq("InterviewOn", new BsonDateTime(filter.InterviewOn.Value)));
			}
			if (!filter.InterviewDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InterviewDate, "i");
					queries.Add(builder.Regex("InterviewDate", regex));
			}
			if (filter.DecisionMtgOn.HasValue)
			{
					queries.Add(builder.Eq("DecisionMtgOn", new BsonDateTime(filter.DecisionMtgOn.Value)));
			}
			if (!filter.DecisionMtgDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.DecisionMtgDate, "i");
					queries.Add(builder.Regex("DecisionMtgDate", regex));
			}
			if (filter.NotificationDueOn.HasValue)
			{
					queries.Add(builder.Eq("NotificationDueOn", new BsonDateTime(filter.NotificationDueOn.Value)));
			}
			if (!filter.NotificationDueDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NotificationDueDate, "i");
					queries.Add(builder.Regex("NotificationDueDate", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Nomination.NominationProcess(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Nomination.NominationProcess(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Nomination.NominationProcess GetNominationProcess(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new NominationProcessDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("NominationProcess not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveNominationProcess(CommonLayer.Data.Model.Nomination.NominationProcess value, string userSoid, string userName)
		{
			var nominationProcess = new Model.NominationProcess(value, userSoid, userName);
			var db = new NominationProcessDB();
			value.Soid = nominationProcess.Id.ToString();
			db.Save(nominationProcess, value.Soid);
			return nominationProcess.Id.ToString();
		}
	}
}
