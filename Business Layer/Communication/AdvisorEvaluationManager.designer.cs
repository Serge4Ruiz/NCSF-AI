using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.BusinessLayer.Communication
{
	public partial class AdvisorEvaluationManager
	{
		public IEnumerable<AdvisorEvaluation> GetAdvisorEvaluationList()
		{
			var mgr = new ServiceLayer.Communication.AdvisorEvaluationManager();
			return mgr.GetAdvisorEvaluationList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Communication.AdvisorEvaluationManager();
			return mgr.GetDocumentCount();
		}

		public List<AdvisorEvaluation> GetAdvisorEvaluationList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetAdvisorEvaluationList().ToList();
			var mgr = new ServiceLayer.Communication.AdvisorEvaluationManager();
			return mgr.GetAdvisorEvaluationList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.AdvisorEvaluation> Search(CommonLayer.Data.Filter.Communication.AdvisorEvaluation filter)
		{
			var mgr = new ServiceLayer.Communication.AdvisorEvaluationManager();
			return mgr.Search(filter);
		}

		public AdvisorEvaluation GetAdvisorEvaluation(string soid)
		{
			var mgr = new ServiceLayer.Communication.AdvisorEvaluationManager();
			return mgr.GetAdvisorEvaluation(soid);
		}

		public string SaveAdvisorEvaluation(AdvisorEvaluation advisorEvaluation)
		{
			var mgr = new ServiceLayer.Communication.AdvisorEvaluationManager();
			return mgr.SaveAdvisorEvaluation(advisorEvaluation);
		}

		public void DeleteAdvisorEvaluation(string soid)
		{
			var mgr = new ServiceLayer.Communication.AdvisorEvaluationManager();
			mgr.DeleteAdvisorEvaluation(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Communication.AdvisorEvaluationManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "AdvisorEvaluation", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.AdvisorEvaluation> update)
		{
			var resultList = new List<UpdateResult>();
			var dbAdvisorEvaluation = GetAdvisorEvaluation(update.Item.Soid);
			var fieldNames = new List<string>() { "DocumentSoid", "StudentSoid", "StudentName", "AdvisorSoid", "AdvisorName", "Q1A", "Q1B", "Q1C", "Q1D", "Q1E", "Q1F", "Q2", "Q3", "Q3Note", "Q4", "Q4Note", "Q5", "Comments", "Notes" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbAdvisorEvaluation.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveAdvisorEvaluation(dbAdvisorEvaluation);
			return resultList;
		}

		public CommonLayer.Data.Model.Communication.AdvisorEvaluation Update(string userSoid, string userName, CommonLayer.Data.Model.Communication.AdvisorEvaluation item)
		{
			var dbAdvisorEvaluation = GetAdvisorEvaluation(item.Soid);
			var fieldNames = new List<string>() { "DocumentSoid", "StudentSoid", "StudentName", "AdvisorSoid", "AdvisorName", "Q1A", "Q1B", "Q1C", "Q1D", "Q1E", "Q1F", "Q2", "Q3", "Q3Note", "Q4", "Q4Note", "Q5", "Comments", "Notes" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbAdvisorEvaluation.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveAdvisorEvaluation(dbAdvisorEvaluation);
			return GetAdvisorEvaluation(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Communication.AdvisorEvaluationManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Communication.AdvisorEvaluationManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Communication.AdvisorEvaluationManager();
			mgr.Clear();
		}
	}
}
