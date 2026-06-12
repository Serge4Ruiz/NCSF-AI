using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class MemberDocument : Model
	{
		public string DocumentSoid { set; get; }
		public string DocumentKey { set; get; }
		public string Name { set; get; }
		public DateTime? EmailedOn { set; get; }
		public DateTime? MailedOn { set; get; }
		public DateTime? Replied { set; get; }

	}
}
