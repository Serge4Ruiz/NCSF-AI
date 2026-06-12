using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Communication;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.DataAccessLayer.Communication
{
	public partial class StudentEvaluationManager
	{
		public IEnumerable<StudentEvaluation> GetStudentEvaluationList()
		{
			var db = new StudentEvaluationDB();
			foreach (var studentEvaluation in db.GetDocuments())
				yield return studentEvaluation.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new StudentEvaluationDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<StudentEvaluation> GetStudentEvaluationList(int pageSize, int pageNumber)
		{
			var db = new StudentEvaluationDB();
			foreach (var studentEvaluation in db.GetDocuments(pageSize, pageNumber))
				yield return studentEvaluation.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.StudentEvaluation> Search(CommonLayer.Data.Filter.Communication.StudentEvaluation filter)
		{
			var db = new StudentEvaluationDB();
			return db.Search(filter);
		}

		public StudentEvaluation GetStudentEvaluation(string soid)
		{
			var db = new StudentEvaluationDB();
			return db.GetStudentEvaluation(soid);
		}

		public string SaveStudentEvaluation(StudentEvaluation studentEvaluation, string userSoid, string userName)
		{
			var db = new StudentEvaluationDB();
			return db.SaveStudentEvaluation(studentEvaluation, userSoid, userName);
		}

		public void DeleteStudentEvaluation(string soid)
		{
			var db = new StudentEvaluationDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Communication.StudentEvaluationDB();
			mgr.Clear();
		}
	}
}
