using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication
{
	public partial class AdvisorEvaluationDB : DocumentList<Model.AdvisorEvaluation>
	{
		public AdvisorEvaluationDB()
			: base(new Model.AdvisorEvaluation())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Communication.AdvisorEvaluation> Search(CommonLayer.Data.Filter.Communication.AdvisorEvaluation filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.AdvisorEvaluation>.Filter;
			var queries = new List<FilterDefinition<Model.AdvisorEvaluation>>();
			if (!filter.DocumentSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.DocumentSoid, "i");
					queries.Add(builder.Regex("DocumentSoid", regex));
			}
			if (!filter.StudentSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.StudentSoid, "i");
					queries.Add(builder.Regex("StudentSoid", regex));
			}
			if (!filter.StudentName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.StudentName, "i");
					queries.Add(builder.Regex("StudentName", regex));
			}
			if (!filter.AdvisorSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AdvisorSoid, "i");
					queries.Add(builder.Regex("AdvisorSoid", regex));
			}
			if (!filter.AdvisorName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AdvisorName, "i");
					queries.Add(builder.Regex("AdvisorName", regex));
			}
			if (filter.Q1A.HasValue)
			{
					queries.Add(builder.Eq("Q1A", filter.Q1A.Value));
			}
			if (filter.Q1B.HasValue)
			{
					queries.Add(builder.Eq("Q1B", filter.Q1B.Value));
			}
			if (filter.Q1C.HasValue)
			{
					queries.Add(builder.Eq("Q1C", filter.Q1C.Value));
			}
			if (filter.Q1D.HasValue)
			{
					queries.Add(builder.Eq("Q1D", filter.Q1D.Value));
			}
			if (filter.Q1E.HasValue)
			{
					queries.Add(builder.Eq("Q1E", filter.Q1E.Value));
			}
			if (filter.Q1F.HasValue)
			{
					queries.Add(builder.Eq("Q1F", filter.Q1F.Value));
			}
			if (filter.Q2.HasValue)
			{
					queries.Add(builder.Eq("Q2", filter.Q2.Value));
			}
			if (filter.Q3.HasValue)
			{
					queries.Add(builder.Eq("Q3", filter.Q3.Value));
			}
			if (!filter.Q3Note.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Q3Note, "i");
					queries.Add(builder.Regex("Q3Note", regex));
			}
			if (filter.Q4.HasValue)
			{
					queries.Add(builder.Eq("Q4", filter.Q4.Value));
			}
			if (!filter.Q4Note.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Q4Note, "i");
					queries.Add(builder.Regex("Q4Note", regex));
			}
			if (filter.Q5.HasValue)
			{
					queries.Add(builder.Eq("Q5", filter.Q5.Value));
			}
			if (!filter.Comments.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Comments, "i");
					queries.Add(builder.Regex("Comments", regex));
			}
			if (!filter.Notes.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Notes, "i");
					queries.Add(builder.Regex("Notes", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Communication.AdvisorEvaluation(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Communication.AdvisorEvaluation(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Communication.AdvisorEvaluation GetAdvisorEvaluation(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new AdvisorEvaluationDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("AdvisorEvaluation not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveAdvisorEvaluation(CommonLayer.Data.Model.Communication.AdvisorEvaluation value, string userSoid, string userName)
		{
			var advisorEvaluation = new Model.AdvisorEvaluation(value, userSoid, userName);
			var db = new AdvisorEvaluationDB();
			value.Soid = advisorEvaluation.Id.ToString();
			db.Save(advisorEvaluation, value.Soid);
			return advisorEvaluation.Id.ToString();
		}
	}
}
