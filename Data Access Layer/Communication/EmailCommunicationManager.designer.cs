using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Communication;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.DataAccessLayer.Communication
{
	public partial class EmailCommunicationManager
	{
		public IEnumerable<EmailCommunication> GetEmailCommunicationList()
		{
			var db = new EmailCommunicationDB();
			foreach (var emailCommunication in db.GetDocuments())
				yield return emailCommunication.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new EmailCommunicationDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<EmailCommunication> GetEmailCommunicationList(int pageSize, int pageNumber)
		{
			var db = new EmailCommunicationDB();
			foreach (var emailCommunication in db.GetDocuments(pageSize, pageNumber))
				yield return emailCommunication.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.EmailCommunication> Search(CommonLayer.Data.Filter.Communication.EmailCommunication filter)
		{
			var db = new EmailCommunicationDB();
			return db.Search(filter);
		}

		public EmailCommunication GetEmailCommunication(string soid)
		{
			var db = new EmailCommunicationDB();
			return db.GetEmailCommunication(soid);
		}

		public string SaveEmailCommunication(EmailCommunication emailCommunication, string userSoid, string userName)
		{
			var db = new EmailCommunicationDB();
			return db.SaveEmailCommunication(emailCommunication, userSoid, userName);
		}

		public void DeleteEmailCommunication(string soid)
		{
			var db = new EmailCommunicationDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Communication.EmailCommunicationDB();
			mgr.Clear();
		}
	}
}
