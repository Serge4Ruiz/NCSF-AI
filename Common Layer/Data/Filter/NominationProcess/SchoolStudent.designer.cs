using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class SchoolStudent : Model
	{
		public string NominationSoid { set; get; }
		public string MemberSoid { set; get; }
		public string FullName { set; get; }
		public string Status { set; get; }
		public int? YearInNCSF { set; get; }

	}
}
