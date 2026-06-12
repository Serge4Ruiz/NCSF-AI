using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class Probation : Model
	{
		public string StudentSoid { set; get; }
		public DateTime StartedOn { set; get; }
		public DateTime? FinishedOn { set; get; }
		public string Reason { set; get; }
		public string Comments { set; get; }


		public Probation() { }

		public Probation(Data.Model.Membership.Probation probation)
		{
			Soid = probation.Soid;
			CreatedOn = probation.CreatedOn;
			CreatedBy = probation.CreatedBy;
			CreatedID = probation.CreatedID;
			CreatedAt = probation.CreatedAt;
			StudentSoid = probation.StudentSoid;
			StartedOn = probation.StartedOn;
			FinishedOn = probation.FinishedOn;
			Reason = probation.Reason;
			Comments = probation.Comments;

		}
	}
}
