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
	public partial class MemberChangeReviewer : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public DateTime ReviewedOn { set; get; }

		#endregion

		public MemberChangeReviewer()
			: base()
		{
		}

		public MemberChangeReviewer(CommonLayer.Data.Model.Membership.MemberChangeReviewer memberChangeReviewer, string userSoid, string userName) : base(memberChangeReviewer)
		{
			if (memberChangeReviewer == null)
				return;
			if (memberChangeReviewer.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(memberChangeReviewer.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			MemberSoid = memberChangeReviewer.MemberSoid;
			MemberName = memberChangeReviewer.MemberName;
			ReviewedOn = memberChangeReviewer.ReviewedOn;

		}

		public CommonLayer.Data.Model.Membership.MemberChangeReviewer ToModel()
		{
			var memberChangeReviewer = new CommonLayer.Data.Model.Membership.MemberChangeReviewer();
			memberChangeReviewer.Soid = Id.ToString();
			foreach (var update in Updates)
				memberChangeReviewer.Updates.Add(update.ToModel());
			memberChangeReviewer.CreatedAt = CreatedAt;
			memberChangeReviewer.CreatedBy = CreatedBy;
			memberChangeReviewer.CreatedID = CreatedID;
			memberChangeReviewer.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				memberChangeReviewer.Modifications.Add(update.ToModel());
			memberChangeReviewer.MemberSoid = MemberSoid;
			memberChangeReviewer.MemberName = MemberName;
			memberChangeReviewer.ReviewedOn = ReviewedOn;

			return memberChangeReviewer;
		}
	}
}
