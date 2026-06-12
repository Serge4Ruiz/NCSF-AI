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
	public partial class PhoneNumber : Model, IModel
	{
		public const string FIELD_TYPE = "Type";
		public const string FIELD_NAME = "Name";
		public const string FIELD_NUMBER = "Number";
		public const string FIELD_EXTENSION = "Extension";
		public const string FIELD_ACTIVE = "Active";
		public const string FIELD_VERIFIED = "Verified";
		public const string FIELD_PRIMARY = "Primary";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_ERROR = "Error";


		public enum Fields
		{
			Type,
			Name,
			Number,
			Extension,
			Active,
			Verified,
			Primary,
			Notes,
			Error,

		}



		public string Type { set; get; }
		public string Name { set; get; }
		public string Number { set; get; }
		public string Extension { set; get; }
		public bool Active { set; get; }
		public bool Verified { set; get; }
		public bool Primary { set; get; }
		public string Notes { set; get; }
		public string Error { set; get; }


		public PhoneNumber() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Type": return Type;
				case "Name": return Name;
				case "Number": return Number;
				case "Extension": return Extension;
				case "Active": return Active;
				case "Verified": return Verified;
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
					case "Type": _changed = Type != _data; Type = _data; break;
					case "Name": _changed = Name != _data; Name = _data; break;
					case "Number": _changed = Number != _data; Number = _data; break;
					case "Extension": _changed = Extension != _data; Extension = _data; break;
					case "Active": bool bActive = false; if (bool.TryParse(_data, out bActive)) {  _changed = Active != bActive; Active = bActive; }; break;
					case "Verified": bool bVerified = false; if (bool.TryParse(_data, out bVerified)) {  _changed = Verified != bVerified; Verified = bVerified; }; break;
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
			int fieldNameMaxWidth = 11;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("Type ".PadRight(fieldNameMaxWidth, '.') + " " + Type);
			sb.AppendLine("Name ".PadRight(fieldNameMaxWidth, '.') + " " + Name);
			sb.AppendLine("Number ".PadRight(fieldNameMaxWidth, '.') + " " + Number);
			sb.AppendLine("Extension ".PadRight(fieldNameMaxWidth, '.') + " " + Extension);
			sb.AppendLine("Active ".PadRight(fieldNameMaxWidth, '.') + " " + Active.ToString());
			sb.AppendLine("Verified ".PadRight(fieldNameMaxWidth, '.') + " " + Verified.ToString());
			sb.AppendLine("Primary ".PadRight(fieldNameMaxWidth, '.') + " " + Primary.ToString());
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("Error ".PadRight(fieldNameMaxWidth, '.') + " " + Error);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Type [" + Type + "]< ");
			sb.Append(">Name [" + Name + "]< ");
			sb.Append(">Number [" + Number + "]< ");
			sb.Append(">Extension [" + Extension + "]< ");
			sb.Append(">Active [" + Active.ToString() + "]< ");
			sb.Append(">Verified [" + Verified.ToString() + "]< ");
			sb.Append(">Primary [" + Primary.ToString() + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">Error [" + Error + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
