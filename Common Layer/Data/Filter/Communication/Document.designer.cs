using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Communication
{
	public partial class Document : Model
	{
		public string DocumentBatchSoid { set; get; }
		public string MemberSoid { set; get; }
		public int? Year { set; get; }
		public string YearInCollege { set; get; }
		public string AdvisorSoid { set; get; }
		public string DocumentName { set; get; }
		public DateTime? MailedOn { set; get; }
		public DateTime? EmailedOn { set; get; }
		public string Content { set; get; }
		public string EmailSentSoid { set; get; }
		public DateTime? ViewedOn { set; get; }
		public DateTime? CompletedOn { set; get; }
		public DateTime? RepliedOn { set; get; }
		public DateTime? DueOn { set; get; }
		public string DueDate { set; get; }
		public Guid? Reference { set; get; }

	}
}
