using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Analytics
{
	public partial class AccountUsageDB : DocumentList<Model.AccountUsage>
	{
		public AccountUsageDB()
			: base(new Model.AccountUsage())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Analytics.AccountUsage> Search(CommonLayer.Data.Filter.Analytics.AccountUsage filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.AccountUsage>.Filter;
			var queries = new List<FilterDefinition<Model.AccountUsage>>();
			if (!filter.MemberName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MemberName, "i");
					queries.Add(builder.Regex("MemberName", regex));
			}
			if (!filter.MemberSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MemberSoid, "i");
					queries.Add(builder.Regex("MemberSoid", regex));
			}
			if (filter.CalledOn.HasValue)
			{
					queries.Add(builder.Eq("CalledOn", new BsonDateTime(filter.CalledOn.Value)));
			}
			if (!filter.URL.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.URL, "i");
					queries.Add(builder.Regex("URL", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Analytics.AccountUsage(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Analytics.AccountUsage(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Analytics.AccountUsage GetAccountUsage(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new AccountUsageDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("AccountUsage not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveAccountUsage(CommonLayer.Data.Model.Analytics.AccountUsage value, string userSoid, string userName)
		{
			var accountUsage = new Model.AccountUsage(value, userSoid, userName);
			var db = new AccountUsageDB();
			value.Soid = accountUsage.Id.ToString();
			db.Save(accountUsage, value.Soid);
			return accountUsage.Id.ToString();
		}
	}
}
