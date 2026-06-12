using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Model.Membership
{
	public partial class MemberPicture
	{
		public string PictureStatus
		{
			get
			{
				if (Status == 0)
					return "Pending";
				if (this.ApprovedOn.HasValue)
					return string.Format("Approved on {0:MM/dd/yyyy}", ApprovedOn);
				if (this.RejectedOn.HasValue)
					return string.Format("Rejected on {0:MM/dd/yyyy}", RejectedOn);
				return "Unknown";
			}
		}
	}
}
