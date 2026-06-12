using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Communication
{
	public partial class DocumentBatch : Model
	{
		public string DocumentTypeSoid { set; get; }
		public int? Year { set; get; }
		public string BatchName { set; get; }
		public DateTime? ScheduledOn { set; get; }
		public DateTime? HandledOn { set; get; }
		public string Notes { set; get; }

	}
}
