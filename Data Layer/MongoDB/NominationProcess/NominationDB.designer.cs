using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess
{
	public partial class NominationDB : DocumentList<Model.Nomination>
	{
		public NominationDB()
			: base(new Model.Nomination())
		{
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Nomination> Search(CommonLayer.Data.Filter.NominationProcess.Nomination filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Nomination>.Filter;
			var queries = new List<FilterDefinition<Model.Nomination>>();
			if (!filter.SchoolSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SchoolSoid, "i");
					queries.Add(builder.Regex("SchoolSoid", regex));
			}
			if (!filter.SchoolName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SchoolName, "i");
					queries.Add(builder.Regex("SchoolName", regex));
			}
			if (!filter.SubmittedOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SubmittedOn, "i");
					queries.Add(builder.Regex("SubmittedOn", regex));
			}
			if (!filter.DocsSentOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.DocsSentOn, "i");
					queries.Add(builder.Regex("DocsSentOn", regex));
			}
			if (!filter.CompletedOn.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.CompletedOn, "i");
					queries.Add(builder.Regex("CompletedOn", regex));
			}
			if (!filter.RecommendedBy.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.RecommendedBy, "i");
					queries.Add(builder.Regex("RecommendedBy", regex));
			}
			if (!filter.CounselorPhoneNumber.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.CounselorPhoneNumber, "i");
					queries.Add(builder.Regex("CounselorPhoneNumber", regex));
			}
			if (!filter.CounselorEmailAddress.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.CounselorEmailAddress, "i");
					queries.Add(builder.Regex("CounselorEmailAddress", regex));
			}
			if (!filter.SchoolTitle.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SchoolTitle, "i");
					queries.Add(builder.Regex("SchoolTitle", regex));
			}
			if (!filter.MasonicSponsor.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MasonicSponsor, "i");
					queries.Add(builder.Regex("MasonicSponsor", regex));
			}
			if (!filter.MasonName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MasonName, "i");
					queries.Add(builder.Regex("MasonName", regex));
			}
			if (!filter.MasonPhoneNumber.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MasonPhoneNumber, "i");
					queries.Add(builder.Regex("MasonPhoneNumber", regex));
			}
			if (!filter.MasonicLodges.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MasonicLodges, "i");
					queries.Add(builder.Regex("MasonicLodges", regex));
			}
			if (!filter.MasonicTitles.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MasonicTitles, "i");
					queries.Add(builder.Regex("MasonicTitles", regex));
			}
			if (!filter.MasonicTie.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MasonicTie, "i");
					queries.Add(builder.Regex("MasonicTie", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.NominationProcess.Nomination(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.NominationProcess.Nomination(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.NominationProcess.Nomination GetNomination(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new NominationDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("Nomination not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveNomination(CommonLayer.Data.Model.NominationProcess.Nomination value, string userSoid, string userName)
		{
			var nomination = new Model.Nomination(value, userSoid, userName);
			var db = new NominationDB();
			value.Soid = nomination.Id.ToString();
			db.Save(nomination, value.Soid);
			return nomination.Id.ToString();
		}
	}
}
