using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Banquets
{
	public partial class Banquet : Model, IModel
	{
		public const string FIELD_BANQUETPROCESSSOID = "BanquetProcessSoid";
		public const string FIELD_BANQUETAREASOID = "BanquetAreaSoid";
		public const string FIELD_BANQUETAREANAME = "BanquetAreaName";
		public const string FIELD_BANQUETDATE = "BanquetDate";
		public const string FIELD_BANQUETDATETIME = "BanquetDateTime";
		public const string FIELD_RESERVATIONON = "ReservationOn";
		public const string FIELD_RESERVATIONDATE = "ReservationDate";
		public const string FIELD_RESERVEDON = "ReservedOn";
		public const string FIELD_RESERVEDDATE = "ReservedDate";
		public const string FIELD_VENUE = "Venue";
		public const string FIELD_ADDRSTREET = "AddrStreet";
		public const string FIELD_ADDRCITY = "AddrCity";
		public const string FIELD_ADDRSTATE = "AddrState";
		public const string FIELD_ADDRZIPCODE = "AddrZipCode";
		public const string FIELD_CONTACT = "Contact";
		public const string FIELD_EMAILADDRESS = "EmailAddress";
		public const string FIELD_PHONENUMBER = "PhoneNumber";
		public const string FIELD_URL = "Url";
		public const string FIELD_MAP = "Map";
		public const string FIELD_MEALCHOICES = "MealChoices";
		public const string FIELD_EMAILON = "EmailOn";
		public const string FIELD_EMAILEDON = "EmailedOn";
		public const string FIELD_DOCUMENTNAME = "DocumentName";
		public const string FIELD_RSVPBY = "RSVPBy";
		public const string FIELD_RSVPDATE = "RSVPDate";
		public const string FIELD_RESERVATIONCOMPLETED = "ReservationCompleted";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_SPEAKERSOID = "SpeakerSoid";
		public const string FIELD_CHAPLAINSOID = "ChaplainSoid";
		public const string FIELD_TABLECOUNT = "TableCount";
		public const string FIELD_MEALINFOSENTON = "MealInfoSentOn";
		public const string FIELD_MEALINFOSENTDATE = "MealInfoSentDate";
		public const string FIELD_DOCUMENTTYPESOID = "DocumentTypeSoid";
		public const string FIELD_DOCUMENTBATCHSOID = "DocumentBatchSoid";
		public const string FIELD_HOTELROOMS = "HotelRooms";
		public const string FIELD_ROLLCALL = "RollCall";


		public enum Fields
		{
			BanquetProcessSoid,
			BanquetAreaSoid,
			BanquetAreaName,
			BanquetDate,
			BanquetDateTime,
			ReservationOn,
			ReservationDate,
			ReservedOn,
			ReservedDate,
			Venue,
			AddrStreet,
			AddrCity,
			AddrState,
			AddrZipCode,
			Contact,
			EmailAddress,
			PhoneNumber,
			Url,
			Map,
			MealChoices,
			EmailOn,
			EmailedOn,
			DocumentName,
			RSVPBy,
			RSVPDate,
			ReservationCompleted,
			Notes,
			SpeakerSoid,
			ChaplainSoid,
			TableCount,
			MealInfoSentOn,
			MealInfoSentDate,
			DocumentTypeSoid,
			DocumentBatchSoid,
			HotelRooms,
			RollCall,

		}

		private List<BanquetHotelRoom> _hotelRooms;
		private List<BanquetAttendance> _rollCall;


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
		public List<BanquetHotelRoom> HotelRooms { set { _hotelRooms = value; } get { return _hotelRooms ?? (_hotelRooms = new List<BanquetHotelRoom>()); } }
		public List<BanquetAttendance> RollCall { set { _rollCall = value; } get { return _rollCall ?? (_rollCall = new List<BanquetAttendance>()); } }


		public Banquet() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "BanquetProcessSoid": return BanquetProcessSoid;
				case "BanquetAreaSoid": return BanquetAreaSoid;
				case "BanquetAreaName": return BanquetAreaName;
				case "BanquetDate": return BanquetDate;
				case "BanquetDateTime": return BanquetDateTime;
				case "ReservationOn": return ReservationOn;
				case "ReservationDate": return ReservationDate;
				case "ReservedOn": return ReservedOn;
				case "ReservedDate": return ReservedDate;
				case "Venue": return Venue;
				case "AddrStreet": return AddrStreet;
				case "AddrCity": return AddrCity;
				case "AddrState": return AddrState;
				case "AddrZipCode": return AddrZipCode;
				case "Contact": return Contact;
				case "EmailAddress": return EmailAddress;
				case "PhoneNumber": return PhoneNumber;
				case "Url": return Url;
				case "Map": return Map;
				case "MealChoices": return MealChoices;
				case "EmailOn": return EmailOn;
				case "EmailedOn": return EmailedOn;
				case "DocumentName": return DocumentName;
				case "RSVPBy": return RSVPBy;
				case "RSVPDate": return RSVPDate;
				case "ReservationCompleted": return ReservationCompleted;
				case "Notes": return Notes;
				case "SpeakerSoid": return SpeakerSoid;
				case "ChaplainSoid": return ChaplainSoid;
				case "TableCount": return TableCount;
				case "MealInfoSentOn": return MealInfoSentOn;
				case "MealInfoSentDate": return MealInfoSentDate;
				case "DocumentTypeSoid": return DocumentTypeSoid;
				case "DocumentBatchSoid": return DocumentBatchSoid;
				case "HotelRooms": return HotelRooms;
				case "RollCall": return RollCall;

			}
			return base.GetValue(fieldName);
		}

		public override CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string fieldName, string data)
		{
			var updateResult = base.Update(userName, userSoid, fieldName, data);
			if (!updateResult.Changed)
			{
				_userName = userName;
				_userSoid = userSoid;
				_fieldName = fieldName;
				_data = data;
				_display = data;
				var value = GetValue(_fieldName);
				_value = value == null ? null : value.ToString();
				TransformData();
				switch (fieldName)
				{
					case "BanquetProcessSoid": _changed = BanquetProcessSoid != _data; BanquetProcessSoid = _data; break;
					case "BanquetAreaSoid": _changed = BanquetAreaSoid != _data; BanquetAreaSoid = _data; break;
					case "BanquetAreaName": _changed = BanquetAreaName != _data; BanquetAreaName = _data; break;
					case "BanquetDate": DateTime dateBanquetDate = new DateTime(); if (DateTime.TryParse(_data, out dateBanquetDate)) { _changed = BanquetDate != dateBanquetDate; BanquetDate = dateBanquetDate; }; break;
					case "BanquetDateTime": _changed = BanquetDateTime != _data; BanquetDateTime = _data; break;
					case "ReservationOn": DateTime dateReservationOn = new DateTime(); if (DateTime.TryParse(_data, out dateReservationOn)) { _changed = ReservationOn != dateReservationOn; ReservationOn = dateReservationOn; }; break;
					case "ReservationDate": _changed = ReservationDate != _data; ReservationDate = _data; break;
					case "ReservedOn": DateTime dateReservedOn = new DateTime(); if (DateTime.TryParse(_data, out dateReservedOn)) { _changed = ReservedOn != dateReservedOn; ReservedOn = dateReservedOn; }; break;
					case "ReservedDate": _changed = ReservedDate != _data; ReservedDate = _data; break;
					case "Venue": _changed = Venue != _data; Venue = _data; break;
					case "AddrStreet": _changed = AddrStreet != _data; AddrStreet = _data; break;
					case "AddrCity": _changed = AddrCity != _data; AddrCity = _data; break;
					case "AddrState": _changed = AddrState != _data; AddrState = _data; break;
					case "AddrZipCode": _changed = AddrZipCode != _data; AddrZipCode = _data; break;
					case "Contact": _changed = Contact != _data; Contact = _data; break;
					case "EmailAddress": _changed = EmailAddress != _data; EmailAddress = _data; break;
					case "PhoneNumber": _changed = PhoneNumber != _data; PhoneNumber = _data; break;
					case "Url": _changed = Url != _data; Url = _data; break;
					case "Map": _changed = Map != _data; Map = _data; break;
					case "MealChoices": _changed = MealChoices != _data; MealChoices = _data; break;
					case "EmailOn": DateTime dateEmailOn = new DateTime(); if (DateTime.TryParse(_data, out dateEmailOn)) { _changed = EmailOn != dateEmailOn; EmailOn = dateEmailOn; }; break;
					case "EmailedOn": DateTime dateEmailedOn = new DateTime(); if (DateTime.TryParse(_data, out dateEmailedOn)) { _changed = EmailedOn != dateEmailedOn; EmailedOn = dateEmailedOn; }; break;
					case "DocumentName": _changed = DocumentName != _data; DocumentName = _data; break;
					case "RSVPBy": DateTime dateRSVPBy = new DateTime(); if (DateTime.TryParse(_data, out dateRSVPBy)) { _changed = RSVPBy != dateRSVPBy; RSVPBy = dateRSVPBy; }; break;
					case "RSVPDate": _changed = RSVPDate != _data; RSVPDate = _data; break;
					case "ReservationCompleted": bool bReservationCompleted = false; if (bool.TryParse(_data, out bReservationCompleted)) {  _changed = ReservationCompleted != bReservationCompleted; ReservationCompleted = bReservationCompleted; }; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;
					case "SpeakerSoid": _changed = SpeakerSoid != _data; SpeakerSoid = _data; break;
					case "ChaplainSoid": _changed = ChaplainSoid != _data; ChaplainSoid = _data; break;
					case "TableCount": int iTableCount = 0; if (int.TryParse(_data, out iTableCount)) { _changed = TableCount != iTableCount; TableCount = iTableCount; }; break;
					case "MealInfoSentOn": DateTime dateMealInfoSentOn = new DateTime(); if (DateTime.TryParse(_data, out dateMealInfoSentOn)) { _changed = MealInfoSentOn != dateMealInfoSentOn; MealInfoSentOn = dateMealInfoSentOn; }; break;
					case "MealInfoSentDate": _changed = MealInfoSentDate != _data; MealInfoSentDate = _data; break;
					case "DocumentTypeSoid": _changed = DocumentTypeSoid != _data; DocumentTypeSoid = _data; break;
					case "DocumentBatchSoid": _changed = DocumentBatchSoid != _data; DocumentBatchSoid = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 22;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("BanquetProcessSoid ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetProcessSoid);
			sb.AppendLine("BanquetAreaSoid ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetAreaSoid);
			sb.AppendLine("BanquetAreaName ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetAreaName);
			sb.AppendLine("BanquetDate ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetDate.ToString());
			sb.AppendLine("BanquetDateTime ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetDateTime);
			sb.AppendLine("ReservationOn ".PadRight(fieldNameMaxWidth, '.') + " " + ReservationOn.ToString());
			sb.AppendLine("ReservationDate ".PadRight(fieldNameMaxWidth, '.') + " " + ReservationDate);
			sb.AppendLine("ReservedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ReservedOn.ToString());
			sb.AppendLine("ReservedDate ".PadRight(fieldNameMaxWidth, '.') + " " + ReservedDate);
			sb.AppendLine("Venue ".PadRight(fieldNameMaxWidth, '.') + " " + Venue);
			sb.AppendLine("AddrStreet ".PadRight(fieldNameMaxWidth, '.') + " " + AddrStreet);
			sb.AppendLine("AddrCity ".PadRight(fieldNameMaxWidth, '.') + " " + AddrCity);
			sb.AppendLine("AddrState ".PadRight(fieldNameMaxWidth, '.') + " " + AddrState);
			sb.AppendLine("AddrZipCode ".PadRight(fieldNameMaxWidth, '.') + " " + AddrZipCode);
			sb.AppendLine("Contact ".PadRight(fieldNameMaxWidth, '.') + " " + Contact);
			sb.AppendLine("EmailAddress ".PadRight(fieldNameMaxWidth, '.') + " " + EmailAddress);
			sb.AppendLine("PhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneNumber);
			sb.AppendLine("Url ".PadRight(fieldNameMaxWidth, '.') + " " + Url);
			sb.AppendLine("Map ".PadRight(fieldNameMaxWidth, '.') + " " + Map);
			sb.AppendLine("MealChoices ".PadRight(fieldNameMaxWidth, '.') + " " + MealChoices);
			sb.AppendLine("EmailOn ".PadRight(fieldNameMaxWidth, '.') + " " + EmailOn.ToString());
			sb.AppendLine("EmailedOn ".PadRight(fieldNameMaxWidth, '.') + " " + EmailedOn.ToString());
			sb.AppendLine("DocumentName ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentName);
			sb.AppendLine("RSVPBy ".PadRight(fieldNameMaxWidth, '.') + " " + RSVPBy.ToString());
			sb.AppendLine("RSVPDate ".PadRight(fieldNameMaxWidth, '.') + " " + RSVPDate);
			sb.AppendLine("ReservationCompleted ".PadRight(fieldNameMaxWidth, '.') + " " + ReservationCompleted.ToString());
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("SpeakerSoid ".PadRight(fieldNameMaxWidth, '.') + " " + SpeakerSoid);
			sb.AppendLine("ChaplainSoid ".PadRight(fieldNameMaxWidth, '.') + " " + ChaplainSoid);
			sb.AppendLine("TableCount ".PadRight(fieldNameMaxWidth, '.') + " " + TableCount.ToString());
			sb.AppendLine("MealInfoSentOn ".PadRight(fieldNameMaxWidth, '.') + " " + MealInfoSentOn.ToString());
			sb.AppendLine("MealInfoSentDate ".PadRight(fieldNameMaxWidth, '.') + " " + MealInfoSentDate);
			sb.AppendLine("DocumentTypeSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentTypeSoid);
			sb.AppendLine("DocumentBatchSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentBatchSoid);
			sb.AppendLine("HotelRooms ".PadRight(fieldNameMaxWidth, '.') + " " + HotelRooms.Count() + " items");
			sb.AppendLine("RollCall ".PadRight(fieldNameMaxWidth, '.') + " " + RollCall.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">BanquetProcessSoid [" + BanquetProcessSoid + "]< ");
			sb.Append(">BanquetAreaSoid [" + BanquetAreaSoid + "]< ");
			sb.Append(">BanquetAreaName [" + BanquetAreaName + "]< ");
			sb.Append(">BanquetDate [" + BanquetDate.ToString() + "]< ");
			sb.Append(">BanquetDateTime [" + BanquetDateTime + "]< ");
			sb.Append(">ReservationOn [" + ReservationOn.ToString() + "]< ");
			sb.Append(">ReservationDate [" + ReservationDate + "]< ");
			sb.Append(">ReservedOn [" + ReservedOn.ToString() + "]< ");
			sb.Append(">ReservedDate [" + ReservedDate + "]< ");
			sb.Append(">Venue [" + Venue + "]< ");
			sb.Append(">AddrStreet [" + AddrStreet + "]< ");
			sb.Append(">AddrCity [" + AddrCity + "]< ");
			sb.Append(">AddrState [" + AddrState + "]< ");
			sb.Append(">AddrZipCode [" + AddrZipCode + "]< ");
			sb.Append(">Contact [" + Contact + "]< ");
			sb.Append(">EmailAddress [" + EmailAddress + "]< ");
			sb.Append(">PhoneNumber [" + PhoneNumber + "]< ");
			sb.Append(">Url [" + Url + "]< ");
			sb.Append(">Map [" + Map + "]< ");
			sb.Append(">MealChoices [" + MealChoices + "]< ");
			sb.Append(">EmailOn [" + EmailOn.ToString() + "]< ");
			sb.Append(">EmailedOn [" + EmailedOn.ToString() + "]< ");
			sb.Append(">DocumentName [" + DocumentName + "]< ");
			sb.Append(">RSVPBy [" + RSVPBy.ToString() + "]< ");
			sb.Append(">RSVPDate [" + RSVPDate + "]< ");
			sb.Append(">ReservationCompleted [" + ReservationCompleted.ToString() + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">SpeakerSoid [" + SpeakerSoid + "]< ");
			sb.Append(">ChaplainSoid [" + ChaplainSoid + "]< ");
			sb.Append(">TableCount [" + TableCount.ToString() + "]< ");
			sb.Append(">MealInfoSentOn [" + MealInfoSentOn.ToString() + "]< ");
			sb.Append(">MealInfoSentDate [" + MealInfoSentDate + "]< ");
			sb.Append(">DocumentTypeSoid [" + DocumentTypeSoid + "]< ");
			sb.Append(">DocumentBatchSoid [" + DocumentBatchSoid + "]< ");
			sb.Append(">HotelRooms [" + HotelRooms.Count() + " items]< ");
			sb.Append(">RollCall [" + RollCall.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
