using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class Note : Model
	{
		public string StudentSoid { set; get; }
		public string StudentName { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public string Content { set; get; }
		public bool? Reviewed { set; get; }
		public string ReviewedBy { set; get; }
		public DateTime? ReviewedOn { set; get; }
		public string Comments { set; get; }

	}
}
