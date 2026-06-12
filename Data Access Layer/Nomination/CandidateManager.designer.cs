using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Nomination;
using NCSF.Portal.CommonLayer.Data.Model.Nomination;

namespace NCSF.Portal.DataAccessLayer.Nomination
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

		public IEnumerable<CommonLayer.Data.API.Nomination.Candidate> Search(CommonLayer.Data.Filter.Nomination.Candidate filter)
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
			var mgr = new DataLayer.MongoDB.Nomination.CandidateDB();
			mgr.Clear();
		}
	}
}
