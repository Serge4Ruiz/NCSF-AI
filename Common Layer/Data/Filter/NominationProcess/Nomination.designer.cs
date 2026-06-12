using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class Nomination : Model
	{
		public string SchoolSoid { set; get; }
		public string SchoolName { set; get; }
		public string SubmittedOn { set; get; }
		public string DocsSentOn { set; get; }
		public string CompletedOn { set; get; }
		public string RecommendedBy { set; get; }
		public string CounselorPhoneNumber { set; get; }
		public string CounselorEmailAddress { set; get; }
		public string SchoolTitle { set; get; }
		public string MasonicSponsor { set; get; }
		public string MasonName { set; get; }
		public string MasonPhoneNumber { set; get; }
		public string MasonicLodges { set; get; }
		public string MasonicTitles { set; get; }
		public string MasonicTie { set; get; }

	}
}
