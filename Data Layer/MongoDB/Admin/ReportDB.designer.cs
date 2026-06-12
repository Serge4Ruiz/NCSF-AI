using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Admin
{
	public partial class ReportDB : DocumentList<Model.Report>
	{
		public ReportDB()
			: base(new Model.Report())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Admin.Report> Search(CommonLayer.Data.Filter.Admin.Report filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Report>.Filter;
			var queries = new List<FilterDefinition<Model.Report>>();
			if (!filter.ReportType.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ReportType, "i");
					queries.Add(builder.Regex("ReportType", regex));
			}
			if (!filter.ReportSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ReportSoid, "i");
					queries.Add(builder.Regex("ReportSoid", regex));
			}
			if (!filter.OriginatorName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.OriginatorName, "i");
					queries.Add(builder.Regex("OriginatorName", regex));
			}
			if (!filter.OriginatorSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.OriginatorSoid, "i");
					queries.Add(builder.Regex("OriginatorSoid", regex));
			}
			if (!filter.ReportFullName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ReportFullName, "i");
					queries.Add(builder.Regex("ReportFullName", regex));
			}
			if (filter.RecordCount.HasValue)
			{
					queries.Add(builder.Eq("RecordCount", filter.RecordCount.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Admin.Report(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Admin.Report(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Admin.Report GetReport(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new ReportDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("Report not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveReport(CommonLayer.Data.Model.Admin.Report value, string userSoid, string userName)
		{
			var report = new Model.Report(value, userSoid, userName);
			var db = new ReportDB();
			value.Soid = report.Id.ToString();
			db.Save(report, value.Soid);
			return report.Id.ToString();
		}
	}
}
