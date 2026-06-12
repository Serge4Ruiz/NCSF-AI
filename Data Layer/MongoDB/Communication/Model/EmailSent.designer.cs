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
	public partial class EmailSent : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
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

		#endregion

		public EmailSent()
			: base()
		{
		}

		public EmailSent(CommonLayer.Data.Model.Communication.EmailSent emailSent, string userSoid, string userName) : base(emailSent)
		{
			if (emailSent == null)
				return;
			if (emailSent.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(emailSent.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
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

		public CommonLayer.Data.Model.Communication.EmailSent ToModel()
		{
			var emailSent = new CommonLayer.Data.Model.Communication.EmailSent();
			emailSent.Soid = Id.ToString();
			foreach (var update in Updates)
				emailSent.Updates.Add(update.ToModel());
			emailSent.CreatedAt = CreatedAt;
			emailSent.CreatedBy = CreatedBy;
			emailSent.CreatedID = CreatedID;
			emailSent.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				emailSent.Modifications.Add(update.ToModel());
			emailSent.To = To;
			emailSent.From = From;
			emailSent.MemberName = MemberName;
			emailSent.MemberSoid = MemberSoid;
			emailSent.Subject = Subject;
			emailSent.Body = Body;
			emailSent.SentOn = SentOn;
			emailSent.Sent = Sent;
			emailSent.Receipt = Receipt;
			emailSent.Error = Error;
			emailSent.Handled = Handled;
			emailSent.RelatedSoid = RelatedSoid;

			return emailSent;
		}
	}
}
