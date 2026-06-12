using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Nomination;
using NCSF.Portal.CommonLayer.Data.Model.Nomination;

namespace NCSF.Portal.DataAccessLayer.Nomination
{
	public partial class ApplicationFieldManager
	{
		public IEnumerable<ApplicationField> GetApplicationFieldList()
		{
			var db = new ApplicationFieldDB();
			foreach (var applicationField in db.GetDocuments())
				yield return applicationField.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new ApplicationFieldDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<ApplicationField> GetApplicationFieldList(int pageSize, int pageNumber)
		{
			var db = new ApplicationFieldDB();
			foreach (var applicationField in db.GetDocuments(pageSize, pageNumber))
				yield return applicationField.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.ApplicationField> Search(CommonLayer.Data.Filter.Nomination.ApplicationField filter)
		{
			var db = new ApplicationFieldDB();
			return db.Search(filter);
		}

		public ApplicationField GetApplicationField(string soid)
		{
			var db = new ApplicationFieldDB();
			return db.GetApplicationField(soid);
		}

		public string SaveApplicationField(ApplicationField applicationField, string userSoid, string userName)
		{
			var db = new ApplicationFieldDB();
			return db.SaveApplicationField(applicationField, userSoid, userName);
		}

		public void DeleteApplicationField(string soid)
		{
			var db = new ApplicationFieldDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Nomination.ApplicationFieldDB();
			mgr.Clear();
		}
	}
}
