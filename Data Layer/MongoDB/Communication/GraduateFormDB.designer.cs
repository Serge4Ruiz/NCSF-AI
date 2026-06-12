using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication
{
	public partial class GraduateFormDB : DocumentList<Model.GraduateForm>
	{
		public GraduateFormDB()
			: base(new Model.GraduateForm())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Communication.GraduateForm> Search(CommonLayer.Data.Filter.Communication.GraduateForm filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.GraduateForm>.Filter;
			var queries = new List<FilterDefinition<Model.GraduateForm>>();
			if (!filter.DocumentSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.DocumentSoid, "i");
					queries.Add(builder.Regex("DocumentSoid", regex));
			}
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
			if (filter.AddressChecked.HasValue)
			{
					queries.Add(builder.Eq("AddressChecked", filter.AddressChecked.Value));
			}
			if (!filter.AwardsHonors.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AwardsHonors, "i");
					queries.Add(builder.Regex("AwardsHonors", regex));
			}
			if (!filter.Plans.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Plans, "i");
					queries.Add(builder.Regex("Plans", regex));
			}
			if (filter.PotentialAdvisor.HasValue)
			{
					queries.Add(builder.Eq("PotentialAdvisor", filter.PotentialAdvisor.Value));
			}
			if (filter.Newsletter.HasValue)
			{
					queries.Add(builder.Eq("Newsletter", filter.Newsletter.Value));
			}
			if (!filter.Notes.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Notes, "i");
					queries.Add(builder.Regex("Notes", regex));
			}
			if (filter.CompletedOn.HasValue)
			{
					queries.Add(builder.Eq("CompletedOn", new BsonDateTime(filter.CompletedOn.Value)));
			}
			if (filter.ReceivedOn.HasValue)
			{
					queries.Add(builder.Eq("ReceivedOn", new BsonDateTime(filter.ReceivedOn.Value)));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Communication.GraduateForm(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Communication.GraduateForm(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Communication.GraduateForm GetGraduateForm(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new GraduateFormDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("GraduateForm not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveGraduateForm(CommonLayer.Data.Model.Communication.GraduateForm value, string userSoid, string userName)
		{
			var graduateForm = new Model.GraduateForm(value, userSoid, userName);
			var db = new GraduateFormDB();
			value.Soid = graduateForm.Id.ToString();
			db.Save(graduateForm, value.Soid);
			return graduateForm.Id.ToString();
		}
	}
}
