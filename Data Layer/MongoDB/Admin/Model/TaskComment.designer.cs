using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Admin.Model
{
	[BsonIgnoreExtraElements]
	public partial class TaskComment : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string AuthorSoid { set; get; }
		public string AuthorName { set; get; }
		public string Content { set; get; }

		#endregion

		public TaskComment()
			: base()
		{
		}

		public TaskComment(CommonLayer.Data.Model.Admin.TaskComment taskComment, string userSoid, string userName) : base(taskComment)
		{
			if (taskComment == null)
				return;
			if (taskComment.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(taskComment.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			AuthorSoid = taskComment.AuthorSoid;
			AuthorName = taskComment.AuthorName;
			Content = taskComment.Content;

		}

		public CommonLayer.Data.Model.Admin.TaskComment ToModel()
		{
			var taskComment = new CommonLayer.Data.Model.Admin.TaskComment();
			taskComment.Soid = Id.ToString();
			foreach (var update in Updates)
				taskComment.Updates.Add(update.ToModel());
			taskComment.CreatedAt = CreatedAt;
			taskComment.CreatedBy = CreatedBy;
			taskComment.CreatedID = CreatedID;
			taskComment.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				taskComment.Modifications.Add(update.ToModel());
			taskComment.AuthorSoid = AuthorSoid;
			taskComment.AuthorName = AuthorName;
			taskComment.Content = Content;

			return taskComment;
		}
	}
}
