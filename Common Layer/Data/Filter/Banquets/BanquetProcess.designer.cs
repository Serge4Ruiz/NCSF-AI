using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Banquets
{
	public partial class BanquetProcess : Model
	{
		public int? Year { set; get; }
		public DateTime? PlanningDueOn { set; get; }
		public string NotificationNote { set; get; }
		public string EmailNote { set; get; }

	}
}
