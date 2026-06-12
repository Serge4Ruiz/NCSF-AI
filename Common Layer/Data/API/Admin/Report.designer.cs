using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Admin
{
	public partial class Report : Model
	{
		public string ReportType { set; get; }
		public string ReportSoid { set; get; }
		public string OriginatorName { set; get; }
		public string OriginatorSoid { set; get; }
		public string ReportFullName { set; get; }
		public int RecordCount { set; get; }


		public Report() { }

		public Report(Data.Model.Admin.Report report)
		{
			Soid = report.Soid;
			CreatedOn = report.CreatedOn;
			CreatedBy = report.CreatedBy;
			CreatedID = report.CreatedID;
			CreatedAt = report.CreatedAt;
			ReportType = report.ReportType;
			ReportSoid = report.ReportSoid;
			OriginatorName = report.OriginatorName;
			OriginatorSoid = report.OriginatorSoid;
			ReportFullName = report.ReportFullName;
			RecordCount = report.RecordCount;

		}
	}
}
