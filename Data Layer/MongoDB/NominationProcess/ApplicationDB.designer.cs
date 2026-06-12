using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess
{
	public partial class ApplicationDB : DocumentList<Model.Application>
	{
		public ApplicationDB()
			: base(new Model.Application())
		{
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Application> Search(CommonLayer.Data.Filter.NominationProcess.Application filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Application>.Filter;
			var queries = new List<FilterDefinition<Model.Application>>();
			if (filter.Year.HasValue)
			{
					queries.Add(builder.Eq("Year", filter.Year.Value));
			}
			if (!filter.Notes.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Notes, "i");
					queries.Add(builder.Regex("Notes", regex));
			}
			if (filter.Rank.HasValue)
			{
					queries.Add(builder.Eq("Rank", filter.Rank.Value));
			}
			if (!filter.Username.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Username, "i");
					queries.Add(builder.Regex("Username", regex));
			}
			if (!filter.Password.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Password, "i");
					queries.Add(builder.Regex("Password", regex));
			}
			if (filter.Reference.HasValue)
			{
					queries.Add(builder.Eq("Reference", filter.Reference.Value));
			}
			if (!filter.AccessCode.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AccessCode, "i");
					queries.Add(builder.Regex("AccessCode", regex));
			}
			if (!filter.MemberSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MemberSoid, "i");
					queries.Add(builder.Regex("MemberSoid", regex));
			}
			if (!filter.Outcome.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Outcome, "i");
					queries.Add(builder.Regex("Outcome", regex));
			}
			if (!filter.NameFirst.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NameFirst, "i");
					queries.Add(builder.Regex("NameFirst", regex));
			}
			if (!filter.NameMiddle.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NameMiddle, "i");
					queries.Add(builder.Regex("NameMiddle", regex));
			}
			if (!filter.NameLast.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NameLast, "i");
					queries.Add(builder.Regex("NameLast", regex));
			}
			if (!filter.FullName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.FullName, "i");
					queries.Add(builder.Regex("FullName", regex));
			}
			if (!filter.AddrStreet.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrStreet, "i");
					queries.Add(builder.Regex("AddrStreet", regex));
			}
			if (!filter.AddrLine2.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrLine2, "i");
					queries.Add(builder.Regex("AddrLine2", regex));
			}
			if (!filter.AddrCity.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrCity, "i");
					queries.Add(builder.Regex("AddrCity", regex));
			}
			if (!filter.AddrState.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrState, "i");
					queries.Add(builder.Regex("AddrState", regex));
			}
			if (!filter.AddrZipCode.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrZipCode, "i");
					queries.Add(builder.Regex("AddrZipCode", regex));
			}
			if (!filter.PhoneNumber.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.PhoneNumber, "i");
					queries.Add(builder.Regex("PhoneNumber", regex));
			}
			if (!filter.PhoneType.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.PhoneType, "i");
					queries.Add(builder.Regex("PhoneType", regex));
			}
			if (!filter.EmailAddress.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.EmailAddress, "i");
					queries.Add(builder.Regex("EmailAddress", regex));
			}
			if (filter.HasTranscript.HasValue)
			{
					queries.Add(builder.Eq("HasTranscript", filter.HasTranscript.Value));
			}
			if (filter.GPANonWeighted.HasValue)
			{
					queries.Add(builder.Eq("GPANonWeighted", filter.GPANonWeighted.Value));
			}
			if (filter.GPAWeighted.HasValue)
			{
					queries.Add(builder.Eq("GPAWeighted", filter.GPAWeighted.Value));
			}
			if (filter.HasSATScore.HasValue)
			{
					queries.Add(builder.Eq("HasSATScore", filter.HasSATScore.Value));
			}
			if (filter.SATTotalNoScore.HasValue)
			{
					queries.Add(builder.Eq("SATTotalNoScore", filter.SATTotalNoScore.Value));
			}
			if (filter.SATCriticalReading.HasValue)
			{
					queries.Add(builder.Eq("SATCriticalReading", filter.SATCriticalReading.Value));
			}
			if (filter.SATMath.HasValue)
			{
					queries.Add(builder.Eq("SATMath", filter.SATMath.Value));
			}
			if (filter.SATWriting.HasValue)
			{
					queries.Add(builder.Eq("SATWriting", filter.SATWriting.Value));
			}
			if (filter.SATTotal.HasValue)
			{
					queries.Add(builder.Eq("SATTotal", filter.SATTotal.Value));
			}
			if (filter.CompositeAct.HasValue)
			{
					queries.Add(builder.Eq("CompositeAct", filter.CompositeAct.Value));
			}
			if (filter.HasSponsor.HasValue)
			{
					queries.Add(builder.Eq("HasSponsor", filter.HasSponsor.Value));
			}
			if (filter.HasRecommendation.HasValue)
			{
					queries.Add(builder.Eq("HasRecommendation", filter.HasRecommendation.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.NominationProcess.Application(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.NominationProcess.Application(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.NominationProcess.Application GetApplication(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new ApplicationDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("Application not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveApplication(CommonLayer.Data.Model.NominationProcess.Application value, string userSoid, string userName)
		{
			var application = new Model.Application(value, userSoid, userName);
			var db = new ApplicationDB();
			value.Soid = application.Id.ToString();
			db.Save(application, value.Soid);
			return application.Id.ToString();
		}
	}
}
