using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Banquets
{
	public partial class BanquetProcessDB : DocumentList<Model.BanquetProcess>
	{
		public BanquetProcessDB()
			: base(new Model.BanquetProcess())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Banquets.BanquetProcess> Search(CommonLayer.Data.Filter.Banquets.BanquetProcess filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.BanquetProcess>.Filter;
			var queries = new List<FilterDefinition<Model.BanquetProcess>>();
			if (filter.Year.HasValue)
			{
					queries.Add(builder.Eq("Year", filter.Year.Value));
			}
			if (filter.PlanningDueOn.HasValue)
			{
					queries.Add(builder.Eq("PlanningDueOn", new BsonDateTime(filter.PlanningDueOn.Value)));
			}
			if (!filter.NotificationNote.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NotificationNote, "i");
					queries.Add(builder.Regex("NotificationNote", regex));
			}
			if (!filter.EmailNote.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.EmailNote, "i");
					queries.Add(builder.Regex("EmailNote", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Banquets.BanquetProcess(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Banquets.BanquetProcess(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Banquets.BanquetProcess GetBanquetProcess(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new BanquetProcessDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("BanquetProcess not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveBanquetProcess(CommonLayer.Data.Model.Banquets.BanquetProcess value, string userSoid, string userName)
		{
			var banquetProcess = new Model.BanquetProcess(value, userSoid, userName);
			var db = new BanquetProcessDB();
			value.Soid = banquetProcess.Id.ToString();
			db.Save(banquetProcess, value.Soid);
			return banquetProcess.Id.ToString();
		}
	}
}
