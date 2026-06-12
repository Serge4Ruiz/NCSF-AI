using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication
{
	public partial class NoteDB : DocumentList<Model.Note>
	{
		public NoteDB()
			: base(new Model.Note())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Communication.Note> Search(CommonLayer.Data.Filter.Communication.Note filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Note>.Filter;
			var queries = new List<FilterDefinition<Model.Note>>();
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
			if (!filter.AccountSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AccountSoid, "i");
					queries.Add(builder.Regex("AccountSoid", regex));
			}
			if (filter.TakenOn.HasValue)
			{
					queries.Add(builder.Eq("TakenOn", new BsonDateTime(filter.TakenOn.Value)));
			}
			if (!filter.Content.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Content, "i");
					queries.Add(builder.Regex("Content", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Communication.Note(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Communication.Note(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Communication.Note GetNote(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new NoteDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("Note not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveNote(CommonLayer.Data.Model.Communication.Note value, string userSoid, string userName)
		{
			var note = new Model.Note(value, userSoid, userName);
			var db = new NoteDB();
			value.Soid = note.Id.ToString();
			db.Save(note, value.Soid);
			return note.Id.ToString();
		}
	}
}
