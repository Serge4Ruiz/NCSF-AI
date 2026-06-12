using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Communication;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.DataAccessLayer.Communication
{
	public partial class DocumentTypeManager
	{
		public IEnumerable<DocumentType> GetDocumentTypeList()
		{
			var db = new DocumentTypeDB();
			foreach (var documentType in db.GetDocuments())
				yield return documentType.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new DocumentTypeDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<DocumentType> GetDocumentTypeList(int pageSize, int pageNumber)
		{
			var db = new DocumentTypeDB();
			foreach (var documentType in db.GetDocuments(pageSize, pageNumber))
				yield return documentType.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.DocumentType> Search(CommonLayer.Data.Filter.Communication.DocumentType filter)
		{
			var db = new DocumentTypeDB();
			return db.Search(filter);
		}

		public DocumentType GetDocumentType(string soid)
		{
			var db = new DocumentTypeDB();
			return db.GetDocumentType(soid);
		}

		public string SaveDocumentType(DocumentType documentType, string userSoid, string userName)
		{
			var db = new DocumentTypeDB();
			return db.SaveDocumentType(documentType, userSoid, userName);
		}

		public void DeleteDocumentType(string soid)
		{
			var db = new DocumentTypeDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Communication.DocumentTypeDB();
			mgr.Clear();
		}
	}
}
