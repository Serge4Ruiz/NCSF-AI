using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination
{
	public partial class ApplicationDB : DocumentList<Model.Application>
	{
		public ApplicationDB()
			: base(new Model.Application())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.Application> Search(CommonLayer.Data.Filter.Nomination.Application filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Application>.Filter;
			var queries = new List<FilterDefinition<Model.Application>>();
			if (!filter.NominationProcessSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NominationProcessSoid, "i");
					queries.Add(builder.Regex("NominationProcessSoid", regex));
			}
			if (filter.Year.HasValue)
			{
					queries.Add(builder.Eq("Year", filter.Year.Value));
			}
			if (!filter.NominationSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NominationSoid, "i");
					queries.Add(builder.Regex("NominationSoid", regex));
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
			if (!filter.AddrZip.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrZip, "i");
					queries.Add(builder.Regex("AddrZip", regex));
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
			if (filter.SATTotal.HasValue)
			{
					queries.Add(builder.Eq("SATTotal", filter.SATTotal.Value));
			}
			if (filter.GPANonWeighted.HasValue)
			{
					queries.Add(builder.Eq("GPANonWeighted", filter.GPANonWeighted.Value));
			}
			if (filter.GPAWeighted.HasValue)
			{
					queries.Add(builder.Eq("GPAWeighted", filter.GPAWeighted.Value));
			}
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
			if (filter.Rank.HasValue)
			{
					queries.Add(builder.Eq("Rank", filter.Rank.Value));
			}
			if (filter.Reference.HasValue)
			{
					queries.Add(builder.Eq("Reference", filter.Reference.Value));
			}
			if (!filter.DocumentSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.DocumentSoid, "i");
					queries.Add(builder.Regex("DocumentSoid", regex));
			}
			if (!filter.LetterSentDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.LetterSentDate, "i");
					queries.Add(builder.Regex("LetterSentDate", regex));
			}
			if (!filter.StartedDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.StartedDate, "i");
					queries.Add(builder.Regex("StartedDate", regex));
			}
			if (!filter.SubmittedDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SubmittedDate, "i");
					queries.Add(builder.Regex("SubmittedDate", regex));
			}
			if (!filter.CompletedDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.CompletedDate, "i");
					queries.Add(builder.Regex("CompletedDate", regex));
			}
			if (!filter.RejectedDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.RejectedDate, "i");
					queries.Add(builder.Regex("RejectedDate", regex));
			}
			if (!filter.ApprovedDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ApprovedDate, "i");
					queries.Add(builder.Regex("ApprovedDate", regex));
			}
			if (!filter.Status.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Status, "i");
					queries.Add(builder.Regex("Status", regex));
			}
			if (!filter.Decision.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Decision, "i");
					queries.Add(builder.Regex("Decision", regex));
			}
			if (!filter.UserName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.UserName, "i");
					queries.Add(builder.Regex("UserName", regex));
			}
			if (!filter.Password.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Password, "i");
					queries.Add(builder.Regex("Password", regex));
			}
			if (!filter.AgreedDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AgreedDate, "i");
					queries.Add(builder.Regex("AgreedDate", regex));
			}
			if (!filter.AgreedBy.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AgreedBy, "i");
					queries.Add(builder.Regex("AgreedBy", regex));
			}
			if (filter.HasIRSReturn.HasValue)
			{
					queries.Add(builder.Eq("HasIRSReturn", filter.HasIRSReturn.Value));
			}
			if (filter.HasSatAct.HasValue)
			{
					queries.Add(builder.Eq("HasSatAct", filter.HasSatAct.Value));
			}
			if (filter.HasTranscript.HasValue)
			{
					queries.Add(builder.Eq("HasTranscript", filter.HasTranscript.Value));
			}
			if (filter.HasStatement.HasValue)
			{
					queries.Add(builder.Eq("HasStatement", filter.HasStatement.Value));
			}
			if (filter.HasPicture.HasValue)
			{
					queries.Add(builder.Eq("HasPicture", filter.HasPicture.Value));
			}
			if (!filter.CandidateSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.CandidateSoid, "i");
					queries.Add(builder.Regex("CandidateSoid", regex));
			}
			if (!filter.MasonicSponsor.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MasonicSponsor, "i");
					queries.Add(builder.Regex("MasonicSponsor", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Nomination.Application(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Nomination.Application(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Nomination.Application GetApplication(string soid)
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

		public string SaveApplication(CommonLayer.Data.Model.Nomination.Application value, string userSoid, string userName)
		{
			var application = new Model.Application(value, userSoid, userName);
			var db = new ApplicationDB();
			value.Soid = application.Id.ToString();
			db.Save(application, value.Soid);
			return application.Id.ToString();
		}
	}
}
