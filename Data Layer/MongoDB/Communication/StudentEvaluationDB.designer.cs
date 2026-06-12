using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication
{
	public partial class StudentEvaluationDB : DocumentList<Model.StudentEvaluation>
	{
		public StudentEvaluationDB()
			: base(new Model.StudentEvaluation())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Communication.StudentEvaluation> Search(CommonLayer.Data.Filter.Communication.StudentEvaluation filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.StudentEvaluation>.Filter;
			var queries = new List<FilterDefinition<Model.StudentEvaluation>>();
			if (!filter.DocumentSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.DocumentSoid, "i");
					queries.Add(builder.Regex("DocumentSoid", regex));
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
			if (filter.Communication.HasValue)
			{
					queries.Add(builder.Eq("Communication", filter.Communication.Value));
			}
			if (!filter.CommunicationNotes.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.CommunicationNotes, "i");
					queries.Add(builder.Regex("CommunicationNotes", regex));
			}
			if (filter.Achievements.HasValue)
			{
					queries.Add(builder.Eq("Achievements", filter.Achievements.Value));
			}
			if (!filter.AchievementsNotes.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AchievementsNotes, "i");
					queries.Add(builder.Regex("AchievementsNotes", regex));
			}
			if (!filter.LeadershipRoles.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.LeadershipRoles, "i");
					queries.Add(builder.Regex("LeadershipRoles", regex));
			}
			if (!filter.WorkRoles.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.WorkRoles, "i");
					queries.Add(builder.Regex("WorkRoles", regex));
			}
			if (!filter.Renewal.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Renewal, "i");
					queries.Add(builder.Regex("Renewal", regex));
			}
			if (!filter.RenewalNote.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.RenewalNote, "i");
					queries.Add(builder.Regex("RenewalNote", regex));
			}
			if (filter.NextYearAdvisor.HasValue)
			{
					queries.Add(builder.Eq("NextYearAdvisor", filter.NextYearAdvisor.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Communication.StudentEvaluation(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Communication.StudentEvaluation(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Communication.StudentEvaluation GetStudentEvaluation(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new StudentEvaluationDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("StudentEvaluation not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveStudentEvaluation(CommonLayer.Data.Model.Communication.StudentEvaluation value, string userSoid, string userName)
		{
			var studentEvaluation = new Model.StudentEvaluation(value, userSoid, userName);
			var db = new StudentEvaluationDB();
			value.Soid = studentEvaluation.Id.ToString();
			db.Save(studentEvaluation, value.Soid);
			return studentEvaluation.Id.ToString();
		}
	}
}
