using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Serialization.Membership
{
	public partial class MemberReport : Model
	{
		public string Name { set; get; }
		public string Description { set; get; }
		public int FilterFieldsCount { set; get; }
		public int FilterColumnsCount { set; get; }
		public int FilterRunsCount { set; get; }


		public MemberReport() { }

		public MemberReport(Data.Model.Membership.MemberReport memberReport)
		{
			Soid = memberReport.Soid;
			CreatedOn = memberReport.CreatedOn;
			Name = memberReport.Name;
			Description = memberReport.Description;
			FilterFieldsCount = memberReport.FilterFields.Count();
			FilterColumnsCount = memberReport.FilterColumns.Count();
			FilterRunsCount = memberReport.FilterRuns.Count();

		}
	}
}
