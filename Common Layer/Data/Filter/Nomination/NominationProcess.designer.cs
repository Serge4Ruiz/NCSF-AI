using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Nomination
{
	public partial class NominationProcess : Model
	{
		public int? Year { set; get; }
		public DateTime? NominationStartOn { set; get; }
		public string NominationStartDate { set; get; }
		public DateTime? NominationEndOn { set; get; }
		public string NominationEndDate { set; get; }
		public DateTime? ApplicationStartOn { set; get; }
		public string ApplicationStartDate { set; get; }
		public DateTime? ApplicationEndOn { set; get; }
		public string ApplicationEndDate { set; get; }
		public DateTime? SelectionPkgDueOn { set; get; }
		public string SelectionPkgDueDate { set; get; }
		public DateTime? SelectionMtgOn { set; get; }
		public string SelectionMtgDate { set; get; }
		public DateTime? InterviewPkgDueOn { set; get; }
		public string InterviewPkgDueDate { set; get; }
		public DateTime? InvitationsDueOn { set; get; }
		public string InvitationsDueDate { set; get; }
		public DateTime? InterviewOn { set; get; }
		public string InterviewDate { set; get; }
		public DateTime? DecisionMtgOn { set; get; }
		public string DecisionMtgDate { set; get; }
		public DateTime? NotificationDueOn { set; get; }
		public string NotificationDueDate { set; get; }

	}
}
