using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class MemberReportFilter : Model
	{
		public string FieldName { set; get; }
		public string FieldValue { set; get; }
		public string RanBy { set; get; }
		public string FileName { set; get; }

	}
}
