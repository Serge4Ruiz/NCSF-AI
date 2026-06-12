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
	public partial class TaskAttachment : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string FileName { set; get; }
		public int Size { set; get; }
		public Guid Reference { set; get; }
		public string PostedBySoid { set; get; }
		public string PostedByName { set; get; }

		#endregion

		public TaskAttachment()
			: base()
		{
		}

		public TaskAttachment(CommonLayer.Data.Model.Admin.TaskAttachment taskAttachment, string userSoid, string userName) : base(taskAttachment)
		{
			if (taskAttachment == null)
				return;
			if (taskAttachment.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(taskAttachment.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			FileName = taskAttachment.FileName;
			Size = taskAttachment.Size;
			Reference = taskAttachment.Reference;
			PostedBySoid = taskAttachment.PostedBySoid;
			PostedByName = taskAttachment.PostedByName;

		}

		public CommonLayer.Data.Model.Admin.TaskAttachment ToModel()
		{
			var taskAttachment = new CommonLayer.Data.Model.Admin.TaskAttachment();
			taskAttachment.Soid = Id.ToString();
			foreach (var update in Updates)
				taskAttachment.Updates.Add(update.ToModel());
			taskAttachment.CreatedAt = CreatedAt;
			taskAttachment.CreatedBy = CreatedBy;
			taskAttachment.CreatedID = CreatedID;
			taskAttachment.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				taskAttachment.Modifications.Add(update.ToModel());
			taskAttachment.FileName = FileName;
			taskAttachment.Size = Size;
			taskAttachment.Reference = Reference;
			taskAttachment.PostedBySoid = PostedBySoid;
			taskAttachment.PostedByName = PostedByName;

			return taskAttachment;
		}
	}
}
