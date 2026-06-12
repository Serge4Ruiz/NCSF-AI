using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Serialization.Membership
{
	public partial class MemberReportFilter : Model
	{
		public string FieldName { set; get; }
		public string FieldValue { set; get; }
		public string RanBy { set; get; }
		public string FileName { set; get; }


		public MemberReportFilter() { }

		public MemberReportFilter(Data.Model.Membership.MemberReportFilter memberReportFilter)
		{
			Soid = memberReportFilter.Soid;
			CreatedOn = memberReportFilter.CreatedOn;
			FieldName = memberReportFilter.FieldName;
			FieldValue = memberReportFilter.FieldValue;
			RanBy = memberReportFilter.RanBy;
			FileName = memberReportFilter.FileName;

		}
	}
}
