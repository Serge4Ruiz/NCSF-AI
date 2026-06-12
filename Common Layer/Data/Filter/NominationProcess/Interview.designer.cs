using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class Interview : Model
	{
		public float? MPG { set; get; }
		public float? FuelPrice { set; get; }
		public string MealChoices { set; get; }
		public int? TeamCount { set; get; }
		public string Notes { set; get; }
		public string StartTime { set; get; }

	}
}
