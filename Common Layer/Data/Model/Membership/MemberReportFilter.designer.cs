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
	public partial class MemberReportFilter : Model, IModel
	{
		public const string FIELD_FIELDNAME = "FieldName";
		public const string FIELD_FIELDVALUE = "FieldValue";
		public const string FIELD_RANBY = "RanBy";
		public const string FIELD_FILENAME = "FileName";


		public enum Fields
		{
			FieldName,
			FieldValue,
			RanBy,
			FileName,

		}



		public string FieldName { set; get; }
		public string FieldValue { set; get; }
		public string RanBy { set; get; }
		public string FileName { set; get; }


		public MemberReportFilter() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "FieldName": return FieldName;
				case "FieldValue": return FieldValue;
				case "RanBy": return RanBy;
				case "FileName": return FileName;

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
					case "FieldValue": _changed = FieldValue != _data; FieldValue = _data; break;
					case "RanBy": _changed = RanBy != _data; RanBy = _data; break;
					case "FileName": _changed = FileName != _data; FileName = _data; break;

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
			sb.AppendLine("FieldName ".PadRight(fieldNameMaxWidth, '.') + " " + FieldName);
			sb.AppendLine("FieldValue ".PadRight(fieldNameMaxWidth, '.') + " " + FieldValue);
			sb.AppendLine("RanBy ".PadRight(fieldNameMaxWidth, '.') + " " + RanBy);
			sb.AppendLine("FileName ".PadRight(fieldNameMaxWidth, '.') + " " + FileName);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">FieldName [" + FieldName + "]< ");
			sb.Append(">FieldValue [" + FieldValue + "]< ");
			sb.Append(">RanBy [" + RanBy + "]< ");
			sb.Append(">FileName [" + FileName + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
