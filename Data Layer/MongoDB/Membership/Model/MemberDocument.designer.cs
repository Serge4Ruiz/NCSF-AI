using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership.Model
{
	[BsonIgnoreExtraElements]
	public partial class MemberDocument : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string DocumentSoid { set; get; }
		public string DocumentKey { set; get; }
		public string Name { set; get; }
		public DateTime? EmailedOn { set; get; }
		public DateTime? MailedOn { set; get; }
		public DateTime? Replied { set; get; }

		#endregion

		public MemberDocument()
			: base()
		{
		}

		public MemberDocument(CommonLayer.Data.Model.Membership.MemberDocument memberDocument, string userSoid, string userName) : base(memberDocument)
		{
			if (memberDocument == null)
				return;
			if (memberDocument.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(memberDocument.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			DocumentSoid = memberDocument.DocumentSoid;
			DocumentKey = memberDocument.DocumentKey;
			Name = memberDocument.Name;
			EmailedOn = memberDocument.EmailedOn;
			MailedOn = memberDocument.MailedOn;
			Replied = memberDocument.Replied;

		}

		public CommonLayer.Data.Model.Membership.MemberDocument ToModel()
		{
			var memberDocument = new CommonLayer.Data.Model.Membership.MemberDocument();
			memberDocument.Soid = Id.ToString();
			foreach (var update in Updates)
				memberDocument.Updates.Add(update.ToModel());
			memberDocument.CreatedAt = CreatedAt;
			memberDocument.CreatedBy = CreatedBy;
			memberDocument.CreatedID = CreatedID;
			memberDocument.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				memberDocument.Modifications.Add(update.ToModel());
			memberDocument.DocumentSoid = DocumentSoid;
			memberDocument.DocumentKey = DocumentKey;
			memberDocument.Name = Name;
			memberDocument.EmailedOn = EmailedOn;
			memberDocument.MailedOn = MailedOn;
			memberDocument.Replied = Replied;

			return memberDocument;
		}
	}
}
