using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership
{
	public partial class CheckDB : DocumentList<Model.Check>
	{
		public CheckDB()
			: base(new Model.Check())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Membership.Check> Search(CommonLayer.Data.Filter.Membership.Check filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Check>.Filter;
			var queries = new List<FilterDefinition<Model.Check>>();
			if (!filter.StudentName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.StudentName, "i");
					queries.Add(builder.Regex("StudentName", regex));
			}
			if (!filter.StudentSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.StudentSoid, "i");
					queries.Add(builder.Regex("StudentSoid", regex));
			}
			if (!filter.YearInCollege.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.YearInCollege, "i");
					queries.Add(builder.Regex("YearInCollege", regex));
			}
			if (filter.Amount.HasValue)
			{
					queries.Add(builder.Eq("Amount", filter.Amount.Value));
			}
			if (!filter.CheckNumber.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.CheckNumber, "i");
					queries.Add(builder.Regex("CheckNumber", regex));
			}
			if (!filter.Recipient.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Recipient, "i");
					queries.Add(builder.Regex("Recipient", regex));
			}
			if (!filter.AddressSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddressSoid, "i");
					queries.Add(builder.Regex("AddressSoid", regex));
			}
			if (filter.PrintedOn.HasValue)
			{
					queries.Add(builder.Eq("PrintedOn", new BsonDateTime(filter.PrintedOn.Value)));
			}
			if (!filter.PrintedOnDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.PrintedOnDate, "i");
					queries.Add(builder.Regex("PrintedOnDate", regex));
			}
			if (filter.SentOn.HasValue)
			{
					queries.Add(builder.Eq("SentOn", new BsonDateTime(filter.SentOn.Value)));
			}
			if (filter.ReturnedOn.HasValue)
			{
					queries.Add(builder.Eq("ReturnedOn", new BsonDateTime(filter.ReturnedOn.Value)));
			}
			if (!filter.Comments.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Comments, "i");
					queries.Add(builder.Regex("Comments", regex));
			}
			if (filter.Cashed.HasValue)
			{
					queries.Add(builder.Eq("Cashed", filter.Cashed.Value));
			}
			if (!filter.FileMakerProSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.FileMakerProSoid, "i");
					queries.Add(builder.Regex("FileMakerProSoid", regex));
			}
			if (!filter.Error.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Error, "i");
					queries.Add(builder.Regex("Error", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Membership.Check(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Membership.Check(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Membership.Check GetCheck(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new CheckDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("Check not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveCheck(CommonLayer.Data.Model.Membership.Check value, string userSoid, string userName)
		{
			var check = new Model.Check(value, userSoid, userName);
			var db = new CheckDB();
			value.Soid = check.Id.ToString();
			db.Save(check, value.Soid);
			return check.Id.ToString();
		}
	}
}
