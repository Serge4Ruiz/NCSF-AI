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
	public partial class TaskHistory : Model, IModel
	{
		public const string FIELD_FIELDNAME = "FieldName";
		public const string FIELD_OLDVALUE = "OldValue";
		public const string FIELD_NEWVALUE = "NewValue";
		public const string FIELD_CHANGEBYSOID = "ChangeBySoid";
		public const string FIELD_CHANGEBYNAME = "ChangeByName";


		public enum Fields
		{
			FieldName,
			OldValue,
			NewValue,
			ChangeBySoid,
			ChangeByName,

		}



		public string FieldName { set; get; }
		public string OldValue { set; get; }
		public string NewValue { set; get; }
		public string ChangeBySoid { set; get; }
		public string ChangeByName { set; get; }


		public TaskHistory() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "FieldName": return FieldName;
				case "OldValue": return OldValue;
				case "NewValue": return NewValue;
				case "ChangeBySoid": return ChangeBySoid;
				case "ChangeByName": return ChangeByName;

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
					case "FieldName": _changed = FieldName != _data; FieldName = _data; break;
					case "OldValue": _changed = OldValue != _data; OldValue = _data; break;
					case "NewValue": _changed = NewValue != _data; NewValue = _data; break;
					case "ChangeBySoid": _changed = ChangeBySoid != _data; ChangeBySoid = _data; break;
					case "ChangeByName": _changed = ChangeByName != _data; ChangeByName = _data; break;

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
			sb.AppendLine("FieldName ".PadRight(fieldNameMaxWidth, '.') + " " + FieldName);
			sb.AppendLine("OldValue ".PadRight(fieldNameMaxWidth, '.') + " " + OldValue);
			sb.AppendLine("NewValue ".PadRight(fieldNameMaxWidth, '.') + " " + NewValue);
			sb.AppendLine("ChangeBySoid ".PadRight(fieldNameMaxWidth, '.') + " " + ChangeBySoid);
			sb.AppendLine("ChangeByName ".PadRight(fieldNameMaxWidth, '.') + " " + ChangeByName);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">FieldName [" + FieldName + "]< ");
			sb.Append(">OldValue [" + OldValue + "]< ");
			sb.Append(">NewValue [" + NewValue + "]< ");
			sb.Append(">ChangeBySoid [" + ChangeBySoid + "]< ");
			sb.Append(">ChangeByName [" + ChangeByName + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
