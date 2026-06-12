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
	public partial class Address : Model, IModel
	{
		public const string FIELD_BUSINESSNAME = "BusinessName";
		public const string FIELD_TYPE = "Type";
		public const string FIELD_STREET = "Street";
		public const string FIELD_LINE2 = "Line2";
		public const string FIELD_CITY = "City";
		public const string FIELD_STATE = "State";
		public const string FIELD_ZIPCODE = "ZipCode";
		public const string FIELD_VERIFIED = "Verified";
		public const string FIELD_ACTIVE = "Active";
		public const string FIELD_PRIMARY = "Primary";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_ERROR = "Error";


		public enum Fields
		{
			BusinessName,
			Type,
			Street,
			Line2,
			City,
			State,
			ZipCode,
			Verified,
			Active,
			Primary,
			Notes,
			Error,

		}



		public string BusinessName { set; get; }
		public string Type { set; get; }
		public string Street { set; get; }
		public string Line2 { set; get; }
		public string City { set; get; }
		public string State { set; get; }
		public string ZipCode { set; get; }
		public bool Verified { set; get; }
		public bool Active { set; get; }
		public bool Primary { set; get; }
		public string Notes { set; get; }
		public string Error { set; get; }


		public Address() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "BusinessName": return BusinessName;
				case "Type": return Type;
				case "Street": return Street;
				case "Line2": return Line2;
				case "City": return City;
				case "State": return State;
				case "ZipCode": return ZipCode;
				case "Verified": return Verified;
				case "Active": return Active;
				case "Primary": return Primary;
				case "Notes": return Notes;
				case "Error": return Error;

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
					case "BusinessName": _changed = BusinessName != _data; BusinessName = _data; break;
					case "Type": _changed = Type != _data; Type = _data; break;
					case "Street": _changed = Street != _data; Street = _data; break;
					case "Line2": _changed = Line2 != _data; Line2 = _data; break;
					case "City": _changed = City != _data; City = _data; break;
					case "State": _changed = State != _data; State = _data; break;
					case "ZipCode": _changed = ZipCode != _data; ZipCode = _data; break;
					case "Verified": bool bVerified = false; if (bool.TryParse(_data, out bVerified)) {  _changed = Verified != bVerified; Verified = bVerified; }; break;
					case "Active": bool bActive = false; if (bool.TryParse(_data, out bActive)) {  _changed = Active != bActive; Active = bActive; }; break;
					case "Primary": bool bPrimary = false; if (bool.TryParse(_data, out bPrimary)) {  _changed = Primary != bPrimary; Primary = bPrimary; }; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;
					case "Error": _changed = Error != _data; Error = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 14;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("BusinessName ".PadRight(fieldNameMaxWidth, '.') + " " + BusinessName);
			sb.AppendLine("Type ".PadRight(fieldNameMaxWidth, '.') + " " + Type);
			sb.AppendLine("Street ".PadRight(fieldNameMaxWidth, '.') + " " + Street);
			sb.AppendLine("Line2 ".PadRight(fieldNameMaxWidth, '.') + " " + Line2);
			sb.AppendLine("City ".PadRight(fieldNameMaxWidth, '.') + " " + City);
			sb.AppendLine("State ".PadRight(fieldNameMaxWidth, '.') + " " + State);
			sb.AppendLine("ZipCode ".PadRight(fieldNameMaxWidth, '.') + " " + ZipCode);
			sb.AppendLine("Verified ".PadRight(fieldNameMaxWidth, '.') + " " + Verified.ToString());
			sb.AppendLine("Active ".PadRight(fieldNameMaxWidth, '.') + " " + Active.ToString());
			sb.AppendLine("Primary ".PadRight(fieldNameMaxWidth, '.') + " " + Primary.ToString());
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("Error ".PadRight(fieldNameMaxWidth, '.') + " " + Error);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">BusinessName [" + BusinessName + "]< ");
			sb.Append(">Type [" + Type + "]< ");
			sb.Append(">Street [" + Street + "]< ");
			sb.Append(">Line2 [" + Line2 + "]< ");
			sb.Append(">City [" + City + "]< ");
			sb.Append(">State [" + State + "]< ");
			sb.Append(">ZipCode [" + ZipCode + "]< ");
			sb.Append(">Verified [" + Verified.ToString() + "]< ");
			sb.Append(">Active [" + Active.ToString() + "]< ");
			sb.Append(">Primary [" + Primary.ToString() + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">Error [" + Error + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
