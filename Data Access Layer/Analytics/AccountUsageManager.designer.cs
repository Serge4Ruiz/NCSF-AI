using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Analytics;
using NCSF.Portal.CommonLayer.Data.Model.Analytics;

namespace NCSF.Portal.DataAccessLayer.Analytics
{
	public partial class AccountUsageManager
	{
		public IEnumerable<AccountUsage> GetAccountUsageList()
		{
			var db = new AccountUsageDB();
			foreach (var accountUsage in db.GetDocuments())
				yield return accountUsage.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new AccountUsageDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<AccountUsage> GetAccountUsageList(int pageSize, int pageNumber)
		{
			var db = new AccountUsageDB();
			foreach (var accountUsage in db.GetDocuments(pageSize, pageNumber))
				yield return accountUsage.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Analytics.AccountUsage> Search(CommonLayer.Data.Filter.Analytics.AccountUsage filter)
		{
			var db = new AccountUsageDB();
			return db.Search(filter);
		}

		public AccountUsage GetAccountUsage(string soid)
		{
			var db = new AccountUsageDB();
			return db.GetAccountUsage(soid);
		}

		public string SaveAccountUsage(AccountUsage accountUsage, string userSoid, string userName)
		{
			var db = new AccountUsageDB();
			return db.SaveAccountUsage(accountUsage, userSoid, userName);
		}

		public void DeleteAccountUsage(string soid)
		{
			var db = new AccountUsageDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Analytics.AccountUsageDB();
			mgr.Clear();
		}
	}
}
