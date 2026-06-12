using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Communication
{
	public partial class TranscriptForm : Model
	{
		public string DocumentSoid { set; get; }
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public float? GPA { set; get; }
		public DateTime? SentOn { set; get; }
		public string Notes { set; get; }

	}
}
