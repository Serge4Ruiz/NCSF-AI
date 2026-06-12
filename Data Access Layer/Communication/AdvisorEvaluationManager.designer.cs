using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Communication;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.DataAccessLayer.Communication
{
	public partial class AdvisorEvaluationManager
	{
		public IEnumerable<AdvisorEvaluation> GetAdvisorEvaluationList()
		{
			var db = new AdvisorEvaluationDB();
			foreach (var advisorEvaluation in db.GetDocuments())
				yield return advisorEvaluation.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new AdvisorEvaluationDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<AdvisorEvaluation> GetAdvisorEvaluationList(int pageSize, int pageNumber)
		{
			var db = new AdvisorEvaluationDB();
			foreach (var advisorEvaluation in db.GetDocuments(pageSize, pageNumber))
				yield return advisorEvaluation.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.AdvisorEvaluation> Search(CommonLayer.Data.Filter.Communication.AdvisorEvaluation filter)
		{
			var db = new AdvisorEvaluationDB();
			return db.Search(filter);
		}

		public AdvisorEvaluation GetAdvisorEvaluation(string soid)
		{
			var db = new AdvisorEvaluationDB();
			return db.GetAdvisorEvaluation(soid);
		}

		public string SaveAdvisorEvaluation(AdvisorEvaluation advisorEvaluation, string userSoid, string userName)
		{
			var db = new AdvisorEvaluationDB();
			return db.SaveAdvisorEvaluation(advisorEvaluation, userSoid, userName);
		}

		public void DeleteAdvisorEvaluation(string soid)
		{
			var db = new AdvisorEvaluationDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Communication.AdvisorEvaluationDB();
			mgr.Clear();
		}
	}
}
