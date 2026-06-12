using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
{
	public partial class Note : Model
	{
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public string AccountSoid { set; get; }
		public DateTime TakenOn { set; get; }
		public string Content { set; get; }


		public Note() { }

		public Note(Data.Model.Communication.Note note)
		{
			Soid = note.Soid;
			CreatedOn = note.CreatedOn;
			CreatedBy = note.CreatedBy;
			CreatedID = note.CreatedID;
			CreatedAt = note.CreatedAt;
			MemberSoid = note.MemberSoid;
			MemberName = note.MemberName;
			AccountSoid = note.AccountSoid;
			TakenOn = note.TakenOn;
			Content = note.Content;

		}
	}
}
