using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership
{
	public partial class UniversityDB : DocumentList<Model.University>
	{
		public UniversityDB()
			: base(new Model.University())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Membership.University> Search(CommonLayer.Data.Filter.Membership.University filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.University>.Filter;
			var queries = new List<FilterDefinition<Model.University>>();
			if (!filter.Name.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Name, "i");
					queries.Add(builder.Regex("Name", regex));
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
			if (!filter.AddrState.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrState, "i");
					queries.Add(builder.Regex("AddrState", regex));
			}
			if (!filter.AddrZipCode.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrZipCode, "i");
					queries.Add(builder.Regex("AddrZipCode", regex));
			}
			if (filter.Students.HasValue)
			{
					queries.Add(builder.Eq("Students", filter.Students.Value));
			}
			if (filter.Advisors.HasValue)
			{
					queries.Add(builder.Eq("Advisors", filter.Advisors.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Membership.University(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Membership.University(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Membership.University GetUniversity(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new UniversityDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("University not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveUniversity(CommonLayer.Data.Model.Membership.University value, string userSoid, string userName)
		{
			var university = new Model.University(value, userSoid, userName);
			var db = new UniversityDB();
			value.Soid = university.Id.ToString();
			db.Save(university, value.Soid);
			return university.Id.ToString();
		}
	}
}
