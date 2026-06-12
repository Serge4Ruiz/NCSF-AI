using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Communication
{
	public partial class EmailSent : Model
	{
		public string To { set; get; }
		public string From { set; get; }
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public string Subject { set; get; }
		public string Body { set; get; }
		public DateTime? SentOn { set; get; }
		public bool? Sent { set; get; }
		public string Receipt { set; get; }
		public string Error { set; get; }
		public bool? Handled { set; get; }
		public int? RelatedSoid { set; get; }

	}
}
