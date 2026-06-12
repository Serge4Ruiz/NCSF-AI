using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination
{
	public partial class ApplicationFieldDB : DocumentList<Model.ApplicationField>
	{
		public ApplicationFieldDB()
			: base(new Model.ApplicationField())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.ApplicationField> Search(CommonLayer.Data.Filter.Nomination.ApplicationField filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.ApplicationField>.Filter;
			var queries = new List<FilterDefinition<Model.ApplicationField>>();
			if (!filter.Section.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Section, "i");
					queries.Add(builder.Regex("Section", regex));
			}
			if (filter.Order.HasValue)
			{
					queries.Add(builder.Eq("Order", filter.Order.Value));
			}
			if (!filter.Name.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Name, "i");
					queries.Add(builder.Regex("Name", regex));
			}
			if (!filter.DataType.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.DataType, "i");
					queries.Add(builder.Regex("DataType", regex));
			}
			if (filter.Size.HasValue)
			{
					queries.Add(builder.Eq("Size", filter.Size.Value));
			}
			if (filter.Width.HasValue)
			{
					queries.Add(builder.Eq("Width", filter.Width.Value));
			}
			if (filter.AllowNull.HasValue)
			{
					queries.Add(builder.Eq("AllowNull", filter.AllowNull.Value));
			}
			if (filter.Mandatory.HasValue)
			{
					queries.Add(builder.Eq("Mandatory", filter.Mandatory.Value));
			}
			if (!filter.Label.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Label, "i");
					queries.Add(builder.Regex("Label", regex));
			}
			if (!filter.InputType.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.InputType, "i");
					queries.Add(builder.Regex("InputType", regex));
			}
			if (!filter.Parameters.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Parameters, "i");
					queries.Add(builder.Regex("Parameters", regex));
			}
			if (filter.ConditionalOn.HasValue)
			{
					queries.Add(builder.Eq("ConditionalOn", filter.ConditionalOn.Value));
			}
			if (filter.Visible.HasValue)
			{
					queries.Add(builder.Eq("Visible", filter.Visible.Value));
			}
			if (filter.Admin.HasValue)
			{
					queries.Add(builder.Eq("Admin", filter.Admin.Value));
			}
			if (!filter.Category1.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Category1, "i");
					queries.Add(builder.Regex("Category1", regex));
			}
			if (!filter.Category2.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Category2, "i");
					queries.Add(builder.Regex("Category2", regex));
			}
			if (!filter.StudentInfo.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.StudentInfo, "i");
					queries.Add(builder.Regex("StudentInfo", regex));
			}
			if (!filter.Validation.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Validation, "i");
					queries.Add(builder.Regex("Validation", regex));
			}
			if (!filter.Instructions.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Instructions, "i");
					queries.Add(builder.Regex("Instructions", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Nomination.ApplicationField(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Nomination.ApplicationField(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Nomination.ApplicationField GetApplicationField(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new ApplicationFieldDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("ApplicationField not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveApplicationField(CommonLayer.Data.Model.Nomination.ApplicationField value, string userSoid, string userName)
		{
			var applicationField = new Model.ApplicationField(value, userSoid, userName);
			var db = new ApplicationFieldDB();
			value.Soid = applicationField.Id.ToString();
			db.Save(applicationField, value.Soid);
			return applicationField.Id.ToString();
		}
	}
}
