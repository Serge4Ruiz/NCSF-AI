using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Communication
{
	public partial class EmailCommunication : Model
	{
		public string DocumentSoid { set; get; }
		public string Subject { set; get; }
		public string Body { set; get; }
		public DateTime? EmailedOn { set; get; }
		public DateTime? MailedOn { set; get; }
		public DateTime? ResponseDueOn { set; get; }
		public string Response { set; get; }

	}
}
