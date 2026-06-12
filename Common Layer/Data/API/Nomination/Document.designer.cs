using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class Document : Model
	{
		public string DocumentType { set; get; }
		public string FileName { set; get; }
		public string Extension { set; get; }
		public string FileType { set; get; }
		public long Length { set; get; }
		public string MimeType { set; get; }
		public string Reference { set; get; }
		public string DeletedOn { set; get; }
		public string DeleteID { set; get; }
		public string DeletedBy { set; get; }


		public Document() { }

		public Document(Data.Model.Nomination.Document document)
		{
			Soid = document.Soid;
			CreatedOn = document.CreatedOn;
			CreatedBy = document.CreatedBy;
			CreatedID = document.CreatedID;
			CreatedAt = document.CreatedAt;
			DocumentType = document.DocumentType;
			FileName = document.FileName;
			Extension = document.Extension;
			FileType = document.FileType;
			Length = document.Length;
			MimeType = document.MimeType;
			Reference = document.Reference;
			DeletedOn = document.DeletedOn;
			DeleteID = document.DeleteID;
			DeletedBy = document.DeletedBy;

		}
	}
}
