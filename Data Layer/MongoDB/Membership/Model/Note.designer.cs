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
	public partial class Note : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string StudentSoid { set; get; }
		public string StudentName { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public string Content { set; get; }
		public bool Reviewed { set; get; }
		public string ReviewedBy { set; get; }
		public DateTime? ReviewedOn { set; get; }
		public string Comments { set; get; }

		#endregion

		public Note()
			: base()
		{
		}

		public Note(CommonLayer.Data.Model.Membership.Note note, string userSoid, string userName) : base(note)
		{
			if (note == null)
				return;
			if (note.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(note.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			StudentSoid = note.StudentSoid;
			StudentName = note.StudentName;
			AdvisorSoid = note.AdvisorSoid;
			AdvisorName = note.AdvisorName;
			Content = note.Content;
			Reviewed = note.Reviewed;
			ReviewedBy = note.ReviewedBy;
			ReviewedOn = note.ReviewedOn;
			Comments = note.Comments;

		}

		public CommonLayer.Data.Model.Membership.Note ToModel()
		{
			var note = new CommonLayer.Data.Model.Membership.Note();
			note.Soid = Id.ToString();
			foreach (var update in Updates)
				note.Updates.Add(update.ToModel());
			note.CreatedAt = CreatedAt;
			note.CreatedBy = CreatedBy;
			note.CreatedID = CreatedID;
			note.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				note.Modifications.Add(update.ToModel());
			note.StudentSoid = StudentSoid;
			note.StudentName = StudentName;
			note.AdvisorSoid = AdvisorSoid;
			note.AdvisorName = AdvisorName;
			note.Content = Content;
			note.Reviewed = Reviewed;
			note.ReviewedBy = ReviewedBy;
			note.ReviewedOn = ReviewedOn;
			note.Comments = Comments;

			return note;
		}
	}
}
