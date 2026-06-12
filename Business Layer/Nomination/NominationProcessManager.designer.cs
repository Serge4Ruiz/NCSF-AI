using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Nomination;

namespace NCSF.Portal.BusinessLayer.Nomination
{
	public partial class NominationProcessManager
	{
		public IEnumerable<NominationProcess> GetNominationProcessList()
		{
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			return mgr.GetNominationProcessList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			return mgr.GetDocumentCount();
		}

		public List<NominationProcess> GetNominationProcessList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetNominationProcessList().ToList();
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			return mgr.GetNominationProcessList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.NominationProcess> Search(CommonLayer.Data.Filter.Nomination.NominationProcess filter)
		{
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			return mgr.Search(filter);
		}

		public NominationProcess GetNominationProcess(string soid)
		{
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			return mgr.GetNominationProcess(soid);
		}

		public string SaveNominationProcess(NominationProcess nominationProcess)
		{
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			return mgr.SaveNominationProcess(nominationProcess);
		}

		public void DeleteNominationProcess(string soid)
		{
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			mgr.DeleteNominationProcess(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "NominationProcess", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Nomination.NominationProcess> update)
		{
			var resultList = new List<UpdateResult>();
			var dbNominationProcess = GetNominationProcess(update.Item.Soid);
			var fieldNames = new List<string>() { "Year", "NominationStartOn", "NominationStartDate", "NominationEndOn", "NominationEndDate", "ApplicationStartOn", "ApplicationStartDate", "ApplicationEndOn", "ApplicationEndDate", "SelectionPkgDueOn", "SelectionPkgDueDate", "SelectionMtgOn", "SelectionMtgDate", "InterviewPkgDueOn", "InterviewPkgDueDate", "InvitationsDueOn", "InvitationsDueDate", "InterviewOn", "InterviewDate", "DecisionMtgOn", "DecisionMtgDate", "NotificationDueOn", "NotificationDueDate" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbNominationProcess.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveNominationProcess(dbNominationProcess);
			return resultList;
		}

		public CommonLayer.Data.Model.Nomination.NominationProcess Update(string userSoid, string userName, CommonLayer.Data.Model.Nomination.NominationProcess item)
		{
			var dbNominationProcess = GetNominationProcess(item.Soid);
			var fieldNames = new List<string>() { "Year", "NominationStartOn", "NominationStartDate", "NominationEndOn", "NominationEndDate", "ApplicationStartOn", "ApplicationStartDate", "ApplicationEndOn", "ApplicationEndDate", "SelectionPkgDueOn", "SelectionPkgDueDate", "SelectionMtgOn", "SelectionMtgDate", "InterviewPkgDueOn", "InterviewPkgDueDate", "InvitationsDueOn", "InvitationsDueDate", "InterviewOn", "InterviewDate", "DecisionMtgOn", "DecisionMtgDate", "NotificationDueOn", "NotificationDueDate" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbNominationProcess.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveNominationProcess(dbNominationProcess);
			return GetNominationProcess(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			mgr.Clear();
		}
	}
}
