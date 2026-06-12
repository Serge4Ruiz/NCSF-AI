using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication
{
	public partial class DocumentTypeDB : DocumentList<Model.DocumentType>
	{
		public DocumentTypeDB()
			: base(new Model.DocumentType())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Communication.DocumentType> Search(CommonLayer.Data.Filter.Communication.DocumentType filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.DocumentType>.Filter;
			var queries = new List<FilterDefinition<Model.DocumentType>>();
			if (!filter.Category.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Category, "i");
					queries.Add(builder.Regex("Category", regex));
			}
			if (!filter.DocumentName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.DocumentName, "i");
					queries.Add(builder.Regex("DocumentName", regex));
			}
			if (!filter.FileName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.FileName, "i");
					queries.Add(builder.Regex("FileName", regex));
			}
			if (!filter.Description.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Description, "i");
					queries.Add(builder.Regex("Description", regex));
			}
			if (!filter.Url.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Url, "i");
					queries.Add(builder.Regex("Url", regex));
			}
			if (filter.FromCode.HasValue)
			{
					queries.Add(builder.Eq("FromCode", filter.FromCode.Value));
			}
			if (filter.ForStudent.HasValue)
			{
					queries.Add(builder.Eq("ForStudent", filter.ForStudent.Value));
			}
			if (filter.ForAdvisor.HasValue)
			{
					queries.Add(builder.Eq("ForAdvisor", filter.ForAdvisor.Value));
			}
			if (filter.ForTrustee.HasValue)
			{
					queries.Add(builder.Eq("ForTrustee", filter.ForTrustee.Value));
			}
			if (filter.ForGraduates.HasValue)
			{
					queries.Add(builder.Eq("ForGraduates", filter.ForGraduates.Value));
			}
			if (!filter.Content.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Content, "i");
					queries.Add(builder.Regex("Content", regex));
			}
			if (!filter.ResponseControl.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.ResponseControl, "i");
					queries.Add(builder.Regex("ResponseControl", regex));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Communication.DocumentType(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Communication.DocumentType(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Communication.DocumentType GetDocumentType(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new DocumentTypeDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("DocumentType not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveDocumentType(CommonLayer.Data.Model.Communication.DocumentType value, string userSoid, string userName)
		{
			var documentType = new Model.DocumentType(value, userSoid, userName);
			var db = new DocumentTypeDB();
			value.Soid = documentType.Id.ToString();
			db.Save(documentType, value.Soid);
			return documentType.Id.ToString();
		}
	}
}
