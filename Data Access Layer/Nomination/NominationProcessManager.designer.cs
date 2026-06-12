using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Nomination;
using NCSF.Portal.CommonLayer.Data.Model.Nomination;

namespace NCSF.Portal.DataAccessLayer.Nomination
{
	public partial class NominationProcessManager
	{
		public IEnumerable<NominationProcess> GetNominationProcessList()
		{
			var db = new NominationProcessDB();
			foreach (var nominationProcess in db.GetDocuments())
				yield return nominationProcess.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new NominationProcessDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<NominationProcess> GetNominationProcessList(int pageSize, int pageNumber)
		{
			var db = new NominationProcessDB();
			foreach (var nominationProcess in db.GetDocuments(pageSize, pageNumber))
				yield return nominationProcess.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.NominationProcess> Search(CommonLayer.Data.Filter.Nomination.NominationProcess filter)
		{
			var db = new NominationProcessDB();
			return db.Search(filter);
		}

		public NominationProcess GetNominationProcess(string soid)
		{
			var db = new NominationProcessDB();
			return db.GetNominationProcess(soid);
		}

		public string SaveNominationProcess(NominationProcess nominationProcess, string userSoid, string userName)
		{
			var db = new NominationProcessDB();
			return db.SaveNominationProcess(nominationProcess, userSoid, userName);
		}

		public void DeleteNominationProcess(string soid)
		{
			var db = new NominationProcessDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Nomination.NominationProcessDB();
			mgr.Clear();
		}
	}
}
