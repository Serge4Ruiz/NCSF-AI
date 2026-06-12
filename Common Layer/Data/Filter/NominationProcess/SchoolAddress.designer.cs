using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class SchoolAddress : Model
	{
		public string Type { set; get; }
		public string Street { set; get; }
		public string Line2 { set; get; }
		public string City { set; get; }
		public string State { set; get; }
		public string Zip { set; get; }
		public string ZipCode { set; get; }
		public bool? Active { set; get; }
		public bool? Primary { set; get; }

	}
}
