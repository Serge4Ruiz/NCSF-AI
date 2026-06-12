using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class MemberCheck : Model
	{
		public string CheckSoid { set; get; }
		public float? Amount { set; get; }
		public string CheckNumber { set; get; }
		public DateTime? PrintedOn { set; get; }

	}
}
