using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class YearlyProcess : Model
	{
		public int? Year { set; get; }
		public string NominationStartDate { set; get; }
		public string NominationEndDate { set; get; }
		public string ApplicationStartDate { set; get; }
		public string ApplicationEndDate { set; get; }
		public string SelectionPkgDueDate { set; get; }
		public string SelectionMtgDate { set; get; }
		public string InterviewPkgDueDate { set; get; }
		public string InvitationsDueDate { set; get; }
		public string InterviewDate { set; get; }
		public string DecisionMtgDate { set; get; }
		public string NotificationDueDate { set; get; }

	}
}
