using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class AdvisorStudentTranscript : Model
	{
		public string GPA { set; get; }
		public string PeriodStart { set; get; }
		public string PeriodEnd { set; get; }
		public string ReportedOn { set; get; }
		public string Comment { set; get; }

	}
}
