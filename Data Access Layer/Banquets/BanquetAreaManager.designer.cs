using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Banquets;
using NCSF.Portal.CommonLayer.Data.Model.Banquets;

namespace NCSF.Portal.DataAccessLayer.Banquets
{
	public partial class BanquetAreaManager
	{
		public IEnumerable<BanquetArea> GetBanquetAreaList()
		{
			var db = new BanquetAreaDB();
			foreach (var banquetArea in db.GetDocuments())
				yield return banquetArea.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new BanquetAreaDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<BanquetArea> GetBanquetAreaList(int pageSize, int pageNumber)
		{
			var db = new BanquetAreaDB();
			foreach (var banquetArea in db.GetDocuments(pageSize, pageNumber))
				yield return banquetArea.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Banquets.BanquetArea> Search(CommonLayer.Data.Filter.Banquets.BanquetArea filter)
		{
			var db = new BanquetAreaDB();
			return db.Search(filter);
		}

		public BanquetArea GetBanquetArea(string soid)
		{
			var db = new BanquetAreaDB();
			return db.GetBanquetArea(soid);
		}

		public string SaveBanquetArea(BanquetArea banquetArea, string userSoid, string userName)
		{
			var db = new BanquetAreaDB();
			return db.SaveBanquetArea(banquetArea, userSoid, userName);
		}

		public void DeleteBanquetArea(string soid)
		{
			var db = new BanquetAreaDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Banquets.BanquetAreaDB();
			mgr.Clear();
		}
	}
}
