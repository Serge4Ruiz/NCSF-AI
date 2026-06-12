using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.NominationProcess
{
	public partial class SchoolAddress : Model, IModel
	{
		public const string FIELD_TYPE = "Type";
		public const string FIELD_STREET = "Street";
		public const string FIELD_LINE2 = "Line2";
		public const string FIELD_CITY = "City";
		public const string FIELD_STATE = "State";
		public const string FIELD_ZIP = "Zip";
		public const string FIELD_ZIPCODE = "ZipCode";
		public const string FIELD_ACTIVE = "Active";
		public const string FIELD_PRIMARY = "Primary";


		public enum Fields
		{
			Type,
			Street,
			Line2,
			City,
			State,
			Zip,
			ZipCode,
			Active,
			Primary,

		}



		public string Type { set; get; }
		public string Street { set; get; }
		public string Line2 { set; get; }
		public string City { set; get; }
		public string State { set; get; }
		public string Zip { set; get; }
		public string ZipCode { set; get; }
		public bool Active { set; get; }
		public bool Primary { set; get; }


		public SchoolAddress() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Type": return Type;
				case "Street": return Street;
				case "Line2": return Line2;
				case "City": return City;
				case "State": return State;
				case "Zip": return Zip;
				case "ZipCode": return ZipCode;
				case "Active": return Active;
				case "Primary": return Primary;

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
					case "Type": _changed = Type != _data; Type = _data; break;
					case "Street": _changed = Street != _data; Street = _data; break;
					case "Line2": _changed = Line2 != _data; Line2 = _data; break;
					case "City": _changed = City != _data; City = _data; break;
					case "State": _changed = State != _data; State = _data; break;
					case "Zip": _changed = Zip != _data; Zip = _data; break;
					case "ZipCode": _changed = ZipCode != _data; ZipCode = _data; break;
					case "Active": bool bActive = false; if (bool.TryParse(_data, out bActive)) {  _changed = Active != bActive; Active = bActive; }; break;
					case "Primary": bool bPrimary = false; if (bool.TryParse(_data, out bPrimary)) {  _changed = Primary != bPrimary; Primary = bPrimary; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 9;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("Type ".PadRight(fieldNameMaxWidth, '.') + " " + Type);
			sb.AppendLine("Street ".PadRight(fieldNameMaxWidth, '.') + " " + Street);
			sb.AppendLine("Line2 ".PadRight(fieldNameMaxWidth, '.') + " " + Line2);
			sb.AppendLine("City ".PadRight(fieldNameMaxWidth, '.') + " " + City);
			sb.AppendLine("State ".PadRight(fieldNameMaxWidth, '.') + " " + State);
			sb.AppendLine("Zip ".PadRight(fieldNameMaxWidth, '.') + " " + Zip);
			sb.AppendLine("ZipCode ".PadRight(fieldNameMaxWidth, '.') + " " + ZipCode);
			sb.AppendLine("Active ".PadRight(fieldNameMaxWidth, '.') + " " + Active.ToString());
			sb.AppendLine("Primary ".PadRight(fieldNameMaxWidth, '.') + " " + Primary.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Type [" + Type + "]< ");
			sb.Append(">Street [" + Street + "]< ");
			sb.Append(">Line2 [" + Line2 + "]< ");
			sb.Append(">City [" + City + "]< ");
			sb.Append(">State [" + State + "]< ");
			sb.Append(">Zip [" + Zip + "]< ");
			sb.Append(">ZipCode [" + ZipCode + "]< ");
			sb.Append(">Active [" + Active.ToString() + "]< ");
			sb.Append(">Primary [" + Primary.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
