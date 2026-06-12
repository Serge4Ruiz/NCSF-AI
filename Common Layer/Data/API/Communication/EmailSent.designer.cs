using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
{
	public partial class EmailSent : Model
	{
		public string To { set; get; }
		public string From { set; get; }
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public string Subject { set; get; }
		public string Body { set; get; }
		public DateTime SentOn { set; get; }
		public bool Sent { set; get; }
		public string Receipt { set; get; }
		public string Error { set; get; }
		public bool Handled { set; get; }
		public int? RelatedSoid { set; get; }


		public EmailSent() { }

		public EmailSent(Data.Model.Communication.EmailSent emailSent)
		{
			Soid = emailSent.Soid;
			CreatedOn = emailSent.CreatedOn;
			CreatedBy = emailSent.CreatedBy;
			CreatedID = emailSent.CreatedID;
			CreatedAt = emailSent.CreatedAt;
			To = emailSent.To;
			From = emailSent.From;
			MemberName = emailSent.MemberName;
			MemberSoid = emailSent.MemberSoid;
			Subject = emailSent.Subject;
			Body = emailSent.Body;
			SentOn = emailSent.SentOn;
			Sent = emailSent.Sent;
			Receipt = emailSent.Receipt;
			Error = emailSent.Error;
			Handled = emailSent.Handled;
			RelatedSoid = emailSent.RelatedSoid;

		}
	}
}
