using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Analytics;

namespace NCSF.Portal.BusinessLayer.Analytics
{
	public partial class AccountUsageManager
	{
		public IEnumerable<AccountUsage> GetAccountUsageList()
		{
			var mgr = new ServiceLayer.Analytics.AccountUsageManager();
			return mgr.GetAccountUsageList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Analytics.AccountUsageManager();
			return mgr.GetDocumentCount();
		}

		public List<AccountUsage> GetAccountUsageList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetAccountUsageList().ToList();
			var mgr = new ServiceLayer.Analytics.AccountUsageManager();
			return mgr.GetAccountUsageList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Analytics.AccountUsage> Search(CommonLayer.Data.Filter.Analytics.AccountUsage filter)
		{
			var mgr = new ServiceLayer.Analytics.AccountUsageManager();
			return mgr.Search(filter);
		}

		public AccountUsage GetAccountUsage(string soid)
		{
			var mgr = new ServiceLayer.Analytics.AccountUsageManager();
			return mgr.GetAccountUsage(soid);
		}

		public string SaveAccountUsage(AccountUsage accountUsage)
		{
			var mgr = new ServiceLayer.Analytics.AccountUsageManager();
			return mgr.SaveAccountUsage(accountUsage);
		}

		public void DeleteAccountUsage(string soid)
		{
			var mgr = new ServiceLayer.Analytics.AccountUsageManager();
			mgr.DeleteAccountUsage(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Analytics.AccountUsageManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "AccountUsage", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Analytics.AccountUsage> update)
		{
			var resultList = new List<UpdateResult>();
			var dbAccountUsage = GetAccountUsage(update.Item.Soid);
			var fieldNames = new List<string>() { "MemberName", "MemberSoid", "CalledOn", "URL" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbAccountUsage.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveAccountUsage(dbAccountUsage);
			return resultList;
		}

		public CommonLayer.Data.Model.Analytics.AccountUsage Update(string userSoid, string userName, CommonLayer.Data.Model.Analytics.AccountUsage item)
		{
			var dbAccountUsage = GetAccountUsage(item.Soid);
			var fieldNames = new List<string>() { "MemberName", "MemberSoid", "CalledOn", "URL" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbAccountUsage.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveAccountUsage(dbAccountUsage);
			return GetAccountUsage(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Analytics.AccountUsageManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Analytics.AccountUsageManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Analytics.AccountUsageManager();
			mgr.Clear();
		}
	}
}
