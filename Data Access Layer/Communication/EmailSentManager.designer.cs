using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Communication;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.DataAccessLayer.Communication
{
	public partial class EmailSentManager
	{
		public IEnumerable<EmailSent> GetEmailSentList()
		{
			var db = new EmailSentDB();
			foreach (var emailSent in db.GetDocuments())
				yield return emailSent.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new EmailSentDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<EmailSent> GetEmailSentList(int pageSize, int pageNumber)
		{
			var db = new EmailSentDB();
			foreach (var emailSent in db.GetDocuments(pageSize, pageNumber))
				yield return emailSent.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.EmailSent> Search(CommonLayer.Data.Filter.Communication.EmailSent filter)
		{
			var db = new EmailSentDB();
			return db.Search(filter);
		}

		public EmailSent GetEmailSent(string soid)
		{
			var db = new EmailSentDB();
			return db.GetEmailSent(soid);
		}

		public string SaveEmailSent(EmailSent emailSent, string userSoid, string userName)
		{
			var db = new EmailSentDB();
			return db.SaveEmailSent(emailSent, userSoid, userName);
		}

		public void DeleteEmailSent(string soid)
		{
			var db = new EmailSentDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Communication.EmailSentDB();
			mgr.Clear();
		}
	}
}
