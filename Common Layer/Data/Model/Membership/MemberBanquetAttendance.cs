using NCSF.Portal.CommonLayer.Data.Model.Banquets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Model.Membership
{
	public partial class MemberBanquetAttendance
	{
		public void AdjustData(Banquet banquet, BanquetAttendance banquetMember)
		{
			BanquetSoid = banquet.Soid;
			BanquetName = banquet.BanquetAreaName;
			BanquetDate = banquet.EventDate;
			YearInCollege = banquetMember.YearInCollege;
			MealChoice = banquetMember.Preference;
			IsDriver = banquetMember.Driver;
			RSVP = banquetMember.RSVP;
			RSVPTimestamp = banquetMember.RSVPTimestamp;
			Attending = banquetMember.Attending;
			Present = banquetMember.Present;
			Comment = banquetMember.Comment;
		}
	}
}
