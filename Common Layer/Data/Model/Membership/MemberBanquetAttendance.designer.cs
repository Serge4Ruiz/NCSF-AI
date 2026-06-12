using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Membership
{
	public partial class MemberBanquetAttendance : Model, IModel
	{
		public const string FIELD_BANQUETSOID = "BanquetSoid";
		public const string FIELD_BANQUETNAME = "BanquetName";
		public const string FIELD_BANQUETDATETIME = "BanquetDateTime";
		public const string FIELD_BANQUETDATE = "BanquetDate";
		public const string FIELD_YEARINCOLLEGE = "YearInCollege";
		public const string FIELD_MEALCHOICE = "MealChoice";
		public const string FIELD_ISDRIVER = "IsDriver";
		public const string FIELD_RSVP = "RSVP";
		public const string FIELD_RSVPTIMESTAMP = "RSVPTimestamp";
		public const string FIELD_ATTENDING = "Attending";
		public const string FIELD_PRESENT = "Present";
		public const string FIELD_COMMENT = "Comment";


		public enum Fields
		{
			BanquetSoid,
			BanquetName,
			BanquetDateTime,
			BanquetDate,
			YearInCollege,
			MealChoice,
			IsDriver,
			RSVP,
			RSVPTimestamp,
			Attending,
			Present,
			Comment,

		}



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


		public MemberBanquetAttendance() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "BanquetSoid": return BanquetSoid;
				case "BanquetName": return BanquetName;
				case "BanquetDateTime": return BanquetDateTime;
				case "BanquetDate": return BanquetDate;
				case "YearInCollege": return YearInCollege;
				case "MealChoice": return MealChoice;
				case "IsDriver": return IsDriver;
				case "RSVP": return RSVP;
				case "RSVPTimestamp": return RSVPTimestamp;
				case "Attending": return Attending;
				case "Present": return Present;
				case "Comment": return Comment;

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
					case "BanquetSoid": _changed = BanquetSoid != _data; BanquetSoid = _data; break;
					case "BanquetName": _changed = BanquetName != _data; BanquetName = _data; break;
					case "BanquetDateTime": _changed = BanquetDateTime != _data; BanquetDateTime = _data; break;
					case "BanquetDate": DateTime dateBanquetDate = new DateTime(); if (DateTime.TryParse(_data, out dateBanquetDate)) { _changed = BanquetDate != dateBanquetDate; BanquetDate = dateBanquetDate; }; break;
					case "YearInCollege": _changed = YearInCollege != _data; YearInCollege = _data; break;
					case "MealChoice": _changed = MealChoice != _data; MealChoice = _data; break;
					case "IsDriver": bool bIsDriver = false; if (bool.TryParse(_data, out bIsDriver)) {  _changed = IsDriver != bIsDriver; IsDriver = bIsDriver; }; break;
					case "RSVP": bool bRSVP = false; if (bool.TryParse(_data, out bRSVP)) {  _changed = RSVP != bRSVP; RSVP = bRSVP; }; break;
					case "RSVPTimestamp": _changed = RSVPTimestamp != _data; RSVPTimestamp = _data; break;
					case "Attending": bool bAttending = false; if (bool.TryParse(_data, out bAttending)) {  _changed = Attending != bAttending; Attending = bAttending; }; break;
					case "Present": bool bPresent = false; if (bool.TryParse(_data, out bPresent)) {  _changed = Present != bPresent; Present = bPresent; }; break;
					case "Comment": _changed = Comment != _data; Comment = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 17;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("BanquetSoid ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetSoid);
			sb.AppendLine("BanquetName ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetName);
			sb.AppendLine("BanquetDateTime ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetDateTime);
			sb.AppendLine("BanquetDate ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetDate.ToString());
			sb.AppendLine("YearInCollege ".PadRight(fieldNameMaxWidth, '.') + " " + YearInCollege);
			sb.AppendLine("MealChoice ".PadRight(fieldNameMaxWidth, '.') + " " + MealChoice);
			sb.AppendLine("IsDriver ".PadRight(fieldNameMaxWidth, '.') + " " + IsDriver.ToString());
			sb.AppendLine("RSVP ".PadRight(fieldNameMaxWidth, '.') + " " + RSVP.ToString());
			sb.AppendLine("RSVPTimestamp ".PadRight(fieldNameMaxWidth, '.') + " " + RSVPTimestamp);
			sb.AppendLine("Attending ".PadRight(fieldNameMaxWidth, '.') + " " + Attending.ToString());
			sb.AppendLine("Present ".PadRight(fieldNameMaxWidth, '.') + " " + Present.ToString());
			sb.AppendLine("Comment ".PadRight(fieldNameMaxWidth, '.') + " " + Comment);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">BanquetSoid [" + BanquetSoid + "]< ");
			sb.Append(">BanquetName [" + BanquetName + "]< ");
			sb.Append(">BanquetDateTime [" + BanquetDateTime + "]< ");
			sb.Append(">BanquetDate [" + BanquetDate.ToString() + "]< ");
			sb.Append(">YearInCollege [" + YearInCollege + "]< ");
			sb.Append(">MealChoice [" + MealChoice + "]< ");
			sb.Append(">IsDriver [" + IsDriver.ToString() + "]< ");
			sb.Append(">RSVP [" + RSVP.ToString() + "]< ");
			sb.Append(">RSVPTimestamp [" + RSVPTimestamp + "]< ");
			sb.Append(">Attending [" + Attending.ToString() + "]< ");
			sb.Append(">Present [" + Present.ToString() + "]< ");
			sb.Append(">Comment [" + Comment + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
