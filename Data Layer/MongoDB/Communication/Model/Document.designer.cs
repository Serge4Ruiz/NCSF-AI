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
	public partial class Document : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string DocumentBatchSoid { set; get; }
		public string MemberSoid { set; get; }
		public int Year { set; get; }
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
		public Guid Reference { set; get; }

		#endregion

		public Document()
			: base()
		{
		}

		public Document(CommonLayer.Data.Model.Communication.Document document, string userSoid, string userName) : base(document)
		{
			if (document == null)
				return;
			if (document.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(document.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			DocumentBatchSoid = document.DocumentBatchSoid;
			MemberSoid = document.MemberSoid;
			Year = document.Year;
			YearInCollege = document.YearInCollege;
			AdvisorSoid = document.AdvisorSoid;
			DocumentName = document.DocumentName;
			MailedOn = document.MailedOn;
			EmailedOn = document.EmailedOn;
			Content = document.Content;
			EmailSentSoid = document.EmailSentSoid;
			ViewedOn = document.ViewedOn;
			CompletedOn = document.CompletedOn;
			RepliedOn = document.RepliedOn;
			DueOn = document.DueOn;
			DueDate = document.DueDate;
			Reference = document.Reference;

		}

		public CommonLayer.Data.Model.Communication.Document ToModel()
		{
			var document = new CommonLayer.Data.Model.Communication.Document();
			document.Soid = Id.ToString();
			foreach (var update in Updates)
				document.Updates.Add(update.ToModel());
			document.CreatedAt = CreatedAt;
			document.CreatedBy = CreatedBy;
			document.CreatedID = CreatedID;
			document.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				document.Modifications.Add(update.ToModel());
			document.DocumentBatchSoid = DocumentBatchSoid;
			document.MemberSoid = MemberSoid;
			document.Year = Year;
			document.YearInCollege = YearInCollege;
			document.AdvisorSoid = AdvisorSoid;
			document.DocumentName = DocumentName;
			document.MailedOn = MailedOn;
			document.EmailedOn = EmailedOn;
			document.Content = Content;
			document.EmailSentSoid = EmailSentSoid;
			document.ViewedOn = ViewedOn;
			document.CompletedOn = CompletedOn;
			document.RepliedOn = RepliedOn;
			document.DueOn = DueOn;
			document.DueDate = DueDate;
			document.Reference = Reference;

			return document;
		}
	}
}
