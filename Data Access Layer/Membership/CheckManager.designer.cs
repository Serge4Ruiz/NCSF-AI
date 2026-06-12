using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Membership;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.DataAccessLayer.Membership
{
	public partial class CheckManager
	{
		public IEnumerable<Check> GetCheckList()
		{
			var db = new CheckDB();
			foreach (var check in db.GetDocuments())
				yield return check.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new CheckDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<Check> GetCheckList(int pageSize, int pageNumber)
		{
			var db = new CheckDB();
			foreach (var check in db.GetDocuments(pageSize, pageNumber))
				yield return check.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.Check> Search(CommonLayer.Data.Filter.Membership.Check filter)
		{
			var db = new CheckDB();
			return db.Search(filter);
		}

		public Check GetCheck(string soid)
		{
			var db = new CheckDB();
			return db.GetCheck(soid);
		}

		public string SaveCheck(Check check, string userSoid, string userName)
		{
			var db = new CheckDB();
			return db.SaveCheck(check, userSoid, userName);
		}

		public void DeleteCheck(string soid)
		{
			var db = new CheckDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Membership.CheckDB();
			mgr.Clear();
		}
	}
}
