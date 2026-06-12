using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership
{
	public partial class MemberCacheDB : DocumentList<Model.MemberCache>
	{
		public MemberCacheDB()
			: base(new Model.MemberCache())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberCache> Search(CommonLayer.Data.Filter.Membership.MemberCache filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.MemberCache>.Filter;
			var queries = new List<FilterDefinition<Model.MemberCache>>();
			if (!filter.Type.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Type, "i");
					queries.Add(builder.Regex("Type", regex));
			}
			if (!filter.NameFull.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NameFull, "i");
					queries.Add(builder.Regex("NameFull", regex));
			}
			if (!filter.AdvisorName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AdvisorName, "i");
					queries.Add(builder.Regex("AdvisorName", regex));
			}
			if (!filter.Foundation.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Foundation, "i");
					queries.Add(builder.Regex("Foundation", regex));
			}
			if (!filter.BanquetAreaName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.BanquetAreaName, "i");
					queries.Add(builder.Regex("BanquetAreaName", regex));
			}
			if (!filter.University.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.University, "i");
					queries.Add(builder.Regex("University", regex));
			}
			if (!filter.YearInCollege.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.YearInCollege, "i");
					queries.Add(builder.Regex("YearInCollege", regex));
			}
			if (filter.AwardedOn.HasValue)
			{
					queries.Add(builder.Eq("AwardedOn", new BsonDateTime(filter.AwardedOn.Value)));
			}
			if (filter.IsCandidate.HasValue)
			{
					queries.Add(builder.Eq("IsCandidate", filter.IsCandidate.Value));
			}
			if (filter.IsStudent.HasValue)
			{
					queries.Add(builder.Eq("IsStudent", filter.IsStudent.Value));
			}
			if (filter.IsGraduated.HasValue)
			{
					queries.Add(builder.Eq("IsGraduated", filter.IsGraduated.Value));
			}
			if (filter.IsAdvisor.HasValue)
			{
					queries.Add(builder.Eq("IsAdvisor", filter.IsAdvisor.Value));
			}
			if (filter.IsTrustee.HasValue)
			{
					queries.Add(builder.Eq("IsTrustee", filter.IsTrustee.Value));
			}
			if (filter.IsDonor.HasValue)
			{
					queries.Add(builder.Eq("IsDonor", filter.IsDonor.Value));
			}
			if (filter.IsStaff.HasValue)
			{
					queries.Add(builder.Eq("IsStaff", filter.IsStaff.Value));
			}
			if (filter.IsInactive.HasValue)
			{
					queries.Add(builder.Eq("IsInactive", filter.IsInactive.Value));
			}
			if (filter.OnProbation.HasValue)
			{
					queries.Add(builder.Eq("OnProbation", filter.OnProbation.Value));
			}
			if (filter.OnLeave.HasValue)
			{
					queries.Add(builder.Eq("OnLeave", filter.OnLeave.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Membership.MemberCache(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Membership.MemberCache(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Membership.MemberCache GetMemberCache(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new MemberCacheDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("MemberCache not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveMemberCache(CommonLayer.Data.Model.Membership.MemberCache value, string userSoid, string userName)
		{
			var memberCache = new Model.MemberCache(value, userSoid, userName);
			var db = new MemberCacheDB();
			value.Soid = memberCache.Id.ToString();
			db.Save(memberCache, value.Soid);
			return memberCache.Id.ToString();
		}
	}
}
