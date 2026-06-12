using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Communication
{
	public partial class DocumentTypeManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="userSoid"></param>
		/// <param name="userName"></param>
		/// <exception cref="Exception"></exception>
		public void CreateBanquetInvitationDocuments(string banquetSoid, string userSoid, string userName)
		{
			//foreach (var soid in GetDocumentTypeList().Select(t => t.Soid).ToList())
			//	DeleteDocumentType(soid);
			// Banquet
			var mgrBanquetProcesses = new DataAccessLayer.Banquets.BanquetProcessManager();
			var banquetProcess = mgrBanquetProcesses.GetBanquetProcessList().FirstOrDefault(b => b.Year == DateTime.Today.Year);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquet == null)
				throw new Exception("Banquet not found");
			// Document Type
			string banquetDocumentName = $"Banquet Invitation for {banquet.BanquetAreaName} - {DateTime.Today.Year}";
			var banquetDocumentType = GetDocumentTypeList().FirstOrDefault(d => d.DocumentName == banquetDocumentName);
			if (banquetDocumentType == null)
			{
				banquetDocumentType = new CommonLayer.Data.Model.Communication.DocumentType();
				banquetDocumentType.DocumentName = banquetDocumentName;
				banquetDocumentType.Description = "Invitation for Banquets";
				banquetDocumentType.ForAdvisor = true;
				banquetDocumentType.ForStudent = true;
				banquetDocumentType.ForTrustee = true;
				banquetDocumentType.Soid = SaveDocumentType(banquetDocumentType);
			}
			// Document Bacth
			var banquetBatch = banquetDocumentType.Batches.FirstOrDefault(b => b.Soid == banquetSoid);
			if (banquetBatch == null)
			{
				banquetBatch = new CommonLayer.Data.Model.Communication.DocumentBatch();
				banquetBatch.Soid = banquetSoid;
				banquetBatch.BatchName = banquet.BanquetAreaName;
				banquetBatch.DocumentTypeSoid = banquetDocumentType.Soid;
				banquetBatch.HandledOn = DateTime.UtcNow;
				banquetBatch.Year = DateTime.Today.Year;
				banquetDocumentType.Batches.Add(banquetBatch);
			}
			// Documents
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			// CLEAN UP
			//foreach (var member in mgrMembers.GetMemberList())	
			//{
			//    member.Documents.Clear();
			//    mgrMembers.SaveMember(member);
			//}
			//banquetBatch.Documents.Clear();
			// PROCEED
			foreach (var attendee in banquet.RollCall.Where(a => a.DocumentSoid == null))
			{
				var document = new CommonLayer.Data.Model.Communication.Document();
				document.Soid = attendee.Soid;
				document.DocumentBatchSoid = banquetBatch.Soid;
				document.DueDate = banquet.RSVPDate;
				document.DueOn = Convert.ToDateTime(document.DueDate);
				document.MemberSoid = attendee.MemberSoid;
				document.Year = DateTime.Today.Year;
				document.Reference = Guid.NewGuid();
				if (attendee.IsStudent)
					document.DocumentName = "Banquet Invitation for Student - " + banquet.BanquetAreaName;
				else
					document.DocumentName = "Banquet Invitation for Non-Student - " + banquet.BanquetAreaName;
				banquetBatch.Documents.Add(document);
				attendee.DocumentSoid = attendee.Soid;
				var member = mgrMembers.GetMember(attendee.MemberSoid);
				string documentKey = string.Format("{0}-{1}-{2}", banquetDocumentType.Soid, banquetSoid, attendee.Soid);
				var memberDocument = member.Documents.FirstOrDefault(d => d.DocumentKey == documentKey);
				if (memberDocument == null)
				{
					memberDocument = new CommonLayer.Data.Model.Membership.MemberDocument();
					memberDocument.Soid = attendee.Soid;
					memberDocument.DocumentSoid = attendee.Soid;
					memberDocument.DocumentKey = documentKey;
					memberDocument.Name = banquetDocumentName;
					member.Documents.Add(memberDocument);
				}
				memberDocument.EmailedOn = DateTime.UtcNow;
				mgrMembers.SaveMember(member, userSoid, userName);
			}
			SaveDocumentType(banquetDocumentType);
			banquet.DocumentTypeSoid = banquetDocumentType.Soid;
			mgrBanquetProcesses.SaveBanquetProcess(banquetProcess, userSoid, userName);
		}
	}
}
