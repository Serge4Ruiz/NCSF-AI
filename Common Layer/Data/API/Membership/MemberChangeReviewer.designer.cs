using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class MemberChangeReviewer : Model
	{
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public DateTime ReviewedOn { set; get; }


		public MemberChangeReviewer() { }

		public MemberChangeReviewer(Data.Model.Membership.MemberChangeReviewer memberChangeReviewer)
		{
			Soid = memberChangeReviewer.Soid;
			CreatedOn = memberChangeReviewer.CreatedOn;
			CreatedBy = memberChangeReviewer.CreatedBy;
			CreatedID = memberChangeReviewer.CreatedID;
			CreatedAt = memberChangeReviewer.CreatedAt;
			MemberSoid = memberChangeReviewer.MemberSoid;
			MemberName = memberChangeReviewer.MemberName;
			ReviewedOn = memberChangeReviewer.ReviewedOn;

		}
	}
}
