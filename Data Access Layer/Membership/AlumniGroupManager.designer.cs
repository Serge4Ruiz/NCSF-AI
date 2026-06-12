using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Membership;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.DataAccessLayer.Membership
{
	public partial class AlumniGroupManager
	{
		public IEnumerable<AlumniGroup> GetAlumniGroupList()
		{
			var db = new AlumniGroupDB();
			foreach (var alumniGroup in db.GetDocuments())
				yield return alumniGroup.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new AlumniGroupDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<AlumniGroup> GetAlumniGroupList(int pageSize, int pageNumber)
		{
			var db = new AlumniGroupDB();
			foreach (var alumniGroup in db.GetDocuments(pageSize, pageNumber))
				yield return alumniGroup.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.AlumniGroup> Search(CommonLayer.Data.Filter.Membership.AlumniGroup filter)
		{
			var db = new AlumniGroupDB();
			return db.Search(filter);
		}

		public AlumniGroup GetAlumniGroup(string soid)
		{
			var db = new AlumniGroupDB();
			return db.GetAlumniGroup(soid);
		}

		public string SaveAlumniGroup(AlumniGroup alumniGroup, string userSoid, string userName)
		{
			var db = new AlumniGroupDB();
			return db.SaveAlumniGroup(alumniGroup, userSoid, userName);
		}

		public void DeleteAlumniGroup(string soid)
		{
			var db = new AlumniGroupDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Membership.AlumniGroupDB();
			mgr.Clear();
		}
	}
}
