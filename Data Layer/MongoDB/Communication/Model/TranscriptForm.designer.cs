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
	public partial class TranscriptForm : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string DocumentSoid { set; get; }
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public float GPA { set; get; }
		public DateTime? SentOn { set; get; }
		public string Notes { set; get; }

		#endregion

		public TranscriptForm()
			: base()
		{
		}

		public TranscriptForm(CommonLayer.Data.Model.Communication.TranscriptForm transcriptForm, string userSoid, string userName) : base(transcriptForm)
		{
			if (transcriptForm == null)
				return;
			if (transcriptForm.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(transcriptForm.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			DocumentSoid = transcriptForm.DocumentSoid;
			MemberSoid = transcriptForm.MemberSoid;
			MemberName = transcriptForm.MemberName;
			GPA = transcriptForm.GPA;
			SentOn = transcriptForm.SentOn;
			Notes = transcriptForm.Notes;

		}

		public CommonLayer.Data.Model.Communication.TranscriptForm ToModel()
		{
			var transcriptForm = new CommonLayer.Data.Model.Communication.TranscriptForm();
			transcriptForm.Soid = Id.ToString();
			foreach (var update in Updates)
				transcriptForm.Updates.Add(update.ToModel());
			transcriptForm.CreatedAt = CreatedAt;
			transcriptForm.CreatedBy = CreatedBy;
			transcriptForm.CreatedID = CreatedID;
			transcriptForm.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				transcriptForm.Modifications.Add(update.ToModel());
			transcriptForm.DocumentSoid = DocumentSoid;
			transcriptForm.MemberSoid = MemberSoid;
			transcriptForm.MemberName = MemberName;
			transcriptForm.GPA = GPA;
			transcriptForm.SentOn = SentOn;
			transcriptForm.Notes = Notes;

			return transcriptForm;
		}
	}
}
