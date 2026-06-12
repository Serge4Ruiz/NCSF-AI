using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Analytics;

namespace NCSF.Portal.BusinessLayer.Analytics
{
	public partial class AccountLoginManager
	{
		public IEnumerable<AccountLogin> GetAccountLoginList()
		{
			var mgr = new ServiceLayer.Analytics.AccountLoginManager();
			return mgr.GetAccountLoginList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Analytics.AccountLoginManager();
			return mgr.GetDocumentCount();
		}

		public List<AccountLogin> GetAccountLoginList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetAccountLoginList().ToList();
			var mgr = new ServiceLayer.Analytics.AccountLoginManager();
			return mgr.GetAccountLoginList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Analytics.AccountLogin> Search(CommonLayer.Data.Filter.Analytics.AccountLogin filter)
		{
			var mgr = new ServiceLayer.Analytics.AccountLoginManager();
			return mgr.Search(filter);
		}

		public AccountLogin GetAccountLogin(string soid)
		{
			var mgr = new ServiceLayer.Analytics.AccountLoginManager();
			return mgr.GetAccountLogin(soid);
		}

		public string SaveAccountLogin(AccountLogin accountLogin)
		{
			var mgr = new ServiceLayer.Analytics.AccountLoginManager();
			return mgr.SaveAccountLogin(accountLogin);
		}

		public void DeleteAccountLogin(string soid)
		{
			var mgr = new ServiceLayer.Analytics.AccountLoginManager();
			mgr.DeleteAccountLogin(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Analytics.AccountLoginManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "AccountLogin", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Analytics.AccountLogin> update)
		{
			var resultList = new List<UpdateResult>();
			var dbAccountLogin = GetAccountLogin(update.Item.Soid);
			var fieldNames = new List<string>() { "MemberName", "MemberSoid", "LoggedInOn", "Browser", "LoggedOffOn" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbAccountLogin.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveAccountLogin(dbAccountLogin);
			return resultList;
		}

		public CommonLayer.Data.Model.Analytics.AccountLogin Update(string userSoid, string userName, CommonLayer.Data.Model.Analytics.AccountLogin item)
		{
			var dbAccountLogin = GetAccountLogin(item.Soid);
			var fieldNames = new List<string>() { "MemberName", "MemberSoid", "LoggedInOn", "Browser", "LoggedOffOn" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbAccountLogin.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveAccountLogin(dbAccountLogin);
			return GetAccountLogin(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Analytics.AccountLoginManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Analytics.AccountLoginManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Analytics.AccountLoginManager();
			mgr.Clear();
		}
	}
}
