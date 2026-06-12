using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Admin
{
	public partial class ReportDefinitionDB : DocumentList<Model.ReportDefinition>
	{
		public ReportDefinitionDB()
			: base(new Model.ReportDefinition())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Admin.ReportDefinition> Search(CommonLayer.Data.Filter.Admin.ReportDefinition filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.ReportDefinition>.Filter;
			var queries = new List<FilterDefinition<Model.ReportDefinition>>();
			if (!filter.Name.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Name, "i");
					queries.Add(builder.Regex("Name", regex));
			}
			if (!filter.Path.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Path, "i");
					queries.Add(builder.Regex("Path", regex));
			}
			if (filter.LastRunOn.HasValue)
			{
					queries.Add(builder.Eq("LastRunOn", new BsonDateTime(filter.LastRunOn.Value)));
			}
			if (filter.NextRunOn.HasValue)
			{
					queries.Add(builder.Eq("NextRunOn", new BsonDateTime(filter.NextRunOn.Value)));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Admin.ReportDefinition(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Admin.ReportDefinition(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Admin.ReportDefinition GetReportDefinition(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new ReportDefinitionDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("ReportDefinition not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveReportDefinition(CommonLayer.Data.Model.Admin.ReportDefinition value, string userSoid, string userName)
		{
			var reportDefinition = new Model.ReportDefinition(value, userSoid, userName);
			var db = new ReportDefinitionDB();
			value.Soid = reportDefinition.Id.ToString();
			db.Save(reportDefinition, value.Soid);
			return reportDefinition.Id.ToString();
		}
	}
}
