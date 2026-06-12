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
	public partial class MemberReportRun : BaseObject
	{
		#region Variables

		#endregion

		#region Properties

		#endregion

		public MemberReportRun()
			: base()
		{
		}

		public MemberReportRun(CommonLayer.Data.Model.Membership.MemberReportRun memberReportRun, string userSoid, string userName) : base(memberReportRun)
		{
			if (memberReportRun == null)
				return;
			if (memberReportRun.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(memberReportRun.Soid);
				LastSavedOn = DateTime.UtcNow;
			}

		}

		public CommonLayer.Data.Model.Membership.MemberReportRun ToModel()
		{
			var memberReportRun = new CommonLayer.Data.Model.Membership.MemberReportRun();
			memberReportRun.Soid = Id.ToString();
			foreach (var update in Updates)
				memberReportRun.Updates.Add(update.ToModel());
			memberReportRun.CreatedAt = CreatedAt;
			memberReportRun.CreatedBy = CreatedBy;
			memberReportRun.CreatedID = CreatedID;
			memberReportRun.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				memberReportRun.Modifications.Add(update.ToModel());

			return memberReportRun;
		}
	}
}
