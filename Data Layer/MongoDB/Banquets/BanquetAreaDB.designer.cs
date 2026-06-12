using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Banquets
{
	public partial class BanquetAreaDB : DocumentList<Model.BanquetArea>
	{
		public BanquetAreaDB()
			: base(new Model.BanquetArea())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Banquets.BanquetArea> Search(CommonLayer.Data.Filter.Banquets.BanquetArea filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.BanquetArea>.Filter;
			var queries = new List<FilterDefinition<Model.BanquetArea>>();
			if (!filter.Area.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Area, "i");
					queries.Add(builder.Regex("Area", regex));
			}
			if (!filter.Venue.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Venue, "i");
					queries.Add(builder.Regex("Venue", regex));
			}
			if (!filter.AddrStreet.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AddrStreet, "i");
					queries.Add(builder.Regex("AddrStreet", regex));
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
			if (!filter.Contact.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Contact, "i");
					queries.Add(builder.Regex("Contact", regex));
			}
			if (!filter.EmailAddress.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.EmailAddress, "i");
					queries.Add(builder.Regex("EmailAddress", regex));
			}
			if (!filter.PhoneNumber.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.PhoneNumber, "i");
					queries.Add(builder.Regex("PhoneNumber", regex));
			}
			if (!filter.Url.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Url, "i");
					queries.Add(builder.Regex("Url", regex));
			}
			if (!filter.Map.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Map, "i");
					queries.Add(builder.Regex("Map", regex));
			}
			if (filter.Active.HasValue)
			{
					queries.Add(builder.Eq("Active", filter.Active.Value));
			}
			if (!filter.Color.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Color, "i");
					queries.Add(builder.Regex("Color", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Banquets.BanquetArea(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Banquets.BanquetArea(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Banquets.BanquetArea GetBanquetArea(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new BanquetAreaDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("BanquetArea not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveBanquetArea(CommonLayer.Data.Model.Banquets.BanquetArea value, string userSoid, string userName)
		{
			var banquetArea = new Model.BanquetArea(value, userSoid, userName);
			var db = new BanquetAreaDB();
			value.Soid = banquetArea.Id.ToString();
			db.Save(banquetArea, value.Soid);
			return banquetArea.Id.ToString();
		}
	}
}
