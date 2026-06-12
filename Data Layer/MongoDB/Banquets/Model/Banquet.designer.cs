using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Banquets.Model
{
	[BsonIgnoreExtraElements]
	public partial class Banquet : BaseObject
	{
		#region Variables
		private List<BanquetHotelRoom> _HotelRooms;
		private List<BanquetAttendance> _RollCall;

		#endregion

		#region Properties
		public string BanquetProcessSoid { set; get; }
		public string BanquetAreaSoid { set; get; }
		public string BanquetAreaName { set; get; }
		public DateTime BanquetDate { set; get; }
		public string BanquetDateTime { set; get; }
		public DateTime? ReservationOn { set; get; }
		public string ReservationDate { set; get; }
		public DateTime? ReservedOn { set; get; }
		public string ReservedDate { set; get; }
		public string Venue { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZipCode { set; get; }
		public string Contact { set; get; }
		public string EmailAddress { set; get; }
		public string PhoneNumber { set; get; }
		public string Url { set; get; }
		public string Map { set; get; }
		public string MealChoices { set; get; }
		public DateTime? EmailOn { set; get; }
		public DateTime? EmailedOn { set; get; }
		public string DocumentName { set; get; }
		public DateTime? RSVPBy { set; get; }
		public string RSVPDate { set; get; }
		public bool ReservationCompleted { set; get; }
		public string Notes { set; get; }
		public string SpeakerSoid { set; get; }
		public string ChaplainSoid { set; get; }
		public int TableCount { set; get; }
		public DateTime? MealInfoSentOn { set; get; }
		public string MealInfoSentDate { set; get; }
		public string DocumentTypeSoid { set; get; }
		public string DocumentBatchSoid { set; get; }
		public List<BanquetHotelRoom> HotelRooms { set { _HotelRooms = value; } get { return _HotelRooms ?? (_HotelRooms = new List<BanquetHotelRoom>()); } }
		public List<BanquetAttendance> RollCall { set { _RollCall = value; } get { return _RollCall ?? (_RollCall = new List<BanquetAttendance>()); } }

		#endregion

		public Banquet()
			: base()
		{
		}

		public Banquet(CommonLayer.Data.Model.Banquets.Banquet banquet, string userSoid, string userName) : base(banquet)
		{
			if (banquet == null)
				return;
			if (banquet.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(banquet.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			BanquetProcessSoid = banquet.BanquetProcessSoid;
			BanquetAreaSoid = banquet.BanquetAreaSoid;
			BanquetAreaName = banquet.BanquetAreaName;
			BanquetDate = banquet.BanquetDate;
			BanquetDateTime = banquet.BanquetDateTime;
			ReservationOn = banquet.ReservationOn;
			ReservationDate = banquet.ReservationDate;
			ReservedOn = banquet.ReservedOn;
			ReservedDate = banquet.ReservedDate;
			Venue = banquet.Venue;
			AddrStreet = banquet.AddrStreet;
			AddrCity = banquet.AddrCity;
			AddrState = banquet.AddrState;
			AddrZipCode = banquet.AddrZipCode;
			Contact = banquet.Contact;
			EmailAddress = banquet.EmailAddress;
			PhoneNumber = banquet.PhoneNumber;
			Url = banquet.Url;
			Map = banquet.Map;
			MealChoices = banquet.MealChoices;
			EmailOn = banquet.EmailOn;
			EmailedOn = banquet.EmailedOn;
			DocumentName = banquet.DocumentName;
			RSVPBy = banquet.RSVPBy;
			RSVPDate = banquet.RSVPDate;
			ReservationCompleted = banquet.ReservationCompleted;
			Notes = banquet.Notes;
			SpeakerSoid = banquet.SpeakerSoid;
			ChaplainSoid = banquet.ChaplainSoid;
			TableCount = banquet.TableCount;
			MealInfoSentOn = banquet.MealInfoSentOn;
			MealInfoSentDate = banquet.MealInfoSentDate;
			DocumentTypeSoid = banquet.DocumentTypeSoid;
			DocumentBatchSoid = banquet.DocumentBatchSoid;
			foreach (var banquetHotelRoom in banquet.HotelRooms)
				HotelRooms.Add(new BanquetHotelRoom(banquetHotelRoom, userSoid, userName));
			foreach (var banquetAttendance in banquet.RollCall)
				RollCall.Add(new BanquetAttendance(banquetAttendance, userSoid, userName));

		}

		public CommonLayer.Data.Model.Banquets.Banquet ToModel()
		{
			var banquet = new CommonLayer.Data.Model.Banquets.Banquet();
			banquet.Soid = Id.ToString();
			foreach (var update in Updates)
				banquet.Updates.Add(update.ToModel());
			banquet.CreatedAt = CreatedAt;
			banquet.CreatedBy = CreatedBy;
			banquet.CreatedID = CreatedID;
			banquet.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				banquet.Modifications.Add(update.ToModel());
			banquet.BanquetProcessSoid = BanquetProcessSoid;
			banquet.BanquetAreaSoid = BanquetAreaSoid;
			banquet.BanquetAreaName = BanquetAreaName;
			banquet.BanquetDate = BanquetDate;
			banquet.BanquetDateTime = BanquetDateTime;
			banquet.ReservationOn = ReservationOn;
			banquet.ReservationDate = ReservationDate;
			banquet.ReservedOn = ReservedOn;
			banquet.ReservedDate = ReservedDate;
			banquet.Venue = Venue;
			banquet.AddrStreet = AddrStreet;
			banquet.AddrCity = AddrCity;
			banquet.AddrState = AddrState;
			banquet.AddrZipCode = AddrZipCode;
			banquet.Contact = Contact;
			banquet.EmailAddress = EmailAddress;
			banquet.PhoneNumber = PhoneNumber;
			banquet.Url = Url;
			banquet.Map = Map;
			banquet.MealChoices = MealChoices;
			banquet.EmailOn = EmailOn;
			banquet.EmailedOn = EmailedOn;
			banquet.DocumentName = DocumentName;
			banquet.RSVPBy = RSVPBy;
			banquet.RSVPDate = RSVPDate;
			banquet.ReservationCompleted = ReservationCompleted;
			banquet.Notes = Notes;
			banquet.SpeakerSoid = SpeakerSoid;
			banquet.ChaplainSoid = ChaplainSoid;
			banquet.TableCount = TableCount;
			banquet.MealInfoSentOn = MealInfoSentOn;
			banquet.MealInfoSentDate = MealInfoSentDate;
			banquet.DocumentTypeSoid = DocumentTypeSoid;
			banquet.DocumentBatchSoid = DocumentBatchSoid;
			foreach (var banquetHotelRoom in HotelRooms)
				banquet.HotelRooms.Add(banquetHotelRoom.ToModel());
			foreach (var banquetAttendance in RollCall)
				banquet.RollCall.Add(banquetAttendance.ToModel());

			return banquet;
		}
	}
}
