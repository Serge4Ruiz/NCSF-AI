using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class Leave : Model
	{
		public string StudentSoid { set; get; }
		public DateTime StartedOn { set; get; }
		public DateTime? FinishedOn { set; get; }
		public string Reason { set; get; }
		public string Comments { set; get; }


		public Leave() { }

		public Leave(Data.Model.Membership.Leave leave)
		{
			Soid = leave.Soid;
			CreatedOn = leave.CreatedOn;
			CreatedBy = leave.CreatedBy;
			CreatedID = leave.CreatedID;
			CreatedAt = leave.CreatedAt;
			StudentSoid = leave.StudentSoid;
			StartedOn = leave.StartedOn;
			FinishedOn = leave.FinishedOn;
			Reason = leave.Reason;
			Comments = leave.Comments;

		}
	}
}
