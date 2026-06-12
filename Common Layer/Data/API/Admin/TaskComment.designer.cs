using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Admin
{
	public partial class TaskComment : Model
	{
		public string AuthorSoid { set; get; }
		public string AuthorName { set; get; }
		public string Content { set; get; }


		public TaskComment() { }

		public TaskComment(Data.Model.Admin.TaskComment taskComment)
		{
			Soid = taskComment.Soid;
			CreatedOn = taskComment.CreatedOn;
			CreatedBy = taskComment.CreatedBy;
			CreatedID = taskComment.CreatedID;
			CreatedAt = taskComment.CreatedAt;
			AuthorSoid = taskComment.AuthorSoid;
			AuthorName = taskComment.AuthorName;
			Content = taskComment.Content;

		}
	}
}
