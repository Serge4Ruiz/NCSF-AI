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
	public partial class AccountUsage : Model, IModel
	{
		public const string FIELD_MEMBERNAME = "MemberName";
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_CALLEDON = "CalledOn";
		public const string FIELD_URL = "URL";


		public enum Fields
		{
			MemberName,
			MemberSoid,
			CalledOn,
			URL,

		}



		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public DateTime CalledOn { set; get; }
		public string URL { set; get; }


		public AccountUsage() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "MemberName": return MemberName;
				case "MemberSoid": return MemberSoid;
				case "CalledOn": return CalledOn;
				case "URL": return URL;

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
					case "CalledOn": DateTime dateCalledOn = new DateTime(); if (DateTime.TryParse(_data, out dateCalledOn)) { _changed = CalledOn != dateCalledOn; CalledOn = dateCalledOn; }; break;
					case "URL": _changed = URL != _data; URL = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 12;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("CalledOn ".PadRight(fieldNameMaxWidth, '.') + " " + CalledOn.ToString());
			sb.AppendLine("URL ".PadRight(fieldNameMaxWidth, '.') + " " + URL);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">MemberName [" + MemberName + "]< ");
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">CalledOn [" + CalledOn.ToString() + "]< ");
			sb.Append(">URL [" + URL + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
