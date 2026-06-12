using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class InterviewSchedule : Model
	{
		public string InterviewTeamSoid { set; get; }
		public string InterviewTeamName { set; get; }
		public string CandidateSoid { set; get; }
		public string CandidateName { set; get; }
		public string Time { set; get; }
		public bool? Present { set; get; }
		public string Notes { set; get; }
		public int? Slot { set; get; }
		public float? GPA { set; get; }
		public int? Rank { set; get; }
		public int? Distance { set; get; }

	}
}
