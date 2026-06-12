using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Admin
{
	public partial class TaskHistory : Model
	{
		public string FieldName { set; get; }
		public string OldValue { set; get; }
		public string NewValue { set; get; }
		public string ChangeBySoid { set; get; }
		public string ChangeByName { set; get; }


		public TaskHistory() { }

		public TaskHistory(Data.Model.Admin.TaskHistory taskHistory)
		{
			Soid = taskHistory.Soid;
			CreatedOn = taskHistory.CreatedOn;
			CreatedBy = taskHistory.CreatedBy;
			CreatedID = taskHistory.CreatedID;
			CreatedAt = taskHistory.CreatedAt;
			FieldName = taskHistory.FieldName;
			OldValue = taskHistory.OldValue;
			NewValue = taskHistory.NewValue;
			ChangeBySoid = taskHistory.ChangeBySoid;
			ChangeByName = taskHistory.ChangeByName;

		}
	}
}
