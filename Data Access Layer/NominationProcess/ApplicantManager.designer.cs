using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.NominationProcess;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.DataAccessLayer.NominationProcess
{
	public partial class ApplicantManager
	{
		public IEnumerable<Applicant> GetApplicantList()
		{
			var db = new ApplicantDB();
			foreach (var applicant in db.GetDocuments())
				yield return applicant.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new ApplicantDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<Applicant> GetApplicantList(int pageSize, int pageNumber)
		{
			var db = new ApplicantDB();
			foreach (var applicant in db.GetDocuments(pageSize, pageNumber))
				yield return applicant.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Applicant> Search(CommonLayer.Data.Filter.NominationProcess.Applicant filter)
		{
			var db = new ApplicantDB();
			return db.Search(filter);
		}

		public Applicant GetApplicant(string soid)
		{
			var db = new ApplicantDB();
			return db.GetApplicant(soid);
		}

		public string SaveApplicant(Applicant applicant, string userSoid, string userName)
		{
			var db = new ApplicantDB();
			return db.SaveApplicant(applicant, userSoid, userName);
		}

		public void DeleteApplicant(string soid)
		{
			var db = new ApplicantDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.NominationProcess.ApplicantDB();
			mgr.Clear();
		}
	}
}
