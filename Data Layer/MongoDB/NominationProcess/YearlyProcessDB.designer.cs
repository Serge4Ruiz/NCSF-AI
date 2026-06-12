using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess
{
	public partial class YearlyProcessDB : DocumentList<Model.YearlyProcess>
	{
		public YearlyProcessDB()
			: base(new Model.YearlyProcess())
		{
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.YearlyProcess> Search(CommonLayer.Data.Filter.NominationProcess.YearlyProcess filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.YearlyProcess>.Filter;
			var queries = new List<FilterDefinition<Model.YearlyProcess>>();
			if (filter.Year.HasValue)
			{
					queries.Add(builder.Eq("Year", filter.Year.Value));
			}
			if (!filter.NominationStartDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NominationStartDate, "i");
					queries.Add(builder.Regex("NominationStartDate", regex));
			}
			if (!filter.NominationEndDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NominationEndDate, "i");
					queries.Add(builder.Regex("NominationEndDate", regex));
			}
			if (!filter.ApplicationStartDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ApplicationStartDate, "i");
					queries.Add(builder.Regex("ApplicationStartDate", regex));
			}
			if (!filter.ApplicationEndDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ApplicationEndDate, "i");
					queries.Add(builder.Regex("ApplicationEndDate", regex));
			}
			if (!filter.SelectionPkgDueDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SelectionPkgDueDate, "i");
					queries.Add(builder.Regex("SelectionPkgDueDate", regex));
			}
			if (!filter.SelectionMtgDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SelectionMtgDate, "i");
					queries.Add(builder.Regex("SelectionMtgDate", regex));
			}
			if (!filter.InterviewPkgDueDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InterviewPkgDueDate, "i");
					queries.Add(builder.Regex("InterviewPkgDueDate", regex));
			}
			if (!filter.InvitationsDueDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InvitationsDueDate, "i");
					queries.Add(builder.Regex("InvitationsDueDate", regex));
			}
			if (!filter.InterviewDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InterviewDate, "i");
					queries.Add(builder.Regex("InterviewDate", regex));
			}
			if (!filter.DecisionMtgDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.DecisionMtgDate, "i");
					queries.Add(builder.Regex("DecisionMtgDate", regex));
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
					yield return new CommonLayer.Data.API.NominationProcess.YearlyProcess(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.NominationProcess.YearlyProcess(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.NominationProcess.YearlyProcess GetYearlyProcess(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new YearlyProcessDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("YearlyProcess not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveYearlyProcess(CommonLayer.Data.Model.NominationProcess.YearlyProcess value, string userSoid, string userName)
		{
			var yearlyProcess = new Model.YearlyProcess(value, userSoid, userName);
			var db = new YearlyProcessDB();
			value.Soid = yearlyProcess.Id.ToString();
			db.Save(yearlyProcess, value.Soid);
			return yearlyProcess.Id.ToString();
		}
	}
}
