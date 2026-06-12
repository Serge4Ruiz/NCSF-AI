using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class Interviewer : Model
	{
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public bool? IsTrustee { set; get; }
		public bool? IsAdvisor { set; get; }
		public string InterviewTeamSoid { set; get; }
		public string Meal { set; get; }
		public string Notes { set; get; }

	}
}
