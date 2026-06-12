using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class Note : Model
	{
		public string StudentSoid { set; get; }
		public string StudentName { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public string Content { set; get; }
		public bool Reviewed { set; get; }
		public string ReviewedBy { set; get; }
		public DateTime? ReviewedOn { set; get; }
		public string Comments { set; get; }


		public Note() { }

		public Note(Data.Model.Membership.Note note)
		{
			Soid = note.Soid;
			CreatedOn = note.CreatedOn;
			CreatedBy = note.CreatedBy;
			CreatedID = note.CreatedID;
			CreatedAt = note.CreatedAt;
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
	}
}
