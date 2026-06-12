using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication
{
	public partial class BlogPostDB : DocumentList<Model.BlogPost>
	{
		public BlogPostDB()
			: base(new Model.BlogPost())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Communication.BlogPost> Search(CommonLayer.Data.Filter.Communication.BlogPost filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.BlogPost>.Filter;
			var queries = new List<FilterDefinition<Model.BlogPost>>();
			if (filter.Active.HasValue)
			{
					queries.Add(builder.Eq("Active", filter.Active.Value));
			}
			if (!filter.Author.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Author, "i");
					queries.Add(builder.Regex("Author", regex));
			}
			if (filter.PublishOn.HasValue)
			{
					queries.Add(builder.Eq("PublishOn", new BsonDateTime(filter.PublishOn.Value)));
			}
			if (!filter.Subject.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Subject, "i");
					queries.Add(builder.Regex("Subject", regex));
			}
			if (!filter.Synopsis.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Synopsis, "i");
					queries.Add(builder.Regex("Synopsis", regex));
			}
			if (!filter.Body.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Body, "i");
					queries.Add(builder.Regex("Body", regex));
			}
			if (!filter.Category.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Category, "i");
					queries.Add(builder.Regex("Category", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Communication.BlogPost(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Communication.BlogPost(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Communication.BlogPost GetBlogPost(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new BlogPostDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("BlogPost not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveBlogPost(CommonLayer.Data.Model.Communication.BlogPost value, string userSoid, string userName)
		{
			var blogPost = new Model.BlogPost(value, userSoid, userName);
			var db = new BlogPostDB();
			value.Soid = blogPost.Id.ToString();
			db.Save(blogPost, value.Soid);
			return blogPost.Id.ToString();
		}
	}
}
