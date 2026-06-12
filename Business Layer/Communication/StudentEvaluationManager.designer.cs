using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.BusinessLayer.Communication
{
	public partial class StudentEvaluationManager
	{
		public IEnumerable<StudentEvaluation> GetStudentEvaluationList()
		{
			var mgr = new ServiceLayer.Communication.StudentEvaluationManager();
			return mgr.GetStudentEvaluationList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Communication.StudentEvaluationManager();
			return mgr.GetDocumentCount();
		}

		public List<StudentEvaluation> GetStudentEvaluationList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetStudentEvaluationList().ToList();
			var mgr = new ServiceLayer.Communication.StudentEvaluationManager();
			return mgr.GetStudentEvaluationList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.StudentEvaluation> Search(CommonLayer.Data.Filter.Communication.StudentEvaluation filter)
		{
			var mgr = new ServiceLayer.Communication.StudentEvaluationManager();
			return mgr.Search(filter);
		}

		public StudentEvaluation GetStudentEvaluation(string soid)
		{
			var mgr = new ServiceLayer.Communication.StudentEvaluationManager();
			return mgr.GetStudentEvaluation(soid);
		}

		public string SaveStudentEvaluation(StudentEvaluation studentEvaluation)
		{
			var mgr = new ServiceLayer.Communication.StudentEvaluationManager();
			return mgr.SaveStudentEvaluation(studentEvaluation);
		}

		public void DeleteStudentEvaluation(string soid)
		{
			var mgr = new ServiceLayer.Communication.StudentEvaluationManager();
			mgr.DeleteStudentEvaluation(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Communication.StudentEvaluationManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "StudentEvaluation", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.StudentEvaluation> update)
		{
			var resultList = new List<UpdateResult>();
			var dbStudentEvaluation = GetStudentEvaluation(update.Item.Soid);
			var fieldNames = new List<string>() { "DocumentSoid", "AdvisorSoid", "AdvisorName", "StudentSoid", "StudentName", "Communication", "CommunicationNotes", "Achievements", "AchievementsNotes", "LeadershipRoles", "WorkRoles", "Renewal", "RenewalNote", "NextYearAdvisor" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbStudentEvaluation.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveStudentEvaluation(dbStudentEvaluation);
			return resultList;
		}

		public CommonLayer.Data.Model.Communication.StudentEvaluation Update(string userSoid, string userName, CommonLayer.Data.Model.Communication.StudentEvaluation item)
		{
			var dbStudentEvaluation = GetStudentEvaluation(item.Soid);
			var fieldNames = new List<string>() { "DocumentSoid", "AdvisorSoid", "AdvisorName", "StudentSoid", "StudentName", "Communication", "CommunicationNotes", "Achievements", "AchievementsNotes", "LeadershipRoles", "WorkRoles", "Renewal", "RenewalNote", "NextYearAdvisor" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbStudentEvaluation.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveStudentEvaluation(dbStudentEvaluation);
			return GetStudentEvaluation(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Communication.StudentEvaluationManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Communication.StudentEvaluationManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Communication.StudentEvaluationManager();
			mgr.Clear();
		}
	}
}
