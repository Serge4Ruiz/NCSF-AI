using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination
{
	public partial class SchoolDB : DocumentList<Model.School>
	{
		public SchoolDB()
			: base(new Model.School())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.School> Search(CommonLayer.Data.Filter.Nomination.School filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.School>.Filter;
			var queries = new List<FilterDefinition<Model.School>>();
			if (!filter.Name.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Name, "i");
					queries.Add(builder.Regex("Name", regex));
			}
			if (!filter.District.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.District, "i");
					queries.Add(builder.Regex("District", regex));
			}
			if (!filter.Contact.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Contact, "i");
					queries.Add(builder.Regex("Contact", regex));
			}
			if (filter.AccessCode.HasValue)
			{
					queries.Add(builder.Eq("AccessCode", filter.AccessCode.Value));
			}
			if (!filter.UserName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.UserName, "i");
					queries.Add(builder.Regex("UserName", regex));
			}
			if (!filter.Password.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Password, "i");
					queries.Add(builder.Regex("Password", regex));
			}
			if (filter.LineNumber.HasValue)
			{
					queries.Add(builder.Eq("LineNumber", filter.LineNumber.Value));
			}
			if (!filter.Notes.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Notes, "i");
					queries.Add(builder.Regex("Notes", regex));
			}
			if (filter.Active.HasValue)
			{
					queries.Add(builder.Eq("Active", filter.Active.Value));
			}
			if (filter.Verified.HasValue)
			{
					queries.Add(builder.Eq("Verified", filter.Verified.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Nomination.School(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Nomination.School(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Nomination.School GetSchool(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new SchoolDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("School not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveSchool(CommonLayer.Data.Model.Nomination.School value, string userSoid, string userName)
		{
			var school = new Model.School(value, userSoid, userName);
			var db = new SchoolDB();
			value.Soid = school.Id.ToString();
			db.Save(school, value.Soid);
			return school.Id.ToString();
		}
	}
}
