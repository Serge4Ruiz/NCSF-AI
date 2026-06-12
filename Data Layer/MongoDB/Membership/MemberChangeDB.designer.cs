using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership
{
	public partial class MemberChangeDB : DocumentList<Model.MemberChange>
	{
		public MemberChangeDB()
			: base(new Model.MemberChange())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberChange> Search(CommonLayer.Data.Filter.Membership.MemberChange filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.MemberChange>.Filter;
			var queries = new List<FilterDefinition<Model.MemberChange>>();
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
			if (!filter.ObjectName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ObjectName, "i");
					queries.Add(builder.Regex("ObjectName", regex));
			}
			if (!filter.RecordSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.RecordSoid, "i");
					queries.Add(builder.Regex("RecordSoid", regex));
			}
			if (!filter.FieldName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.FieldName, "i");
					queries.Add(builder.Regex("FieldName", regex));
			}
			if (!filter.OldValue.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.OldValue, "i");
					queries.Add(builder.Regex("OldValue", regex));
			}
			if (!filter.NewValue.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NewValue, "i");
					queries.Add(builder.Regex("NewValue", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Membership.MemberChange(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Membership.MemberChange(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Membership.MemberChange GetMemberChange(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new MemberChangeDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("MemberChange not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveMemberChange(CommonLayer.Data.Model.Membership.MemberChange value, string userSoid, string userName)
		{
			var memberChange = new Model.MemberChange(value, userSoid, userName);
			var db = new MemberChangeDB();
			value.Soid = memberChange.Id.ToString();
			db.Save(memberChange, value.Soid);
			return memberChange.Id.ToString();
		}
	}
}
