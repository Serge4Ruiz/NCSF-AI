using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication.Model
{
	[BsonIgnoreExtraElements]
	public partial class EmailCommunication : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string DocumentSoid { set; get; }
		public string Subject { set; get; }
		public string Body { set; get; }
		public DateTime? EmailedOn { set; get; }
		public DateTime? MailedOn { set; get; }
		public DateTime? ResponseDueOn { set; get; }
		public string Response { set; get; }

		#endregion

		public EmailCommunication()
			: base()
		{
		}

		public EmailCommunication(CommonLayer.Data.Model.Communication.EmailCommunication emailCommunication, string userSoid, string userName) : base(emailCommunication)
		{
			if (emailCommunication == null)
				return;
			if (emailCommunication.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(emailCommunication.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			DocumentSoid = emailCommunication.DocumentSoid;
			Subject = emailCommunication.Subject;
			Body = emailCommunication.Body;
			EmailedOn = emailCommunication.EmailedOn;
			MailedOn = emailCommunication.MailedOn;
			ResponseDueOn = emailCommunication.ResponseDueOn;
			Response = emailCommunication.Response;

		}

		public CommonLayer.Data.Model.Communication.EmailCommunication ToModel()
		{
			var emailCommunication = new CommonLayer.Data.Model.Communication.EmailCommunication();
			emailCommunication.Soid = Id.ToString();
			foreach (var update in Updates)
				emailCommunication.Updates.Add(update.ToModel());
			emailCommunication.CreatedAt = CreatedAt;
			emailCommunication.CreatedBy = CreatedBy;
			emailCommunication.CreatedID = CreatedID;
			emailCommunication.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				emailCommunication.Modifications.Add(update.ToModel());
			emailCommunication.DocumentSoid = DocumentSoid;
			emailCommunication.Subject = Subject;
			emailCommunication.Body = Body;
			emailCommunication.EmailedOn = EmailedOn;
			emailCommunication.MailedOn = MailedOn;
			emailCommunication.ResponseDueOn = ResponseDueOn;
			emailCommunication.Response = Response;

			return emailCommunication;
		}
	}
}
