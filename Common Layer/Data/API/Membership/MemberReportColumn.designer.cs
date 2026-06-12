using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class MemberReportColumn : Model
	{
		public string FieldName { set; get; }


		public MemberReportColumn() { }

		public MemberReportColumn(Data.Model.Membership.MemberReportColumn memberReportColumn)
		{
			Soid = memberReportColumn.Soid;
			CreatedOn = memberReportColumn.CreatedOn;
			CreatedBy = memberReportColumn.CreatedBy;
			CreatedID = memberReportColumn.CreatedID;
			CreatedAt = memberReportColumn.CreatedAt;
			FieldName = memberReportColumn.FieldName;

		}
	}
}
