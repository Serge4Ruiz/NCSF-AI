using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.NominationProcess;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.DataAccessLayer.NominationProcess
{
	public partial class NominationManager
	{
		public IEnumerable<Nomination> GetNominationList()
		{
			var db = new NominationDB();
			foreach (var nomination in db.GetDocuments())
				yield return nomination.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new NominationDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<Nomination> GetNominationList(int pageSize, int pageNumber)
		{
			var db = new NominationDB();
			foreach (var nomination in db.GetDocuments(pageSize, pageNumber))
				yield return nomination.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Nomination> Search(CommonLayer.Data.Filter.NominationProcess.Nomination filter)
		{
			var db = new NominationDB();
			return db.Search(filter);
		}

		public Nomination GetNomination(string soid)
		{
			var db = new NominationDB();
			return db.GetNomination(soid);
		}

		public string SaveNomination(Nomination nomination, string userSoid, string userName)
		{
			var db = new NominationDB();
			return db.SaveNomination(nomination, userSoid, userName);
		}

		public void DeleteNomination(string soid)
		{
			var db = new NominationDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.NominationProcess.NominationDB();
			mgr.Clear();
		}
	}
}
