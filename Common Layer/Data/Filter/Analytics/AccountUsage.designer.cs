using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Analytics
{
	public partial class AccountUsage : Model
	{
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public DateTime? CalledOn { set; get; }
		public string URL { set; get; }

	}
}
