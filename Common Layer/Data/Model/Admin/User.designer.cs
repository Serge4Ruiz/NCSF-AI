using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Admin
{
	public partial class User : Model, IModel
	{
		public const string FIELD_USERNAME = "UserName";
		public const string FIELD_PASSWORD = "Password";
		public const string FIELD_SCREENNAME = "ScreenName";
		public const string FIELD_EMAILADDRESS = "EmailAddress";
		public const string FIELD_EXPIRESON = "ExpiresOn";
		public const string FIELD_ROLE = "Role";
		public const string FIELD_REFERENCE = "Reference";
		public const string FIELD_ISNEW = "IsNew";
		public const string FIELD_RESET = "Reset";


		public enum Fields
		{
			UserName,
			Password,
			ScreenName,
			EmailAddress,
			ExpiresOn,
			Role,
			Reference,
			IsNew,
			Reset,

		}



		public string UserName { set; get; }
		public string Password { set; get; }
		public string ScreenName { set; get; }
		public string EmailAddress { set; get; }
		public DateTime ExpiresOn { set; get; }
		public string Role { set; get; }
		public Guid Reference { set; get; }
		public bool IsNew { set; get; }
		public bool Reset { set; get; }


		public User() {
			Reference = Guid.NewGuid();
		}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "UserName": return UserName;
				case "Password": return Password;
				case "ScreenName": return ScreenName;
				case "EmailAddress": return EmailAddress;
				case "ExpiresOn": return ExpiresOn;
				case "Role": return Role;
				case "Reference": return Reference;
				case "IsNew": return IsNew;
				case "Reset": return Reset;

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
					case "UserName": _changed = UserName != _data; UserName = _data; break;
					case "Password": var password = new Password(data); _changed = !password.Match(Password); if (_changed) { Password = password.Value; _data = password.Value; _display = password.Value; } break;
					case "ScreenName": _changed = ScreenName != _data; ScreenName = _data; break;
					case "EmailAddress": _changed = EmailAddress != _data; EmailAddress = _data; break;
					case "ExpiresOn": DateTime dateExpiresOn = new DateTime(); if (DateTime.TryParse(_data, out dateExpiresOn)) { _changed = ExpiresOn != dateExpiresOn; ExpiresOn = dateExpiresOn; }; break;
					case "Role": _changed = Role != _data; Role = _data; break;

					case "IsNew": bool bIsNew = false; if (bool.TryParse(_data, out bIsNew)) {  _changed = IsNew != bIsNew; IsNew = bIsNew; }; break;
					case "Reset": bool bReset = false; if (bool.TryParse(_data, out bReset)) {  _changed = Reset != bReset; Reset = bReset; }; break;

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
			sb.AppendLine("UserName ".PadRight(fieldNameMaxWidth, '.') + " " + UserName);
			sb.AppendLine("Password ".PadRight(fieldNameMaxWidth, '.') + " " + Password);
			sb.AppendLine("ScreenName ".PadRight(fieldNameMaxWidth, '.') + " " + ScreenName);
			sb.AppendLine("EmailAddress ".PadRight(fieldNameMaxWidth, '.') + " " + EmailAddress);
			sb.AppendLine("ExpiresOn ".PadRight(fieldNameMaxWidth, '.') + " " + ExpiresOn.ToString());
			sb.AppendLine("Role ".PadRight(fieldNameMaxWidth, '.') + " " + Role);
			sb.AppendLine("Reference ".PadRight(fieldNameMaxWidth, '.') + " " + Reference.ToString());
			sb.AppendLine("IsNew ".PadRight(fieldNameMaxWidth, '.') + " " + IsNew.ToString());
			sb.AppendLine("Reset ".PadRight(fieldNameMaxWidth, '.') + " " + Reset.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">UserName [" + UserName + "]< ");
			sb.Append(">Password [" + Password + "]< ");
			sb.Append(">ScreenName [" + ScreenName + "]< ");
			sb.Append(">EmailAddress [" + EmailAddress + "]< ");
			sb.Append(">ExpiresOn [" + ExpiresOn.ToString() + "]< ");
			sb.Append(">Role [" + Role + "]< ");
			sb.Append(">Reference [" + Reference.ToString() + "]< ");
			sb.Append(">IsNew [" + IsNew.ToString() + "]< ");
			sb.Append(">Reset [" + Reset.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
