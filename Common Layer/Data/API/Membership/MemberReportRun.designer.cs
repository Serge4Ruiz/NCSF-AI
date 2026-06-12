using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class MemberReportRun : Model
	{


		public MemberReportRun() { }

		public MemberReportRun(Data.Model.Membership.MemberReportRun memberReportRun)
		{
			Soid = memberReportRun.Soid;
			CreatedOn = memberReportRun.CreatedOn;
			CreatedBy = memberReportRun.CreatedBy;
			CreatedID = memberReportRun.CreatedID;
			CreatedAt = memberReportRun.CreatedAt;

		}
	}
}
