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
	public partial class MemberPicture : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string OriginalFileName { set; get; }
		public int OriginalSize { set; get; }
		public int OriginalWidth { set; get; }
		public int OriginalHeight { set; get; }
		public Guid Reference { set; get; }
		public int Size { set; get; }
		public DateTime? ApprovedOn { set; get; }
		public string ApprovedBySoid { set; get; }
		public DateTime? RejectedOn { set; get; }
		public string RejectedBySoid { set; get; }
		public int Status { set; get; }

		#endregion

		public MemberPicture()
			: base()
		{
		}

		public MemberPicture(CommonLayer.Data.Model.Membership.MemberPicture memberPicture, string userSoid, string userName) : base(memberPicture)
		{
			if (memberPicture == null)
				return;
			if (memberPicture.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(memberPicture.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			OriginalFileName = memberPicture.OriginalFileName;
			OriginalSize = memberPicture.OriginalSize;
			OriginalWidth = memberPicture.OriginalWidth;
			OriginalHeight = memberPicture.OriginalHeight;
			Reference = memberPicture.Reference;
			Size = memberPicture.Size;
			ApprovedOn = memberPicture.ApprovedOn;
			ApprovedBySoid = memberPicture.ApprovedBySoid;
			RejectedOn = memberPicture.RejectedOn;
			RejectedBySoid = memberPicture.RejectedBySoid;
			Status = memberPicture.Status;

		}

		public CommonLayer.Data.Model.Membership.MemberPicture ToModel()
		{
			var memberPicture = new CommonLayer.Data.Model.Membership.MemberPicture();
			memberPicture.Soid = Id.ToString();
			foreach (var update in Updates)
				memberPicture.Updates.Add(update.ToModel());
			memberPicture.CreatedAt = CreatedAt;
			memberPicture.CreatedBy = CreatedBy;
			memberPicture.CreatedID = CreatedID;
			memberPicture.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				memberPicture.Modifications.Add(update.ToModel());
			memberPicture.OriginalFileName = OriginalFileName;
			memberPicture.OriginalSize = OriginalSize;
			memberPicture.OriginalWidth = OriginalWidth;
			memberPicture.OriginalHeight = OriginalHeight;
			memberPicture.Reference = Reference;
			memberPicture.Size = Size;
			memberPicture.ApprovedOn = ApprovedOn;
			memberPicture.ApprovedBySoid = ApprovedBySoid;
			memberPicture.RejectedOn = RejectedOn;
			memberPicture.RejectedBySoid = RejectedBySoid;
			memberPicture.Status = Status;

			return memberPicture;
		}
	}
}
