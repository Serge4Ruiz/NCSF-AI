using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class MemberBanquetAttendance : Model
	{
		public string BanquetSoid { set; get; }
		public string BanquetName { set; get; }
		public string BanquetDateTime { set; get; }
		public DateTime? BanquetDate { set; get; }
		public string YearInCollege { set; get; }
		public string MealChoice { set; get; }
		public bool? IsDriver { set; get; }
		public bool? RSVP { set; get; }
		public string RSVPTimestamp { set; get; }
		public bool? Attending { set; get; }
		public bool? Present { set; get; }
		public string Comment { set; get; }

	}
}
