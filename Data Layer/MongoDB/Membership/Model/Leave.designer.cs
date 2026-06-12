using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership.Model
{
	[BsonIgnoreExtraElements]
	public partial class Leave : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string StudentSoid { set; get; }
		public DateTime StartedOn { set; get; }
		public DateTime? FinishedOn { set; get; }
		public string Reason { set; get; }
		public string Comments { set; get; }

		#endregion

		public Leave()
			: base()
		{
		}

		public Leave(CommonLayer.Data.Model.Membership.Leave leave, string userSoid, string userName) : base(leave)
		{
			if (leave == null)
				return;
			if (leave.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(leave.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			StudentSoid = leave.StudentSoid;
			StartedOn = leave.StartedOn;
			FinishedOn = leave.FinishedOn;
			Reason = leave.Reason;
			Comments = leave.Comments;

		}

		public CommonLayer.Data.Model.Membership.Leave ToModel()
		{
			var leave = new CommonLayer.Data.Model.Membership.Leave();
			leave.Soid = Id.ToString();
			foreach (var update in Updates)
				leave.Updates.Add(update.ToModel());
			leave.CreatedAt = CreatedAt;
			leave.CreatedBy = CreatedBy;
			leave.CreatedID = CreatedID;
			leave.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				leave.Modifications.Add(update.ToModel());
			leave.StudentSoid = StudentSoid;
			leave.StartedOn = StartedOn;
			leave.FinishedOn = FinishedOn;
			leave.Reason = Reason;
			leave.Comments = Comments;

			return leave;
		}
	}
}
