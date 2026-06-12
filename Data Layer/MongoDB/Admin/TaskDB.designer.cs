using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Admin
{
	public partial class TaskDB : DocumentList<Model.Task>
	{
		public TaskDB()
			: base(new Model.Task())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Admin.Task> Search(CommonLayer.Data.Filter.Admin.Task filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Task>.Filter;
			var queries = new List<FilterDefinition<Model.Task>>();
			if (!filter.OriginatorSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.OriginatorSoid, "i");
					queries.Add(builder.Regex("OriginatorSoid", regex));
			}
			if (!filter.OriginatorName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.OriginatorName, "i");
					queries.Add(builder.Regex("OriginatorName", regex));
			}
			if (!filter.AssigneeSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AssigneeSoid, "i");
					queries.Add(builder.Regex("AssigneeSoid", regex));
			}
			if (!filter.AssigneeName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AssigneeName, "i");
					queries.Add(builder.Regex("AssigneeName", regex));
			}
			if (!filter.Status.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Status, "i");
					queries.Add(builder.Regex("Status", regex));
			}
			if (filter.Priority.HasValue)
			{
					queries.Add(builder.Eq("Priority", filter.Priority.Value));
			}
			if (filter.UpdatedOn.HasValue)
			{
					queries.Add(builder.Eq("UpdatedOn", new BsonDateTime(filter.UpdatedOn.Value)));
			}
			if (filter.DueOn.HasValue)
			{
					queries.Add(builder.Eq("DueOn", new BsonDateTime(filter.DueOn.Value)));
			}
			if (!filter.Category.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Category, "i");
					queries.Add(builder.Regex("Category", regex));
			}
			if (!filter.Tags.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Tags, "i");
					queries.Add(builder.Regex("Tags", regex));
			}
			if (!filter.Subject.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Subject, "i");
					queries.Add(builder.Regex("Subject", regex));
			}
			if (!filter.Description.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Description, "i");
					queries.Add(builder.Regex("Description", regex));
			}
			if (!filter.Resolution.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Resolution, "i");
					queries.Add(builder.Regex("Resolution", regex));
			}
			if (!filter.VersionFound.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.VersionFound, "i");
					queries.Add(builder.Regex("VersionFound", regex));
			}
			if (!filter.VersionFixed.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.VersionFixed, "i");
					queries.Add(builder.Regex("VersionFixed", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Admin.Task(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Admin.Task(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Admin.Task GetTask(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new TaskDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("Task not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveTask(CommonLayer.Data.Model.Admin.Task value, string userSoid, string userName)
		{
			var task = new Model.Task(value, userSoid, userName);
			var db = new TaskDB();
			value.Soid = task.Id.ToString();
			db.Save(task, value.Soid);
			return task.Id.ToString();
		}
	}
}
