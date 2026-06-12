using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.BusinessLayer.Communication
{
	public partial class DocumentTypeManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="userSoid"></param>
		/// <param name="username"></param>
		public void CreateBanquetInvitationDocuments(string banquetSoid, string userSoid, string username)
		{
			var mgrDocumentTypes = new ServiceLayer.Communication.DocumentTypeManager();
			mgrDocumentTypes.CreateBanquetInvitationDocuments(banquetSoid, userSoid, username);
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlCommunicationDocumentType();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlCommunicationDocumentType();
			serializer.DeserializeCollection(clearExisting);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.DocumentType> GetDocumentTypesList()
		{
			var documentTypeList = GetDocumentTypeList();
			foreach (var documentType in documentTypeList)
				yield return new CommonLayer.Data.API.Communication.DocumentType(documentType);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.DocumentBatch> GetBatchList(string documentTypeSoid)
		{
			var documentType = GetDocumentType(documentTypeSoid);
			foreach (var batch in documentType.Batches)
				yield return new CommonLayer.Data.API.Communication.DocumentBatch(batch);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.Document> GetBatchDocumentList(string documentTypeSoid, string batchSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var membersMap = mgrMembers.GetMembersMap();
			var documentType = GetDocumentType(documentTypeSoid);
			var batch = documentType.Batches.FirstOrDefault(b => b.Soid == batchSoid);
			foreach (var document in batch.Documents)
			{
				var apiDocument = new CommonLayer.Data.API.Communication.Document(document);
				if (!document.MemberSoid.IsNullOrEmpty() && membersMap.ContainsKey(document.MemberSoid))
					apiDocument.MemberName = membersMap[document.MemberSoid];
				if (!document.AdvisorSoid.IsNullOrEmpty() && membersMap.ContainsKey(document.AdvisorSoid))
					apiDocument.AdvisorName = membersMap[document.AdvisorSoid];
				yield return apiDocument;
			}
		}

		public void DeleteDocument(string documentTypeSoid, string batchSoid, string documentSoid)
		{
			var documentType = GetDocumentType(documentTypeSoid);
			var batch = documentType.Batches.FirstOrDefault(b => b.Soid == batchSoid);
			var document = batch.Documents.FirstOrDefault(d => d.Soid == documentSoid);
			var mgrBanquets = new ServiceLayer.Banquets.BanquetProcessManager();
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var member = 
			batch.Documents.Remove(document);
			SaveDocumentType(documentType);
		}
	}
}
