using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication.Model
{
	[BsonIgnoreExtraElements]
	public partial class DocumentType : BaseDocument
	{
		#region Variables
		private List<DocumentBatch> _Batches;

		#endregion

		#region Properties
		public string Category { set; get; }
		public string DocumentName { set; get; }
		public string FileName { set; get; }
		public string Description { set; get; }
		public string Url { set; get; }
		public bool FromCode { set; get; }
		public bool ForStudent { set; get; }
		public bool ForAdvisor { set; get; }
		public bool ForTrustee { set; get; }
		public bool ForGraduates { set; get; }
		public string Content { set; get; }
		public string ResponseControl { set; get; }
		public List<DocumentBatch> Batches { set { _Batches = value; } get { return _Batches ?? (_Batches = new List<DocumentBatch>()); } }

		#endregion

		public DocumentType()
			: base()
		{
		}

		public DocumentType(CommonLayer.Data.Model.Communication.DocumentType documentType, string userSoid, string userName) : base(documentType)
		{
			if (documentType == null)
				return;
			if (documentType.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(documentType.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Category = documentType.Category;
			DocumentName = documentType.DocumentName;
			FileName = documentType.FileName;
			Description = documentType.Description;
			Url = documentType.Url;
			FromCode = documentType.FromCode;
			ForStudent = documentType.ForStudent;
			ForAdvisor = documentType.ForAdvisor;
			ForTrustee = documentType.ForTrustee;
			ForGraduates = documentType.ForGraduates;
			Content = documentType.Content;
			ResponseControl = documentType.ResponseControl;
			foreach (var documentBatch in documentType.Batches)
				Batches.Add(new DocumentBatch(documentBatch, userSoid, userName));

		}

		public CommonLayer.Data.Model.Communication.DocumentType ToModel()
		{
			var documentType = new CommonLayer.Data.Model.Communication.DocumentType();
			documentType.Soid = Id.ToString();
			foreach (var update in Updates)
				documentType.Updates.Add(update.ToModel());
			documentType.CreatedAt = CreatedAt;
			documentType.CreatedBy = CreatedBy;
			documentType.CreatedID = CreatedID;
			documentType.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				documentType.Modifications.Add(update.ToModel());
			documentType.Category = Category;
			documentType.DocumentName = DocumentName;
			documentType.FileName = FileName;
			documentType.Description = Description;
			documentType.Url = Url;
			documentType.FromCode = FromCode;
			documentType.ForStudent = ForStudent;
			documentType.ForAdvisor = ForAdvisor;
			documentType.ForTrustee = ForTrustee;
			documentType.ForGraduates = ForGraduates;
			documentType.Content = Content;
			documentType.ResponseControl = ResponseControl;
			foreach (var documentBatch in Batches)
				documentType.Batches.Add(documentBatch.ToModel());

			return documentType;
		}
	}
}
