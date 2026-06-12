using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class AdvisorStudent : Model
	{
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public string PhoneNumber { set; get; }
		public string EmailAddress { set; get; }
		public string YearInCollege { set; get; }

	}
}
