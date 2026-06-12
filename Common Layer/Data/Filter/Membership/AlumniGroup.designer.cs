using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class AlumniGroup : Model
	{
		public int? Year { set; get; }
		public int? Order { set; get; }
		public string GroupName { set; get; }
		public int? CheckCount { set; get; }
		public float? CheckAmount { set; get; }

	}
}
