using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership
{
	public partial class MemberReportDB : DocumentList<Model.MemberReport>
	{
		public MemberReportDB()
			: base(new Model.MemberReport())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberReport> Search(CommonLayer.Data.Filter.Membership.MemberReport filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.MemberReport>.Filter;
			var queries = new List<FilterDefinition<Model.MemberReport>>();
			if (!filter.Name.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Name, "i");
					queries.Add(builder.Regex("Name", regex));
			}
			if (!filter.Description.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Description, "i");
					queries.Add(builder.Regex("Description", regex));
			}
			if (!filter.Definition.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Definition, "i");
					queries.Add(builder.Regex("Definition", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Membership.MemberReport(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Membership.MemberReport(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Membership.MemberReport GetMemberReport(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new MemberReportDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("MemberReport not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveMemberReport(CommonLayer.Data.Model.Membership.MemberReport value, string userSoid, string userName)
		{
			var memberReport = new Model.MemberReport(value, userSoid, userName);
			var db = new MemberReportDB();
			value.Soid = memberReport.Id.ToString();
			db.Save(memberReport, value.Soid);
			return memberReport.Id.ToString();
		}
	}
}
