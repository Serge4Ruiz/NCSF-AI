using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Admin
{
	public partial class ReportDefinition : Model
	{
		public string Name { set; get; }
		public string Path { set; get; }
		public DateTime? LastRunOn { set; get; }
		public DateTime? NextRunOn { set; get; }

	}
}
