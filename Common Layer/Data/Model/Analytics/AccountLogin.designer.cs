using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Analytics
{
	public partial class AccountLogin : Model, IModel
	{
		public const string FIELD_MEMBERNAME = "MemberName";
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_LOGGEDINON = "LoggedInOn";
		public const string FIELD_BROWSER = "Browser";
		public const string FIELD_LOGGEDOFFON = "LoggedOffOn";


		public enum Fields
		{
			MemberName,
			MemberSoid,
			LoggedInOn,
			Browser,
			LoggedOffOn,

		}



		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public DateTime LoggedInOn { set; get; }
		public string Browser { set; get; }
		public DateTime? LoggedOffOn { set; get; }


		public AccountLogin() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "MemberName": return MemberName;
				case "MemberSoid": return MemberSoid;
				case "LoggedInOn": return LoggedInOn;
				case "Browser": return Browser;
				case "LoggedOffOn": return LoggedOffOn;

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
					case "MemberName": _changed = MemberName != _data; MemberName = _data; break;
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "LoggedInOn": DateTime dateLoggedInOn = new DateTime(); if (DateTime.TryParse(_data, out dateLoggedInOn)) { _changed = LoggedInOn != dateLoggedInOn; LoggedInOn = dateLoggedInOn; }; break;
					case "Browser": _changed = Browser != _data; Browser = _data; break;
					case "LoggedOffOn": DateTime dateLoggedOffOn = new DateTime(); if (DateTime.TryParse(_data, out dateLoggedOffOn)) { _changed = LoggedOffOn != dateLoggedOffOn; LoggedOffOn = dateLoggedOffOn; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 13;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("LoggedInOn ".PadRight(fieldNameMaxWidth, '.') + " " + LoggedInOn.ToString());
			sb.AppendLine("Browser ".PadRight(fieldNameMaxWidth, '.') + " " + Browser);
			sb.AppendLine("LoggedOffOn ".PadRight(fieldNameMaxWidth, '.') + " " + LoggedOffOn.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">MemberName [" + MemberName + "]< ");
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">LoggedInOn [" + LoggedInOn.ToString() + "]< ");
			sb.Append(">Browser [" + Browser + "]< ");
			sb.Append(">LoggedOffOn [" + LoggedOffOn.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
