using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class Applicant : Model
	{
		public string LetterSentOn { set; get; }
		public string StartedOn { set; get; }
		public string SubmittedOn { set; get; }
		public string CompletedOn { set; get; }
		public string RejectedOn { set; get; }
		public string ApprovedOn { set; get; }
		public string Status { set; get; }
		public string DocumentSoid { set; get; }
		public string AgreedOn { set; get; }
		public string AgreedBy { set; get; }
		public bool? HasIRSReturn { set; get; }
		public bool? HasSatAct { set; get; }
		public bool? HasTranscript { set; get; }
		public bool? HasStatement { set; get; }
		public bool? HasPicture { set; get; }

	}
}
