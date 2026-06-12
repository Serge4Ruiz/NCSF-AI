using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication
{
	public partial class EmailSentDB : DocumentList<Model.EmailSent>
	{
		public EmailSentDB()
			: base(new Model.EmailSent())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Communication.EmailSent> Search(CommonLayer.Data.Filter.Communication.EmailSent filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.EmailSent>.Filter;
			var queries = new List<FilterDefinition<Model.EmailSent>>();
			if (!filter.To.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.To, "i");
					queries.Add(builder.Regex("To", regex));
			}
			if (!filter.From.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.From, "i");
					queries.Add(builder.Regex("From", regex));
			}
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
			if (filter.SentOn.HasValue)
			{
					queries.Add(builder.Eq("SentOn", new BsonDateTime(filter.SentOn.Value)));
			}
			if (filter.Sent.HasValue)
			{
					queries.Add(builder.Eq("Sent", filter.Sent.Value));
			}
			if (!filter.Receipt.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Receipt, "i");
					queries.Add(builder.Regex("Receipt", regex));
			}
			if (!filter.Error.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Error, "i");
					queries.Add(builder.Regex("Error", regex));
			}
			if (filter.Handled.HasValue)
			{
					queries.Add(builder.Eq("Handled", filter.Handled.Value));
			}
			if (filter.RelatedSoid.HasValue)
			{
					queries.Add(builder.Eq("RelatedSoid", filter.RelatedSoid.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Communication.EmailSent(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Communication.EmailSent(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Communication.EmailSent GetEmailSent(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new EmailSentDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("EmailSent not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveEmailSent(CommonLayer.Data.Model.Communication.EmailSent value, string userSoid, string userName)
		{
			var emailSent = new Model.EmailSent(value, userSoid, userName);
			var db = new EmailSentDB();
			value.Soid = emailSent.Id.ToString();
			db.Save(emailSent, value.Soid);
			return emailSent.Id.ToString();
		}
	}
}
