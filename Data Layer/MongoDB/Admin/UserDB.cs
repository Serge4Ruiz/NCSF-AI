using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Admin
{
	public partial class UserDB
	{
		public CommonLayer.Data.Model.Admin.User Login(CommonLayer.Data.API.Admin.Credentials credentials)
		{
			var collection = GetCollection();
			var builder = Builders<Model.User>.Filter;
			var queries = new List<FilterDefinition<Model.User>>();
			if (!credentials.Username.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(credentials.Username, "i");
				queries.Add(builder.Regex("UserName", regex));
			}
			if (!credentials.Password.IsNullOrEmpty())
			{
				queries.Add(builder.Eq("Password", credentials.Password));
			}
			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query);
				if (result.CountDocuments() == 0)
					throw new Exception("User not found");
				if (result.CountDocuments() > 1)
					throw new Exception("Ambiguous credentials");
				return result.First().ToModel();
			}
			else
			{
				throw new Exception("Invalid credentials");
			}
		}

		public IEnumerable<CommonLayer.Data.API.Admin.User> FindDuplicateUsernames(string username)
		{
			var collection = GetCollection();
			var builder = Builders<Model.User>.Filter;
			var queries = new List<FilterDefinition<Model.User>>();
			if (!username.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(username, "i");
				queries.Add(builder.Regex("UserName", regex));
			}
			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query);
				foreach (var user in result.ToList())
					yield return new CommonLayer.Data.API.Admin.User(user.ToModel());
			}
			else
			{
				throw new Exception("Not found");
			}
		}
	}
}
