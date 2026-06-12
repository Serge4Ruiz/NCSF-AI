using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class Document
	{

		public Document(string userSoid, string userName, string documentType, string reference, string extension, string fileName, long length, string mimeType) : this()
		{
			CreatedOn = DateTime.UtcNow;
			CreatedID = userSoid;
			CreatedBy = userName;
			DocumentType = documentType.Base64Decode();
			FileName = fileName;
			Extension = extension.ToLower();
			switch (extension.ToLower())
			{
				case "pdf":
					FileType = "PDF";
					break;
				case "jpg":
				case "jpeg":
				case "png":
					FileType = "Image";
					break;
			}
			Length = length;
			MimeType = mimeType.Base64Decode();
			Reference = reference;
		}

		public string SavedName
		{
			get
			{
				string extension = FileName.Split('.').Last().ToLower();
				return $"{Reference}.{extension}";
			}
		}

		public void Delete(string userSoid, string userName)
		{
			DeletedOn = DateTimeHelper.TimestampPST;
			DeleteID = userSoid;
			DeletedBy = userName;
		}
	}
}
