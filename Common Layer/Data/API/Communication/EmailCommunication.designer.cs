using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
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


		public EmailCommunication() { }

		public EmailCommunication(Data.Model.Communication.EmailCommunication emailCommunication)
		{
			Soid = emailCommunication.Soid;
			CreatedOn = emailCommunication.CreatedOn;
			CreatedBy = emailCommunication.CreatedBy;
			CreatedID = emailCommunication.CreatedID;
			CreatedAt = emailCommunication.CreatedAt;
			DocumentSoid = emailCommunication.DocumentSoid;
			Subject = emailCommunication.Subject;
			Body = emailCommunication.Body;
			EmailedOn = emailCommunication.EmailedOn;
			MailedOn = emailCommunication.MailedOn;
			ResponseDueOn = emailCommunication.ResponseDueOn;
			Response = emailCommunication.Response;

		}
	}
}
