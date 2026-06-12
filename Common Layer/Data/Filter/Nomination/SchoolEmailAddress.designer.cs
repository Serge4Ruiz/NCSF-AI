using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Nomination
{
	public partial class SchoolEmailAddress : Model
	{
		public string Type { set; get; }
		public string Name { set; get; }
		public string Address { set; get; }
		public bool? Active { set; get; }
		public bool? Primary { set; get; }

	}
}
