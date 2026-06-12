using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class MemberPicture : Model
	{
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


		public MemberPicture() { }

		public MemberPicture(Data.Model.Membership.MemberPicture memberPicture)
		{
			Soid = memberPicture.Soid;
			CreatedOn = memberPicture.CreatedOn;
			CreatedBy = memberPicture.CreatedBy;
			CreatedID = memberPicture.CreatedID;
			CreatedAt = memberPicture.CreatedAt;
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
	}
}
