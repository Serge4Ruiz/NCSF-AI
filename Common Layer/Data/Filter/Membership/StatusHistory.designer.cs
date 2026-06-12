using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class StatusHistory : Model
	{
		public string MemberSoid { set; get; }
		public DateTime? ChangedOn { set; get; }
		public string Status { set; get; }
		public string Notes { set; get; }

	}
}
