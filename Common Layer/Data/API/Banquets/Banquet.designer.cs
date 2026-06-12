using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Banquets
{
	public partial class Banquet : Model
	{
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
		public int HotelRoomsCount { set; get; }
		public int RollCallCount { set; get; }


		public Banquet() { }

		public Banquet(Data.Model.Banquets.Banquet banquet)
		{
			Soid = banquet.Soid;
			CreatedOn = banquet.CreatedOn;
			CreatedBy = banquet.CreatedBy;
			CreatedID = banquet.CreatedID;
			CreatedAt = banquet.CreatedAt;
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
			HotelRoomsCount = banquet.HotelRooms.Count();
			RollCallCount = banquet.RollCall.Count();

		}
	}
}
