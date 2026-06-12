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
	public partial class Task : BaseDocument
	{
		#region Variables
		private List<TaskComment> _Comments;
		private List<TaskHistory> _History;
		private List<TaskAttachment> _Attchments;

		#endregion

		#region Properties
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
		public List<TaskComment> Comments { set { _Comments = value; } get { return _Comments ?? (_Comments = new List<TaskComment>()); } }
		public List<TaskHistory> History { set { _History = value; } get { return _History ?? (_History = new List<TaskHistory>()); } }
		public List<TaskAttachment> Attchments { set { _Attchments = value; } get { return _Attchments ?? (_Attchments = new List<TaskAttachment>()); } }

		#endregion

		public Task()
			: base()
		{
		}

		public Task(CommonLayer.Data.Model.Admin.Task task, string userSoid, string userName) : base(task)
		{
			if (task == null)
				return;
			if (task.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(task.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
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
			foreach (var taskComment in task.Comments)
				Comments.Add(new TaskComment(taskComment, userSoid, userName));
			foreach (var taskHistory in task.History)
				History.Add(new TaskHistory(taskHistory, userSoid, userName));
			foreach (var taskAttachment in task.Attchments)
				Attchments.Add(new TaskAttachment(taskAttachment, userSoid, userName));

		}

		public CommonLayer.Data.Model.Admin.Task ToModel()
		{
			var task = new CommonLayer.Data.Model.Admin.Task();
			task.Soid = Id.ToString();
			foreach (var update in Updates)
				task.Updates.Add(update.ToModel());
			task.CreatedAt = CreatedAt;
			task.CreatedBy = CreatedBy;
			task.CreatedID = CreatedID;
			task.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				task.Modifications.Add(update.ToModel());
			task.OriginatorSoid = OriginatorSoid;
			task.OriginatorName = OriginatorName;
			task.AssigneeSoid = AssigneeSoid;
			task.AssigneeName = AssigneeName;
			task.Status = Status;
			task.Priority = Priority;
			task.UpdatedOn = UpdatedOn;
			task.DueOn = DueOn;
			task.Category = Category;
			task.Tags = Tags;
			task.Subject = Subject;
			task.Description = Description;
			task.Resolution = Resolution;
			task.VersionFound = VersionFound;
			task.VersionFixed = VersionFixed;
			foreach (var taskComment in Comments)
				task.Comments.Add(taskComment.ToModel());
			foreach (var taskHistory in History)
				task.History.Add(taskHistory.ToModel());
			foreach (var taskAttachment in Attchments)
				task.Attchments.Add(taskAttachment.ToModel());

			return task;
		}
	}
}
