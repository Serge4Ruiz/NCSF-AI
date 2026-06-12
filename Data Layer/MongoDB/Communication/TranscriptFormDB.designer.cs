using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication
{
	public partial class TranscriptFormDB : DocumentList<Model.TranscriptForm>
	{
		public TranscriptFormDB()
			: base(new Model.TranscriptForm())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Communication.TranscriptForm> Search(CommonLayer.Data.Filter.Communication.TranscriptForm filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.TranscriptForm>.Filter;
			var queries = new List<FilterDefinition<Model.TranscriptForm>>();
			if (!filter.DocumentSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.DocumentSoid, "i");
					queries.Add(builder.Regex("DocumentSoid", regex));
			}
			if (!filter.MemberSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MemberSoid, "i");
					queries.Add(builder.Regex("MemberSoid", regex));
			}
			if (!filter.MemberName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MemberName, "i");
					queries.Add(builder.Regex("MemberName", regex));
			}
			if (filter.GPA.HasValue)
			{
					queries.Add(builder.Eq("GPA", filter.GPA.Value));
			}
			if (filter.SentOn.HasValue)
			{
					queries.Add(builder.Eq("SentOn", new BsonDateTime(filter.SentOn.Value)));
			}
			if (!filter.Notes.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Notes, "i");
					queries.Add(builder.Regex("Notes", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Communication.TranscriptForm(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Communication.TranscriptForm(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Communication.TranscriptForm GetTranscriptForm(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new TranscriptFormDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("TranscriptForm not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveTranscriptForm(CommonLayer.Data.Model.Communication.TranscriptForm value, string userSoid, string userName)
		{
			var transcriptForm = new Model.TranscriptForm(value, userSoid, userName);
			var db = new TranscriptFormDB();
			value.Soid = transcriptForm.Id.ToString();
			db.Save(transcriptForm, value.Soid);
			return transcriptForm.Id.ToString();
		}
	}
}
