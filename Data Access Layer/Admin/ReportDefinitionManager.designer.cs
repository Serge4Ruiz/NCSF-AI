using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Admin;
using NCSF.Portal.CommonLayer.Data.Model.Admin;

namespace NCSF.Portal.DataAccessLayer.Admin
{
	public partial class ReportDefinitionManager
	{
		public IEnumerable<ReportDefinition> GetReportDefinitionList()
		{
			var db = new ReportDefinitionDB();
			foreach (var reportDefinition in db.GetDocuments())
				yield return reportDefinition.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new ReportDefinitionDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<ReportDefinition> GetReportDefinitionList(int pageSize, int pageNumber)
		{
			var db = new ReportDefinitionDB();
			foreach (var reportDefinition in db.GetDocuments(pageSize, pageNumber))
				yield return reportDefinition.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Admin.ReportDefinition> Search(CommonLayer.Data.Filter.Admin.ReportDefinition filter)
		{
			var db = new ReportDefinitionDB();
			return db.Search(filter);
		}

		public ReportDefinition GetReportDefinition(string soid)
		{
			var db = new ReportDefinitionDB();
			return db.GetReportDefinition(soid);
		}

		public string SaveReportDefinition(ReportDefinition reportDefinition, string userSoid, string userName)
		{
			var db = new ReportDefinitionDB();
			return db.SaveReportDefinition(reportDefinition, userSoid, userName);
		}

		public void DeleteReportDefinition(string soid)
		{
			var db = new ReportDefinitionDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Admin.ReportDefinitionDB();
			mgr.Clear();
		}
	}
}
