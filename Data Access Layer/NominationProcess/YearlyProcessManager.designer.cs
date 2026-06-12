using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.NominationProcess;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.DataAccessLayer.NominationProcess
{
	public partial class YearlyProcessManager
	{
		public IEnumerable<YearlyProcess> GetYearlyProcessList()
		{
			var db = new YearlyProcessDB();
			foreach (var yearlyProcess in db.GetDocuments())
				yield return yearlyProcess.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new YearlyProcessDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<YearlyProcess> GetYearlyProcessList(int pageSize, int pageNumber)
		{
			var db = new YearlyProcessDB();
			foreach (var yearlyProcess in db.GetDocuments(pageSize, pageNumber))
				yield return yearlyProcess.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.YearlyProcess> Search(CommonLayer.Data.Filter.NominationProcess.YearlyProcess filter)
		{
			var db = new YearlyProcessDB();
			return db.Search(filter);
		}

		public YearlyProcess GetYearlyProcess(string soid)
		{
			var db = new YearlyProcessDB();
			return db.GetYearlyProcess(soid);
		}

		public string SaveYearlyProcess(YearlyProcess yearlyProcess, string userSoid, string userName)
		{
			var db = new YearlyProcessDB();
			return db.SaveYearlyProcess(yearlyProcess, userSoid, userName);
		}

		public void DeleteYearlyProcess(string soid)
		{
			var db = new YearlyProcessDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.NominationProcess.YearlyProcessDB();
			mgr.Clear();
		}
	}
}
