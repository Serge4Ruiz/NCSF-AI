using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class Address : Model
	{
		public string BusinessName { set; get; }
		public string Type { set; get; }
		public string Street { set; get; }
		public string Line2 { set; get; }
		public string City { set; get; }
		public string State { set; get; }
		public string ZipCode { set; get; }
		public bool? Verified { set; get; }
		public bool? Active { set; get; }
		public bool? Primary { set; get; }
		public string Notes { set; get; }
		public string Error { set; get; }

	}
}
