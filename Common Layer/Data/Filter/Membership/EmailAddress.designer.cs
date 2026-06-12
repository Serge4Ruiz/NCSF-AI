using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class EmailAddress : Model
	{
		public string Type { set; get; }
		public string Name { set; get; }
		public string Address { set; get; }
		public bool? Active { set; get; }
		public bool? Verified { set; get; }
		public bool? Primary { set; get; }
		public string Notes { set; get; }
		public string Error { set; get; }

	}
}
