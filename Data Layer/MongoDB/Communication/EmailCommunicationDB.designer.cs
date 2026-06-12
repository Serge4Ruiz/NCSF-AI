using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication
{
	public partial class EmailCommunicationDB : DocumentList<Model.EmailCommunication>
	{
		public EmailCommunicationDB()
			: base(new Model.EmailCommunication())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Communication.EmailCommunication> Search(CommonLayer.Data.Filter.Communication.EmailCommunication filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.EmailCommunication>.Filter;
			var queries = new List<FilterDefinition<Model.EmailCommunication>>();
			if (!filter.DocumentSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.DocumentSoid, "i");
					queries.Add(builder.Regex("DocumentSoid", regex));
			}
			if (!filter.Subject.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Subject, "i");
					queries.Add(builder.Regex("Subject", regex));
			}
			if (!filter.Body.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Body, "i");
					queries.Add(builder.Regex("Body", regex));
			}
			if (filter.EmailedOn.HasValue)
			{
					queries.Add(builder.Eq("EmailedOn", new BsonDateTime(filter.EmailedOn.Value)));
			}
			if (filter.MailedOn.HasValue)
			{
					queries.Add(builder.Eq("MailedOn", new BsonDateTime(filter.MailedOn.Value)));
			}
			if (filter.ResponseDueOn.HasValue)
			{
					queries.Add(builder.Eq("ResponseDueOn", new BsonDateTime(filter.ResponseDueOn.Value)));
			}
			if (!filter.Response.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Response, "i");
					queries.Add(builder.Regex("Response", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Communication.EmailCommunication(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Communication.EmailCommunication(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Communication.EmailCommunication GetEmailCommunication(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new EmailCommunicationDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("EmailCommunication not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveEmailCommunication(CommonLayer.Data.Model.Communication.EmailCommunication value, string userSoid, string userName)
		{
			var emailCommunication = new Model.EmailCommunication(value, userSoid, userName);
			var db = new EmailCommunicationDB();
			value.Soid = emailCommunication.Id.ToString();
			db.Save(emailCommunication, value.Soid);
			return emailCommunication.Id.ToString();
		}
	}
}
