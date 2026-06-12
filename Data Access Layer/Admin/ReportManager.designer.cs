using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Admin;
using NCSF.Portal.CommonLayer.Data.Model.Admin;

namespace NCSF.Portal.DataAccessLayer.Admin
{
	public partial class ReportManager
	{
		public IEnumerable<Report> GetReportList()
		{
			var db = new ReportDB();
			foreach (var report in db.GetDocuments())
				yield return report.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new ReportDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<Report> GetReportList(int pageSize, int pageNumber)
		{
			var db = new ReportDB();
			foreach (var report in db.GetDocuments(pageSize, pageNumber))
				yield return report.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Admin.Report> Search(CommonLayer.Data.Filter.Admin.Report filter)
		{
			var db = new ReportDB();
			return db.Search(filter);
		}

		public Report GetReport(string soid)
		{
			var db = new ReportDB();
			return db.GetReport(soid);
		}

		public string SaveReport(Report report, string userSoid, string userName)
		{
			var db = new ReportDB();
			return db.SaveReport(report, userSoid, userName);
		}

		public void DeleteReport(string soid)
		{
			var db = new ReportDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Admin.ReportDB();
			mgr.Clear();
		}
	}
}
