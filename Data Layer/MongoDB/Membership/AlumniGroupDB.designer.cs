using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership
{
	public partial class AlumniGroupDB : DocumentList<Model.AlumniGroup>
	{
		public AlumniGroupDB()
			: base(new Model.AlumniGroup())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Membership.AlumniGroup> Search(CommonLayer.Data.Filter.Membership.AlumniGroup filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.AlumniGroup>.Filter;
			var queries = new List<FilterDefinition<Model.AlumniGroup>>();
			if (filter.Year.HasValue)
			{
					queries.Add(builder.Eq("Year", filter.Year.Value));
			}
			if (filter.Order.HasValue)
			{
					queries.Add(builder.Eq("Order", filter.Order.Value));
			}
			if (!filter.GroupName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.GroupName, "i");
					queries.Add(builder.Regex("GroupName", regex));
			}
			if (filter.CheckCount.HasValue)
			{
					queries.Add(builder.Eq("CheckCount", filter.CheckCount.Value));
			}
			if (filter.CheckAmount.HasValue)
			{
					queries.Add(builder.Eq("CheckAmount", filter.CheckAmount.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Membership.AlumniGroup(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Membership.AlumniGroup(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Membership.AlumniGroup GetAlumniGroup(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new AlumniGroupDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("AlumniGroup not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveAlumniGroup(CommonLayer.Data.Model.Membership.AlumniGroup value, string userSoid, string userName)
		{
			var alumniGroup = new Model.AlumniGroup(value, userSoid, userName);
			var db = new AlumniGroupDB();
			value.Soid = alumniGroup.Id.ToString();
			db.Save(alumniGroup, value.Soid);
			return alumniGroup.Id.ToString();
		}
	}
}
