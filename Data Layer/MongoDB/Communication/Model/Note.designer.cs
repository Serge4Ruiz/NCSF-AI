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
	public partial class Note : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public string AccountSoid { set; get; }
		public DateTime TakenOn { set; get; }
		public string Content { set; get; }

		#endregion

		public Note()
			: base()
		{
		}

		public Note(CommonLayer.Data.Model.Communication.Note note, string userSoid, string userName) : base(note)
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
			MemberSoid = note.MemberSoid;
			MemberName = note.MemberName;
			AccountSoid = note.AccountSoid;
			TakenOn = note.TakenOn;
			Content = note.Content;

		}

		public CommonLayer.Data.Model.Communication.Note ToModel()
		{
			var note = new CommonLayer.Data.Model.Communication.Note();
			note.Soid = Id.ToString();
			foreach (var update in Updates)
				note.Updates.Add(update.ToModel());
			note.CreatedAt = CreatedAt;
			note.CreatedBy = CreatedBy;
			note.CreatedID = CreatedID;
			note.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				note.Modifications.Add(update.ToModel());
			note.MemberSoid = MemberSoid;
			note.MemberName = MemberName;
			note.AccountSoid = AccountSoid;
			note.TakenOn = TakenOn;
			note.Content = Content;

			return note;
		}
	}
}
