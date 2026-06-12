using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class MemberCheck : Model
	{
		public string CheckSoid { set; get; }
		public float Amount { set; get; }
		public string CheckNumber { set; get; }
		public DateTime? PrintedOn { set; get; }


		public MemberCheck() { }

		public MemberCheck(Data.Model.Membership.MemberCheck memberCheck)
		{
			Soid = memberCheck.Soid;
			CreatedOn = memberCheck.CreatedOn;
			CreatedBy = memberCheck.CreatedBy;
			CreatedID = memberCheck.CreatedID;
			CreatedAt = memberCheck.CreatedAt;
			CheckSoid = memberCheck.CheckSoid;
			Amount = memberCheck.Amount;
			CheckNumber = memberCheck.CheckNumber;
			PrintedOn = memberCheck.PrintedOn;

		}
	}
}
