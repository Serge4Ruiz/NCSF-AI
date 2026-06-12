using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Admin
{
	public partial class Task : Model
	{
		public string OriginatorSoid { set; get; }
		public string OriginatorName { set; get; }
		public string AssigneeSoid { set; get; }
		public string AssigneeName { set; get; }
		public string Status { set; get; }
		public int? Priority { set; get; }
		public DateTime? UpdatedOn { set; get; }
		public DateTime? DueOn { set; get; }
		public string Category { set; get; }
		public string Tags { set; get; }
		public string Subject { set; get; }
		public string Description { set; get; }
		public string Resolution { set; get; }
		public string VersionFound { set; get; }
		public string VersionFixed { set; get; }

	}
}
