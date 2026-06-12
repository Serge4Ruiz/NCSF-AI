using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
{
	public partial class DocumentType : Model
	{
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
		public int BatchesCount { set; get; }


		public DocumentType() { }

		public DocumentType(Data.Model.Communication.DocumentType documentType)
		{
			Soid = documentType.Soid;
			CreatedOn = documentType.CreatedOn;
			CreatedBy = documentType.CreatedBy;
			CreatedID = documentType.CreatedID;
			CreatedAt = documentType.CreatedAt;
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
			BatchesCount = documentType.Batches.Count();

		}
	}
}
