using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class MemberDocument : Model
	{
		public string DocumentSoid { set; get; }
		public string DocumentKey { set; get; }
		public string Name { set; get; }
		public DateTime? EmailedOn { set; get; }
		public DateTime? MailedOn { set; get; }
		public DateTime? Replied { set; get; }


		public MemberDocument() { }

		public MemberDocument(Data.Model.Membership.MemberDocument memberDocument)
		{
			Soid = memberDocument.Soid;
			CreatedOn = memberDocument.CreatedOn;
			CreatedBy = memberDocument.CreatedBy;
			CreatedID = memberDocument.CreatedID;
			CreatedAt = memberDocument.CreatedAt;
			DocumentSoid = memberDocument.DocumentSoid;
			DocumentKey = memberDocument.DocumentKey;
			Name = memberDocument.Name;
			EmailedOn = memberDocument.EmailedOn;
			MailedOn = memberDocument.MailedOn;
			Replied = memberDocument.Replied;

		}
	}
}
