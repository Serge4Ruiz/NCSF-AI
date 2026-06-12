using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Admin
{
	public partial class Task : Model
	{
		public string OriginatorSoid { set; get; }
		public string OriginatorName { set; get; }
		public string AssigneeSoid { set; get; }
		public string AssigneeName { set; get; }
		public string Status { set; get; }
		public int Priority { set; get; }
		public DateTime UpdatedOn { set; get; }
		public DateTime? DueOn { set; get; }
		public string Category { set; get; }
		public string Tags { set; get; }
		public string Subject { set; get; }
		public string Description { set; get; }
		public string Resolution { set; get; }
		public string VersionFound { set; get; }
		public string VersionFixed { set; get; }
		public int CommentsCount { set; get; }
		public int HistoryCount { set; get; }
		public int AttchmentsCount { set; get; }


		public Task() { }

		public Task(Data.Model.Admin.Task task)
		{
			Soid = task.Soid;
			CreatedOn = task.CreatedOn;
			CreatedBy = task.CreatedBy;
			CreatedID = task.CreatedID;
			CreatedAt = task.CreatedAt;
			OriginatorSoid = task.OriginatorSoid;
			OriginatorName = task.OriginatorName;
			AssigneeSoid = task.AssigneeSoid;
			AssigneeName = task.AssigneeName;
			Status = task.Status;
			Priority = task.Priority;
			UpdatedOn = task.UpdatedOn;
			DueOn = task.DueOn;
			Category = task.Category;
			Tags = task.Tags;
			Subject = task.Subject;
			Description = task.Description;
			Resolution = task.Resolution;
			VersionFound = task.VersionFound;
			VersionFixed = task.VersionFixed;
			CommentsCount = task.Comments.Count();
			HistoryCount = task.History.Count();
			AttchmentsCount = task.Attchments.Count();

		}
	}
}
