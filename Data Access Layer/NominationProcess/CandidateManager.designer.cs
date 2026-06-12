using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.NominationProcess;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.DataAccessLayer.NominationProcess
{
	public partial class CandidateManager
	{
		public IEnumerable<Candidate> GetCandidateList()
		{
			var db = new CandidateDB();
			foreach (var candidate in db.GetDocuments())
				yield return candidate.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new CandidateDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<Candidate> GetCandidateList(int pageSize, int pageNumber)
		{
			var db = new CandidateDB();
			foreach (var candidate in db.GetDocuments(pageSize, pageNumber))
				yield return candidate.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Candidate> Search(CommonLayer.Data.Filter.NominationProcess.Candidate filter)
		{
			var db = new CandidateDB();
			return db.Search(filter);
		}

		public Candidate GetCandidate(string soid)
		{
			var db = new CandidateDB();
			return db.GetCandidate(soid);
		}

		public string SaveCandidate(Candidate candidate, string userSoid, string userName)
		{
			var db = new CandidateDB();
			return db.SaveCandidate(candidate, userSoid, userName);
		}

		public void DeleteCandidate(string soid)
		{
			var db = new CandidateDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.NominationProcess.CandidateDB();
			mgr.Clear();
		}
	}
}
