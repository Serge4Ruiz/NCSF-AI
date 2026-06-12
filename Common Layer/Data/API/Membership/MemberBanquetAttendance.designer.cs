using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class MemberBanquetAttendance : Model
	{
		public string BanquetSoid { set; get; }
		public string BanquetName { set; get; }
		public string BanquetDateTime { set; get; }
		public DateTime BanquetDate { set; get; }
		public string YearInCollege { set; get; }
		public string MealChoice { set; get; }
		public bool IsDriver { set; get; }
		public bool RSVP { set; get; }
		public string RSVPTimestamp { set; get; }
		public bool Attending { set; get; }
		public bool Present { set; get; }
		public string Comment { set; get; }


		public MemberBanquetAttendance() { }

		public MemberBanquetAttendance(Data.Model.Membership.MemberBanquetAttendance memberBanquetAttendance)
		{
			Soid = memberBanquetAttendance.Soid;
			CreatedOn = memberBanquetAttendance.CreatedOn;
			CreatedBy = memberBanquetAttendance.CreatedBy;
			CreatedID = memberBanquetAttendance.CreatedID;
			CreatedAt = memberBanquetAttendance.CreatedAt;
			BanquetSoid = memberBanquetAttendance.BanquetSoid;
			BanquetName = memberBanquetAttendance.BanquetName;
			BanquetDateTime = memberBanquetAttendance.BanquetDateTime;
			BanquetDate = memberBanquetAttendance.BanquetDate;
			YearInCollege = memberBanquetAttendance.YearInCollege;
			MealChoice = memberBanquetAttendance.MealChoice;
			IsDriver = memberBanquetAttendance.IsDriver;
			RSVP = memberBanquetAttendance.RSVP;
			RSVPTimestamp = memberBanquetAttendance.RSVPTimestamp;
			Attending = memberBanquetAttendance.Attending;
			Present = memberBanquetAttendance.Present;
			Comment = memberBanquetAttendance.Comment;

		}
	}
}
