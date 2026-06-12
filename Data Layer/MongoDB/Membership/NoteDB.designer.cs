using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership
{
	public partial class NoteDB : DocumentList<Model.Note>
	{
		public NoteDB()
			: base(new Model.Note())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Membership.Note> Search(CommonLayer.Data.Filter.Membership.Note filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Note>.Filter;
			var queries = new List<FilterDefinition<Model.Note>>();
			if (!filter.StudentSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.StudentSoid, "i");
					queries.Add(builder.Regex("StudentSoid", regex));
			}
			if (!filter.StudentName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.StudentName, "i");
					queries.Add(builder.Regex("StudentName", regex));
			}
			if (!filter.AdvisorSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AdvisorSoid, "i");
					queries.Add(builder.Regex("AdvisorSoid", regex));
			}
			if (!filter.AdvisorName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AdvisorName, "i");
					queries.Add(builder.Regex("AdvisorName", regex));
			}
			if (!filter.Content.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Content, "i");
					queries.Add(builder.Regex("Content", regex));
			}
			if (filter.Reviewed.HasValue)
			{
					queries.Add(builder.Eq("Reviewed", filter.Reviewed.Value));
			}
			if (!filter.ReviewedBy.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ReviewedBy, "i");
					queries.Add(builder.Regex("ReviewedBy", regex));
			}
			if (filter.ReviewedOn.HasValue)
			{
					queries.Add(builder.Eq("ReviewedOn", new BsonDateTime(filter.ReviewedOn.Value)));
			}
			if (!filter.Comments.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Comments, "i");
					queries.Add(builder.Regex("Comments", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Membership.Note(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Membership.Note(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Membership.Note GetNote(string soid)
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

		public string SaveNote(CommonLayer.Data.Model.Membership.Note value, string userSoid, string userName)
		{
			var note = new Model.Note(value, userSoid, userName);
			var db = new NoteDB();
			value.Soid = note.Id.ToString();
			db.Save(note, value.Soid);
			return note.Id.ToString();
		}
	}
}
