using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.DataAccessLayer.Communication
{
	public partial class DocumentTypeManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="userName"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Communication.DocumentType CreateBanquetInvitation(string userSoid, string userName)
		{
			var documentType = new CommonLayer.Data.Model.Communication.DocumentType();
			documentType.Category = "Banquet";
			documentType.Content = "";
			documentType.Description = "Generic invitation for all banquets.";
			documentType.DocumentName = "Banquet Invitation";
			documentType.FileName = "Banquet_Invitation";
			documentType.ForAdvisor = true;
			documentType.ForStudent = true;
			documentType.ForTrustee = true;
			documentType.ResponseControl = "BanquetRSVP";
			documentType.Soid = SaveDocumentType(documentType, userSoid, userName);
			return documentType;
		}

	}
}
