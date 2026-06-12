using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Analytics
{
	public partial class AccountLoginDB : DocumentList<Model.AccountLogin>
	{
		public AccountLoginDB()
			: base(new Model.AccountLogin())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Analytics.AccountLogin> Search(CommonLayer.Data.Filter.Analytics.AccountLogin filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.AccountLogin>.Filter;
			var queries = new List<FilterDefinition<Model.AccountLogin>>();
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
			if (filter.LoggedInOn.HasValue)
			{
					queries.Add(builder.Eq("LoggedInOn", new BsonDateTime(filter.LoggedInOn.Value)));
			}
			if (!filter.Browser.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Browser, "i");
					queries.Add(builder.Regex("Browser", regex));
			}
			if (filter.LoggedOffOn.HasValue)
			{
					queries.Add(builder.Eq("LoggedOffOn", new BsonDateTime(filter.LoggedOffOn.Value)));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Analytics.AccountLogin(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Analytics.AccountLogin(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Analytics.AccountLogin GetAccountLogin(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new AccountLoginDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("AccountLogin not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveAccountLogin(CommonLayer.Data.Model.Analytics.AccountLogin value, string userSoid, string userName)
		{
			var accountLogin = new Model.AccountLogin(value, userSoid, userName);
			var db = new AccountLoginDB();
			value.Soid = accountLogin.Id.ToString();
			db.Save(accountLogin, value.Soid);
			return accountLogin.Id.ToString();
		}
	}
}
