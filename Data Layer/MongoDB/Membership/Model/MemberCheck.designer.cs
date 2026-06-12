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
	public partial class MemberCheck : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string CheckSoid { set; get; }
		public float Amount { set; get; }
		public string CheckNumber { set; get; }
		public DateTime? PrintedOn { set; get; }

		#endregion

		public MemberCheck()
			: base()
		{
		}

		public MemberCheck(CommonLayer.Data.Model.Membership.MemberCheck memberCheck, string userSoid, string userName) : base(memberCheck)
		{
			if (memberCheck == null)
				return;
			if (memberCheck.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(memberCheck.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			CheckSoid = memberCheck.CheckSoid;
			Amount = memberCheck.Amount;
			CheckNumber = memberCheck.CheckNumber;
			PrintedOn = memberCheck.PrintedOn;

		}

		public CommonLayer.Data.Model.Membership.MemberCheck ToModel()
		{
			var memberCheck = new CommonLayer.Data.Model.Membership.MemberCheck();
			memberCheck.Soid = Id.ToString();
			foreach (var update in Updates)
				memberCheck.Updates.Add(update.ToModel());
			memberCheck.CreatedAt = CreatedAt;
			memberCheck.CreatedBy = CreatedBy;
			memberCheck.CreatedID = CreatedID;
			memberCheck.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				memberCheck.Modifications.Add(update.ToModel());
			memberCheck.CheckSoid = CheckSoid;
			memberCheck.Amount = Amount;
			memberCheck.CheckNumber = CheckNumber;
			memberCheck.PrintedOn = PrintedOn;

			return memberCheck;
		}
	}
}
