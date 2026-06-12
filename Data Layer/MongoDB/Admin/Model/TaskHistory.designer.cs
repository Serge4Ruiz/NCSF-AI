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
	public partial class TaskHistory : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string FieldName { set; get; }
		public string OldValue { set; get; }
		public string NewValue { set; get; }
		public string ChangeBySoid { set; get; }
		public string ChangeByName { set; get; }

		#endregion

		public TaskHistory()
			: base()
		{
		}

		public TaskHistory(CommonLayer.Data.Model.Admin.TaskHistory taskHistory, string userSoid, string userName) : base(taskHistory)
		{
			if (taskHistory == null)
				return;
			if (taskHistory.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(taskHistory.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			FieldName = taskHistory.FieldName;
			OldValue = taskHistory.OldValue;
			NewValue = taskHistory.NewValue;
			ChangeBySoid = taskHistory.ChangeBySoid;
			ChangeByName = taskHistory.ChangeByName;

		}

		public CommonLayer.Data.Model.Admin.TaskHistory ToModel()
		{
			var taskHistory = new CommonLayer.Data.Model.Admin.TaskHistory();
			taskHistory.Soid = Id.ToString();
			foreach (var update in Updates)
				taskHistory.Updates.Add(update.ToModel());
			taskHistory.CreatedAt = CreatedAt;
			taskHistory.CreatedBy = CreatedBy;
			taskHistory.CreatedID = CreatedID;
			taskHistory.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				taskHistory.Modifications.Add(update.ToModel());
			taskHistory.FieldName = FieldName;
			taskHistory.OldValue = OldValue;
			taskHistory.NewValue = NewValue;
			taskHistory.ChangeBySoid = ChangeBySoid;
			taskHistory.ChangeByName = ChangeByName;

			return taskHistory;
		}
	}
}
