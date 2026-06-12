using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Banquets;
using NCSF.Portal.CommonLayer.Data.Model.Banquets;

namespace NCSF.Portal.DataAccessLayer.Banquets
{
	public partial class BanquetProcessManager
	{
		public IEnumerable<BanquetProcess> GetBanquetProcessList()
		{
			var db = new BanquetProcessDB();
			foreach (var banquetProcess in db.GetDocuments())
				yield return banquetProcess.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new BanquetProcessDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<BanquetProcess> GetBanquetProcessList(int pageSize, int pageNumber)
		{
			var db = new BanquetProcessDB();
			foreach (var banquetProcess in db.GetDocuments(pageSize, pageNumber))
				yield return banquetProcess.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Banquets.BanquetProcess> Search(CommonLayer.Data.Filter.Banquets.BanquetProcess filter)
		{
			var db = new BanquetProcessDB();
			return db.Search(filter);
		}

		public BanquetProcess GetBanquetProcess(string soid)
		{
			var db = new BanquetProcessDB();
			return db.GetBanquetProcess(soid);
		}

		public string SaveBanquetProcess(BanquetProcess banquetProcess, string userSoid, string userName)
		{
			var db = new BanquetProcessDB();
			return db.SaveBanquetProcess(banquetProcess, userSoid, userName);
		}

		public void DeleteBanquetProcess(string soid)
		{
			var db = new BanquetProcessDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Banquets.BanquetProcessDB();
			mgr.Clear();
		}
	}
}
