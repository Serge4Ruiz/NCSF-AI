using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Communication
{
	public partial class AdvisorEvaluation : Model
	{
		public string DocumentSoid { set; get; }
		public string StudentSoid { set; get; }
		public string StudentName { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public bool? Q1A { set; get; }
		public bool? Q1B { set; get; }
		public bool? Q1C { set; get; }
		public bool? Q1D { set; get; }
		public bool? Q1E { set; get; }
		public bool? Q1F { set; get; }
		public bool? Q2 { set; get; }
		public bool? Q3 { set; get; }
		public string Q3Note { set; get; }
		public bool? Q4 { set; get; }
		public string Q4Note { set; get; }
		public bool? Q5 { set; get; }
		public string Comments { set; get; }
		public string Notes { set; get; }

	}
}
