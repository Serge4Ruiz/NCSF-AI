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
	public partial class BanquetAttendance : Model, IModel
	{
		public const string FIELD_BANQUETSOID = "BanquetSoid";
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_MEMBERNAME = "MemberName";
		public const string FIELD_ADVISORSOID = "AdvisorSoid";
		public const string FIELD_ADVISORNAME = "AdvisorName";
		public const string FIELD_ISSTUDENT = "IsStudent";
		public const string FIELD_ISADVISOR = "IsAdvisor";
		public const string FIELD_ISTRUSTEE = "IsTrustee";
		public const string FIELD_YEARINCOLLEGE = "YearInCollege";
		public const string FIELD_DOCUMENTSOID = "DocumentSoid";
		public const string FIELD_RSVP = "RSVP";
		public const string FIELD_RSVPTIMESTAMP = "RSVPTimestamp";
		public const string FIELD_ATTENDING = "Attending";
		public const string FIELD_PREFERENCE = "Preference";
		public const string FIELD_PRESENT = "Present";
		public const string FIELD_COMMENT = "Comment";
		public const string FIELD_EMAILSOID = "EmailSoid";
		public const string FIELD_DRIVER = "Driver";
		public const string FIELD_TABLENUMBER = "TableNumber";
		public const string FIELD_ORDER = "Order";
		public const string FIELD_GUESTS = "Guests";


		public enum Fields
		{
			BanquetSoid,
			MemberSoid,
			MemberName,
			AdvisorSoid,
			AdvisorName,
			IsStudent,
			IsAdvisor,
			IsTrustee,
			YearInCollege,
			DocumentSoid,
			RSVP,
			RSVPTimestamp,
			Attending,
			Preference,
			Present,
			Comment,
			EmailSoid,
			Driver,
			TableNumber,
			Order,
			Guests,

		}

		private List<BanquetGuest> _guests;


		public string BanquetSoid { set; get; }
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public bool IsStudent { set; get; }
		public bool IsAdvisor { set; get; }
		public bool IsTrustee { set; get; }
		public string YearInCollege { set; get; }
		public string DocumentSoid { set; get; }
		public bool RSVP { set; get; }
		public string RSVPTimestamp { set; get; }
		public bool Attending { set; get; }
		public string Preference { set; get; }
		public bool Present { set; get; }
		public string Comment { set; get; }
		public string EmailSoid { set; get; }
		public bool Driver { set; get; }
		public int TableNumber { set; get; }
		public int Order { set; get; }
		public List<BanquetGuest> Guests { set { _guests = value; } get { return _guests ?? (_guests = new List<BanquetGuest>()); } }


		public BanquetAttendance() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "BanquetSoid": return BanquetSoid;
				case "MemberSoid": return MemberSoid;
				case "MemberName": return MemberName;
				case "AdvisorSoid": return AdvisorSoid;
				case "AdvisorName": return AdvisorName;
				case "IsStudent": return IsStudent;
				case "IsAdvisor": return IsAdvisor;
				case "IsTrustee": return IsTrustee;
				case "YearInCollege": return YearInCollege;
				case "DocumentSoid": return DocumentSoid;
				case "RSVP": return RSVP;
				case "RSVPTimestamp": return RSVPTimestamp;
				case "Attending": return Attending;
				case "Preference": return Preference;
				case "Present": return Present;
				case "Comment": return Comment;
				case "EmailSoid": return EmailSoid;
				case "Driver": return Driver;
				case "TableNumber": return TableNumber;
				case "Order": return Order;
				case "Guests": return Guests;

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
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "MemberName": _changed = MemberName != _data; MemberName = _data; break;
					case "AdvisorSoid": _changed = AdvisorSoid != _data; AdvisorSoid = _data; break;
					case "AdvisorName": _changed = AdvisorName != _data; AdvisorName = _data; break;
					case "IsStudent": bool bIsStudent = false; if (bool.TryParse(_data, out bIsStudent)) {  _changed = IsStudent != bIsStudent; IsStudent = bIsStudent; }; break;
					case "IsAdvisor": bool bIsAdvisor = false; if (bool.TryParse(_data, out bIsAdvisor)) {  _changed = IsAdvisor != bIsAdvisor; IsAdvisor = bIsAdvisor; }; break;
					case "IsTrustee": bool bIsTrustee = false; if (bool.TryParse(_data, out bIsTrustee)) {  _changed = IsTrustee != bIsTrustee; IsTrustee = bIsTrustee; }; break;
					case "YearInCollege": _changed = YearInCollege != _data; YearInCollege = _data; break;
					case "DocumentSoid": _changed = DocumentSoid != _data; DocumentSoid = _data; break;
					case "RSVP": bool bRSVP = false; if (bool.TryParse(_data, out bRSVP)) {  _changed = RSVP != bRSVP; RSVP = bRSVP; }; break;
					case "RSVPTimestamp": _changed = RSVPTimestamp != _data; RSVPTimestamp = _data; break;
					case "Attending": bool bAttending = false; if (bool.TryParse(_data, out bAttending)) {  _changed = Attending != bAttending; Attending = bAttending; }; break;
					case "Preference": _changed = Preference != _data; Preference = _data; break;
					case "Present": bool bPresent = false; if (bool.TryParse(_data, out bPresent)) {  _changed = Present != bPresent; Present = bPresent; }; break;
					case "Comment": _changed = Comment != _data; Comment = _data; break;
					case "EmailSoid": _changed = EmailSoid != _data; EmailSoid = _data; break;
					case "Driver": bool bDriver = false; if (bool.TryParse(_data, out bDriver)) {  _changed = Driver != bDriver; Driver = bDriver; }; break;
					case "TableNumber": int iTableNumber = 0; if (int.TryParse(_data, out iTableNumber)) { _changed = TableNumber != iTableNumber; TableNumber = iTableNumber; }; break;
					case "Order": int iOrder = 0; if (int.TryParse(_data, out iOrder)) { _changed = Order != iOrder; Order = iOrder; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 15;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("BanquetSoid ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetSoid);
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);
			sb.AppendLine("AdvisorSoid ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorSoid);
			sb.AppendLine("AdvisorName ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorName);
			sb.AppendLine("IsStudent ".PadRight(fieldNameMaxWidth, '.') + " " + IsStudent.ToString());
			sb.AppendLine("IsAdvisor ".PadRight(fieldNameMaxWidth, '.') + " " + IsAdvisor.ToString());
			sb.AppendLine("IsTrustee ".PadRight(fieldNameMaxWidth, '.') + " " + IsTrustee.ToString());
			sb.AppendLine("YearInCollege ".PadRight(fieldNameMaxWidth, '.') + " " + YearInCollege);
			sb.AppendLine("DocumentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentSoid);
			sb.AppendLine("RSVP ".PadRight(fieldNameMaxWidth, '.') + " " + RSVP.ToString());
			sb.AppendLine("RSVPTimestamp ".PadRight(fieldNameMaxWidth, '.') + " " + RSVPTimestamp);
			sb.AppendLine("Attending ".PadRight(fieldNameMaxWidth, '.') + " " + Attending.ToString());
			sb.AppendLine("Preference ".PadRight(fieldNameMaxWidth, '.') + " " + Preference);
			sb.AppendLine("Present ".PadRight(fieldNameMaxWidth, '.') + " " + Present.ToString());
			sb.AppendLine("Comment ".PadRight(fieldNameMaxWidth, '.') + " " + Comment);
			sb.AppendLine("EmailSoid ".PadRight(fieldNameMaxWidth, '.') + " " + EmailSoid);
			sb.AppendLine("Driver ".PadRight(fieldNameMaxWidth, '.') + " " + Driver.ToString());
			sb.AppendLine("TableNumber ".PadRight(fieldNameMaxWidth, '.') + " " + TableNumber.ToString());
			sb.AppendLine("Order ".PadRight(fieldNameMaxWidth, '.') + " " + Order.ToString());
			sb.AppendLine("Guests ".PadRight(fieldNameMaxWidth, '.') + " " + Guests.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">BanquetSoid [" + BanquetSoid + "]< ");
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">MemberName [" + MemberName + "]< ");
			sb.Append(">AdvisorSoid [" + AdvisorSoid + "]< ");
			sb.Append(">AdvisorName [" + AdvisorName + "]< ");
			sb.Append(">IsStudent [" + IsStudent.ToString() + "]< ");
			sb.Append(">IsAdvisor [" + IsAdvisor.ToString() + "]< ");
			sb.Append(">IsTrustee [" + IsTrustee.ToString() + "]< ");
			sb.Append(">YearInCollege [" + YearInCollege + "]< ");
			sb.Append(">DocumentSoid [" + DocumentSoid + "]< ");
			sb.Append(">RSVP [" + RSVP.ToString() + "]< ");
			sb.Append(">RSVPTimestamp [" + RSVPTimestamp + "]< ");
			sb.Append(">Attending [" + Attending.ToString() + "]< ");
			sb.Append(">Preference [" + Preference + "]< ");
			sb.Append(">Present [" + Present.ToString() + "]< ");
			sb.Append(">Comment [" + Comment + "]< ");
			sb.Append(">EmailSoid [" + EmailSoid + "]< ");
			sb.Append(">Driver [" + Driver.ToString() + "]< ");
			sb.Append(">TableNumber [" + TableNumber.ToString() + "]< ");
			sb.Append(">Order [" + Order.ToString() + "]< ");
			sb.Append(">Guests [" + Guests.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
