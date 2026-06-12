using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.NominationProcess;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.DataAccessLayer.NominationProcess
{
	public partial class ApplicationManager
	{
		public IEnumerable<Application> GetApplicationList()
		{
			var db = new ApplicationDB();
			foreach (var application in db.GetDocuments())
				yield return application.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new ApplicationDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<Application> GetApplicationList(int pageSize, int pageNumber)
		{
			var db = new ApplicationDB();
			foreach (var application in db.GetDocuments(pageSize, pageNumber))
				yield return application.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Application> Search(CommonLayer.Data.Filter.NominationProcess.Application filter)
		{
			var db = new ApplicationDB();
			return db.Search(filter);
		}

		public Application GetApplication(string soid)
		{
			var db = new ApplicationDB();
			return db.GetApplication(soid);
		}

		public string SaveApplication(Application application, string userSoid, string userName)
		{
			var db = new ApplicationDB();
			return db.SaveApplication(application, userSoid, userName);
		}

		public void DeleteApplication(string soid)
		{
			var db = new ApplicationDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.NominationProcess.ApplicationDB();
			mgr.Clear();
		}
	}
}
