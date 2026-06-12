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
	public partial class StatusHistory : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string MemberSoid { set; get; }
		public DateTime ChangedOn { set; get; }
		public string Status { set; get; }
		public string Notes { set; get; }

		#endregion

		public StatusHistory()
			: base()
		{
		}

		public StatusHistory(CommonLayer.Data.Model.Membership.StatusHistory statusHistory, string userSoid, string userName) : base(statusHistory)
		{
			if (statusHistory == null)
				return;
			if (statusHistory.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(statusHistory.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			MemberSoid = statusHistory.MemberSoid;
			ChangedOn = statusHistory.ChangedOn;
			Status = statusHistory.Status;
			Notes = statusHistory.Notes;

		}

		public CommonLayer.Data.Model.Membership.StatusHistory ToModel()
		{
			var statusHistory = new CommonLayer.Data.Model.Membership.StatusHistory();
			statusHistory.Soid = Id.ToString();
			foreach (var update in Updates)
				statusHistory.Updates.Add(update.ToModel());
			statusHistory.CreatedAt = CreatedAt;
			statusHistory.CreatedBy = CreatedBy;
			statusHistory.CreatedID = CreatedID;
			statusHistory.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				statusHistory.Modifications.Add(update.ToModel());
			statusHistory.MemberSoid = MemberSoid;
			statusHistory.ChangedOn = ChangedOn;
			statusHistory.Status = Status;
			statusHistory.Notes = Notes;

			return statusHistory;
		}
	}
}
