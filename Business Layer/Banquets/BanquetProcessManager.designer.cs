using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Banquets;

namespace NCSF.Portal.BusinessLayer.Banquets
{
	public partial class BanquetProcessManager
	{
		public IEnumerable<BanquetProcess> GetBanquetProcessList()
		{
			var mgr = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgr.GetBanquetProcessList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgr.GetDocumentCount();
		}

		public List<BanquetProcess> GetBanquetProcessList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetBanquetProcessList().ToList();
			var mgr = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgr.GetBanquetProcessList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Banquets.BanquetProcess> Search(CommonLayer.Data.Filter.Banquets.BanquetProcess filter)
		{
			var mgr = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgr.Search(filter);
		}

		public BanquetProcess GetBanquetProcess(string soid)
		{
			var mgr = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgr.GetBanquetProcess(soid);
		}

		public string SaveBanquetProcess(BanquetProcess banquetProcess)
		{
			var mgr = new ServiceLayer.Banquets.BanquetProcessManager();
			return mgr.SaveBanquetProcess(banquetProcess);
		}

		public void DeleteBanquetProcess(string soid)
		{
			var mgr = new ServiceLayer.Banquets.BanquetProcessManager();
			mgr.DeleteBanquetProcess(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Banquets.BanquetProcessManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "BanquetProcess", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Banquets.BanquetProcess> update)
		{
			var resultList = new List<UpdateResult>();
			var dbBanquetProcess = GetBanquetProcess(update.Item.Soid);
			var fieldNames = new List<string>() { "Year", "PlanningDueOn", "NotificationNote", "EmailNote" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbBanquetProcess.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveBanquetProcess(dbBanquetProcess);
			return resultList;
		}

		public CommonLayer.Data.Model.Banquets.BanquetProcess Update(string userSoid, string userName, CommonLayer.Data.Model.Banquets.BanquetProcess item)
		{
			var dbBanquetProcess = GetBanquetProcess(item.Soid);
			var fieldNames = new List<string>() { "Year", "PlanningDueOn", "NotificationNote", "EmailNote" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbBanquetProcess.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveBanquetProcess(dbBanquetProcess);
			return GetBanquetProcess(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Banquets.BanquetProcessManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Banquets.BanquetProcessManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Banquets.BanquetProcessManager();
			mgr.Clear();
		}
	}
}
