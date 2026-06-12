using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class MemberChangeReviewer : Model
	{
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public DateTime? ReviewedOn { set; get; }

	}
}
