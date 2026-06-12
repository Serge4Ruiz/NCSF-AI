using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Analytics;
using NCSF.Portal.CommonLayer.Data.Model.Analytics;

namespace NCSF.Portal.DataAccessLayer.Analytics
{
	public partial class AccountLoginManager
	{
		public IEnumerable<AccountLogin> GetAccountLoginList()
		{
			var db = new AccountLoginDB();
			foreach (var accountLogin in db.GetDocuments())
				yield return accountLogin.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new AccountLoginDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<AccountLogin> GetAccountLoginList(int pageSize, int pageNumber)
		{
			var db = new AccountLoginDB();
			foreach (var accountLogin in db.GetDocuments(pageSize, pageNumber))
				yield return accountLogin.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Analytics.AccountLogin> Search(CommonLayer.Data.Filter.Analytics.AccountLogin filter)
		{
			var db = new AccountLoginDB();
			return db.Search(filter);
		}

		public AccountLogin GetAccountLogin(string soid)
		{
			var db = new AccountLoginDB();
			return db.GetAccountLogin(soid);
		}

		public string SaveAccountLogin(AccountLogin accountLogin, string userSoid, string userName)
		{
			var db = new AccountLoginDB();
			return db.SaveAccountLogin(accountLogin, userSoid, userName);
		}

		public void DeleteAccountLogin(string soid)
		{
			var db = new AccountLoginDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Analytics.AccountLoginDB();
			mgr.Clear();
		}
	}
}
