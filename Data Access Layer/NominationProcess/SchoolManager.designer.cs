using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.NominationProcess;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.DataAccessLayer.NominationProcess
{
	public partial class SchoolManager
	{
		public IEnumerable<School> GetSchoolList()
		{
			var db = new SchoolDB();
			foreach (var school in db.GetDocuments())
				yield return school.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new SchoolDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<School> GetSchoolList(int pageSize, int pageNumber)
		{
			var db = new SchoolDB();
			foreach (var school in db.GetDocuments(pageSize, pageNumber))
				yield return school.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.School> Search(CommonLayer.Data.Filter.NominationProcess.School filter)
		{
			var db = new SchoolDB();
			return db.Search(filter);
		}

		public School GetSchool(string soid)
		{
			var db = new SchoolDB();
			return db.GetSchool(soid);
		}

		public string SaveSchool(School school, string userSoid, string userName)
		{
			var db = new SchoolDB();
			return db.SaveSchool(school, userSoid, userName);
		}

		public void DeleteSchool(string soid)
		{
			var db = new SchoolDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.NominationProcess.SchoolDB();
			mgr.Clear();
		}
	}
}
