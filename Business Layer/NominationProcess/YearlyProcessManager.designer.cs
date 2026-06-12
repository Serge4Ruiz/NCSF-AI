using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.BusinessLayer.NominationProcess
{
	public partial class YearlyProcessManager
	{
		public IEnumerable<YearlyProcess> GetYearlyProcessList()
		{
			var mgr = new ServiceLayer.NominationProcess.YearlyProcessManager();
			return mgr.GetYearlyProcessList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.NominationProcess.YearlyProcessManager();
			return mgr.GetDocumentCount();
		}

		public List<YearlyProcess> GetYearlyProcessList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetYearlyProcessList().ToList();
			var mgr = new ServiceLayer.NominationProcess.YearlyProcessManager();
			return mgr.GetYearlyProcessList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.YearlyProcess> Search(CommonLayer.Data.Filter.NominationProcess.YearlyProcess filter)
		{
			var mgr = new ServiceLayer.NominationProcess.YearlyProcessManager();
			return mgr.Search(filter);
		}

		public YearlyProcess GetYearlyProcess(string soid)
		{
			var mgr = new ServiceLayer.NominationProcess.YearlyProcessManager();
			return mgr.GetYearlyProcess(soid);
		}

		public string SaveYearlyProcess(YearlyProcess yearlyProcess)
		{
			var mgr = new ServiceLayer.NominationProcess.YearlyProcessManager();
			return mgr.SaveYearlyProcess(yearlyProcess);
		}

		public void DeleteYearlyProcess(string soid)
		{
			var mgr = new ServiceLayer.NominationProcess.YearlyProcessManager();
			mgr.DeleteYearlyProcess(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.NominationProcess.YearlyProcessManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "YearlyProcess", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.NominationProcess.YearlyProcess> update)
		{
			var resultList = new List<UpdateResult>();
			var dbYearlyProcess = GetYearlyProcess(update.Item.Soid);
			var fieldNames = new List<string>() { "Year", "NominationStartDate", "NominationEndDate", "ApplicationStartDate", "ApplicationEndDate", "SelectionPkgDueDate", "SelectionMtgDate", "InterviewPkgDueDate", "InvitationsDueDate", "InterviewDate", "DecisionMtgDate", "NotificationDueDate" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbYearlyProcess.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveYearlyProcess(dbYearlyProcess);
			return resultList;
		}

		public CommonLayer.Data.Model.NominationProcess.YearlyProcess Update(string userSoid, string userName, CommonLayer.Data.Model.NominationProcess.YearlyProcess item)
		{
			var dbYearlyProcess = GetYearlyProcess(item.Soid);
			var fieldNames = new List<string>() { "Year", "NominationStartDate", "NominationEndDate", "ApplicationStartDate", "ApplicationEndDate", "SelectionPkgDueDate", "SelectionMtgDate", "InterviewPkgDueDate", "InvitationsDueDate", "InterviewDate", "DecisionMtgDate", "NotificationDueDate" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbYearlyProcess.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveYearlyProcess(dbYearlyProcess);
			return GetYearlyProcess(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.NominationProcess.YearlyProcessManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.NominationProcess.YearlyProcessManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.NominationProcess.YearlyProcessManager();
			mgr.Clear();
		}
	}
}
