using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class Candidate : Model
	{
		public string ApprovedOn { set; get; }
		public string AlternateOn { set; get; }
		public string RejectedOn { set; get; }
		public string Status { set; get; }
		public int? Slot { set; get; }
		public string InterviewerNames { set; get; }
		public string InterviewTime { set; get; }
		public float? Distance { set; get; }
		public float? TravelCost { set; get; }
		public float? Tolls { set; get; }
		public float? Hotel { set; get; }
		public float? Payment { set; get; }
		public string Meal { set; get; }
		public string Notes { set; get; }
		public bool? Present { set; get; }
		public string Decision { set; get; }

	}
}
