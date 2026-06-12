using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Admin
{
	public partial class TaskAttachment : Model
	{
		public string FileName { set; get; }
		public int Size { set; get; }
		public Guid Reference { set; get; }
		public string PostedBySoid { set; get; }
		public string PostedByName { set; get; }


		public TaskAttachment() { }

		public TaskAttachment(Data.Model.Admin.TaskAttachment taskAttachment)
		{
			Soid = taskAttachment.Soid;
			CreatedOn = taskAttachment.CreatedOn;
			CreatedBy = taskAttachment.CreatedBy;
			CreatedID = taskAttachment.CreatedID;
			CreatedAt = taskAttachment.CreatedAt;
			FileName = taskAttachment.FileName;
			Size = taskAttachment.Size;
			Reference = taskAttachment.Reference;
			PostedBySoid = taskAttachment.PostedBySoid;
			PostedByName = taskAttachment.PostedByName;

		}
	}
}
