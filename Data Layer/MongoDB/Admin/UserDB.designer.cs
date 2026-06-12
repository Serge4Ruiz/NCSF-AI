using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Admin
{
	public partial class UserDB : DocumentList<Model.User>
	{
		public UserDB()
			: base(new Model.User())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Admin.User> Search(CommonLayer.Data.Filter.Admin.User filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.User>.Filter;
			var queries = new List<FilterDefinition<Model.User>>();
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
			if (!filter.ScreenName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ScreenName, "i");
					queries.Add(builder.Regex("ScreenName", regex));
			}
			if (!filter.EmailAddress.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.EmailAddress, "i");
					queries.Add(builder.Regex("EmailAddress", regex));
			}
			if (filter.ExpiresOn.HasValue)
			{
					queries.Add(builder.Eq("ExpiresOn", new BsonDateTime(filter.ExpiresOn.Value)));
			}
			if (!filter.Role.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Role, "i");
					queries.Add(builder.Regex("Role", regex));
			}
			if (filter.Reference.HasValue)
			{
					queries.Add(builder.Eq("Reference", filter.Reference.Value));
			}
			if (filter.IsNew.HasValue)
			{
					queries.Add(builder.Eq("IsNew", filter.IsNew.Value));
			}
			if (filter.Reset.HasValue)
			{
					queries.Add(builder.Eq("Reset", filter.Reset.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Admin.User(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Admin.User(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Admin.User GetUser(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new UserDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("User not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveUser(CommonLayer.Data.Model.Admin.User value, string userSoid, string userName)
		{
			var user = new Model.User(value, userSoid, userName);
			var db = new UserDB();
			value.Soid = user.Id.ToString();
			db.Save(user, value.Soid);
			return user.Id.ToString();
		}
	}
}
