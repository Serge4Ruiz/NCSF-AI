using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class ApplicationFamily : Model
	{
		public string ParentMaritalStatus { set; get; }
		public float? JointAGI { set; get; }
		public float? MoIncWelfare { set; get; }
		public float? MoIncAFDC { set; get; }
		public float? MoIncPension { set; get; }
		public float? MoIncInvestments { set; get; }
		public float? MoIncWorkerComp { set; get; }
		public float? MoIncChildSupport { set; get; }
		public float? MoIncOther { set; get; }
		public string MoInOtherDetail { set; get; }
		public string HomeStatus { set; get; }
		public string RentOrOwn { set; get; }
		public float? HomeValue { set; get; }
		public float? Mortgage { set; get; }
		public float? YearlyContribution { set; get; }
		public string NeedComment { set; get; }

	}
}
