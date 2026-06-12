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
	public partial class Probation : BaseObject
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

		public Probation()
			: base()
		{
		}

		public Probation(CommonLayer.Data.Model.Membership.Probation probation, string userSoid, string userName) : base(probation)
		{
			if (probation == null)
				return;
			if (probation.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(probation.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			StudentSoid = probation.StudentSoid;
			StartedOn = probation.StartedOn;
			FinishedOn = probation.FinishedOn;
			Reason = probation.Reason;
			Comments = probation.Comments;

		}

		public CommonLayer.Data.Model.Membership.Probation ToModel()
		{
			var probation = new CommonLayer.Data.Model.Membership.Probation();
			probation.Soid = Id.ToString();
			foreach (var update in Updates)
				probation.Updates.Add(update.ToModel());
			probation.CreatedAt = CreatedAt;
			probation.CreatedBy = CreatedBy;
			probation.CreatedID = CreatedID;
			probation.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				probation.Modifications.Add(update.ToModel());
			probation.StudentSoid = StudentSoid;
			probation.StartedOn = StartedOn;
			probation.FinishedOn = FinishedOn;
			probation.Reason = Reason;
			probation.Comments = Comments;

			return probation;
		}
	}
}
