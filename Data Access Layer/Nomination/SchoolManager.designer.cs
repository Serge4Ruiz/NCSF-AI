using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Nomination;
using NCSF.Portal.CommonLayer.Data.Model.Nomination;

namespace NCSF.Portal.DataAccessLayer.Nomination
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

		public IEnumerable<CommonLayer.Data.API.Nomination.School> Search(CommonLayer.Data.Filter.Nomination.School filter)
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
			var mgr = new DataLayer.MongoDB.Nomination.SchoolDB();
			mgr.Clear();
		}
	}
}
