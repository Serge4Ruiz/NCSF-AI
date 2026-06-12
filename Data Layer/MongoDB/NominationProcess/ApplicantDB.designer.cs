using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess
{
	public partial class ApplicantDB : DocumentList<Model.Applicant>
	{
		public ApplicantDB()
			: base(new Model.Applicant())
		{
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Applicant> Search(CommonLayer.Data.Filter.NominationProcess.Applicant filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Applicant>.Filter;
			var queries = new List<FilterDefinition<Model.Applicant>>();
			if (!filter.LetterSentOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.LetterSentOn, "i");
					queries.Add(builder.Regex("LetterSentOn", regex));
			}
			if (!filter.StartedOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.StartedOn, "i");
					queries.Add(builder.Regex("StartedOn", regex));
			}
			if (!filter.SubmittedOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SubmittedOn, "i");
					queries.Add(builder.Regex("SubmittedOn", regex));
			}
			if (!filter.CompletedOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.CompletedOn, "i");
					queries.Add(builder.Regex("CompletedOn", regex));
			}
			if (!filter.RejectedOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.RejectedOn, "i");
					queries.Add(builder.Regex("RejectedOn", regex));
			}
			if (!filter.ApprovedOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ApprovedOn, "i");
					queries.Add(builder.Regex("ApprovedOn", regex));
			}
			if (!filter.Status.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Status, "i");
					queries.Add(builder.Regex("Status", regex));
			}
			if (!filter.AgreedOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AgreedOn, "i");
					queries.Add(builder.Regex("AgreedOn", regex));
			}
			if (!filter.AgreedBy.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AgreedBy, "i");
					queries.Add(builder.Regex("AgreedBy", regex));
			}
			if (filter.HasIRSReturn.HasValue)
			{
					queries.Add(builder.Eq("HasIRSReturn", filter.HasIRSReturn.Value));
			}
			if (filter.HasSatAct.HasValue)
			{
					queries.Add(builder.Eq("HasSatAct", filter.HasSatAct.Value));
			}
			if (filter.HasTranscript.HasValue)
			{
					queries.Add(builder.Eq("HasTranscript", filter.HasTranscript.Value));
			}
			if (filter.HasStatement.HasValue)
			{
					queries.Add(builder.Eq("HasStatement", filter.HasStatement.Value));
			}
			if (filter.HasPicture.HasValue)
			{
					queries.Add(builder.Eq("HasPicture", filter.HasPicture.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.NominationProcess.Applicant(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.NominationProcess.Applicant(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.NominationProcess.Applicant GetApplicant(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new ApplicantDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("Applicant not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveApplicant(CommonLayer.Data.Model.NominationProcess.Applicant value, string userSoid, string userName)
		{
			var applicant = new Model.Applicant(value, userSoid, userName);
			var db = new ApplicantDB();
			value.Soid = applicant.Id.ToString();
			db.Save(applicant, value.Soid);
			return applicant.Id.ToString();
		}
	}
}
