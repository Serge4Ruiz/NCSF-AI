using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Serialization.Membership
{
	public partial class MemberBanquetAttendance : Model
	{
		public string BanquetSoid { set; get; }
		public string YearInCollege { set; get; }
		public string BanquetName { set; get; }
		public DateTime BanquetDate { set; get; }
		public bool Present { set; get; }
		public string Comment { set; get; }


		public MemberBanquetAttendance() { }

		public MemberBanquetAttendance(Data.Model.Membership.MemberBanquetAttendance memberBanquetAttendance)
		{
			Soid = memberBanquetAttendance.Soid;
			CreatedOn = memberBanquetAttendance.CreatedOn;
			BanquetSoid = memberBanquetAttendance.BanquetSoid;
			YearInCollege = memberBanquetAttendance.YearInCollege;
			BanquetName = memberBanquetAttendance.BanquetName;
			BanquetDate = memberBanquetAttendance.BanquetDate;
			Present = memberBanquetAttendance.Present;
			Comment = memberBanquetAttendance.Comment;

		}
	}
}
