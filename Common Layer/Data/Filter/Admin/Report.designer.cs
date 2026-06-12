using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Admin
{
	public partial class Report : Model
	{
		public string ReportType { set; get; }
		public string ReportSoid { set; get; }
		public string OriginatorName { set; get; }
		public string OriginatorSoid { set; get; }
		public string ReportFullName { set; get; }
		public int? RecordCount { set; get; }

	}
}
