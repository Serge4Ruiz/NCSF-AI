using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class Probation : Model
	{
		public string StudentSoid { set; get; }
		public DateTime? StartedOn { set; get; }
		public DateTime? FinishedOn { set; get; }
		public string Reason { set; get; }
		public string Comments { set; get; }

	}
}
