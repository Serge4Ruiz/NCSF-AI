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
	public partial class MemberBanquetAttendance : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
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

		#endregion

		public MemberBanquetAttendance()
			: base()
		{
		}

		public MemberBanquetAttendance(CommonLayer.Data.Model.Membership.MemberBanquetAttendance memberBanquetAttendance, string userSoid, string userName) : base(memberBanquetAttendance)
		{
			if (memberBanquetAttendance == null)
				return;
			if (memberBanquetAttendance.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(memberBanquetAttendance.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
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

		public CommonLayer.Data.Model.Membership.MemberBanquetAttendance ToModel()
		{
			var memberBanquetAttendance = new CommonLayer.Data.Model.Membership.MemberBanquetAttendance();
			memberBanquetAttendance.Soid = Id.ToString();
			foreach (var update in Updates)
				memberBanquetAttendance.Updates.Add(update.ToModel());
			memberBanquetAttendance.CreatedAt = CreatedAt;
			memberBanquetAttendance.CreatedBy = CreatedBy;
			memberBanquetAttendance.CreatedID = CreatedID;
			memberBanquetAttendance.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				memberBanquetAttendance.Modifications.Add(update.ToModel());
			memberBanquetAttendance.BanquetSoid = BanquetSoid;
			memberBanquetAttendance.BanquetName = BanquetName;
			memberBanquetAttendance.BanquetDateTime = BanquetDateTime;
			memberBanquetAttendance.BanquetDate = BanquetDate;
			memberBanquetAttendance.YearInCollege = YearInCollege;
			memberBanquetAttendance.MealChoice = MealChoice;
			memberBanquetAttendance.IsDriver = IsDriver;
			memberBanquetAttendance.RSVP = RSVP;
			memberBanquetAttendance.RSVPTimestamp = RSVPTimestamp;
			memberBanquetAttendance.Attending = Attending;
			memberBanquetAttendance.Present = Present;
			memberBanquetAttendance.Comment = Comment;

			return memberBanquetAttendance;
		}
	}
}
