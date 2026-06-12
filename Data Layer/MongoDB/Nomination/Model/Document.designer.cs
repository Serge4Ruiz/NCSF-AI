using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination.Model
{
	[BsonIgnoreExtraElements]
	public partial class Document : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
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

		#endregion

		public Document()
			: base()
		{
		}

		public Document(CommonLayer.Data.Model.Nomination.Document document, string userSoid, string userName) : base(document)
		{
			if (document == null)
				return;
			if (document.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(document.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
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

		public CommonLayer.Data.Model.Nomination.Document ToModel()
		{
			var document = new CommonLayer.Data.Model.Nomination.Document();
			document.Soid = Id.ToString();
			foreach (var update in Updates)
				document.Updates.Add(update.ToModel());
			document.CreatedAt = CreatedAt;
			document.CreatedBy = CreatedBy;
			document.CreatedID = CreatedID;
			document.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				document.Modifications.Add(update.ToModel());
			document.DocumentType = DocumentType;
			document.FileName = FileName;
			document.Extension = Extension;
			document.FileType = FileType;
			document.Length = Length;
			document.MimeType = MimeType;
			document.Reference = Reference;
			document.DeletedOn = DeletedOn;
			document.DeleteID = DeleteID;
			document.DeletedBy = DeletedBy;

			return document;
		}
	}
}
