using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Communication;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.DataAccessLayer.Communication
{
	public partial class GraduateFormManager
	{
		public IEnumerable<GraduateForm> GetGraduateFormList()
		{
			var db = new GraduateFormDB();
			foreach (var graduateForm in db.GetDocuments())
				yield return graduateForm.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new GraduateFormDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<GraduateForm> GetGraduateFormList(int pageSize, int pageNumber)
		{
			var db = new GraduateFormDB();
			foreach (var graduateForm in db.GetDocuments(pageSize, pageNumber))
				yield return graduateForm.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.GraduateForm> Search(CommonLayer.Data.Filter.Communication.GraduateForm filter)
		{
			var db = new GraduateFormDB();
			return db.Search(filter);
		}

		public GraduateForm GetGraduateForm(string soid)
		{
			var db = new GraduateFormDB();
			return db.GetGraduateForm(soid);
		}

		public string SaveGraduateForm(GraduateForm graduateForm, string userSoid, string userName)
		{
			var db = new GraduateFormDB();
			return db.SaveGraduateForm(graduateForm, userSoid, userName);
		}

		public void DeleteGraduateForm(string soid)
		{
			var db = new GraduateFormDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Communication.GraduateFormDB();
			mgr.Clear();
		}
	}
}
