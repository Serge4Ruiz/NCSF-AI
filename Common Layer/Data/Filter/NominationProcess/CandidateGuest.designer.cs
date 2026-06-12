using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class CandidateGuest : Model
	{
		public string CandidateSoid { set; get; }
		public string Relationship { set; get; }
		public string Meal { set; get; }
		public string Notes { set; get; }

	}
}
