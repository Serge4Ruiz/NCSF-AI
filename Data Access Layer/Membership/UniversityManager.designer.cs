using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Membership;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.DataAccessLayer.Membership
{
	public partial class UniversityManager
	{
		public IEnumerable<University> GetUniversityList()
		{
			var db = new UniversityDB();
			foreach (var university in db.GetDocuments())
				yield return university.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new UniversityDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<University> GetUniversityList(int pageSize, int pageNumber)
		{
			var db = new UniversityDB();
			foreach (var university in db.GetDocuments(pageSize, pageNumber))
				yield return university.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.University> Search(CommonLayer.Data.Filter.Membership.University filter)
		{
			var db = new UniversityDB();
			return db.Search(filter);
		}

		public University GetUniversity(string soid)
		{
			var db = new UniversityDB();
			return db.GetUniversity(soid);
		}

		public string SaveUniversity(University university, string userSoid, string userName)
		{
			var db = new UniversityDB();
			return db.SaveUniversity(university, userSoid, userName);
		}

		public void DeleteUniversity(string soid)
		{
			var db = new UniversityDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Membership.UniversityDB();
			mgr.Clear();
		}
	}
}
