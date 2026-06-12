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
	public partial class Report : Model, IModel
	{
		public const string FIELD_REPORTTYPE = "ReportType";
		public const string FIELD_REPORTSOID = "ReportSoid";
		public const string FIELD_ORIGINATORNAME = "OriginatorName";
		public const string FIELD_ORIGINATORSOID = "OriginatorSoid";
		public const string FIELD_REPORTFULLNAME = "ReportFullName";
		public const string FIELD_RECORDCOUNT = "RecordCount";


		public enum Fields
		{
			ReportType,
			ReportSoid,
			OriginatorName,
			OriginatorSoid,
			ReportFullName,
			RecordCount,

		}



		public string ReportType { set; get; }
		public string ReportSoid { set; get; }
		public string OriginatorName { set; get; }
		public string OriginatorSoid { set; get; }
		public string ReportFullName { set; get; }
		public int RecordCount { set; get; }


		public Report() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "ReportType": return ReportType;
				case "ReportSoid": return ReportSoid;
				case "OriginatorName": return OriginatorName;
				case "OriginatorSoid": return OriginatorSoid;
				case "ReportFullName": return ReportFullName;
				case "RecordCount": return RecordCount;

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
					case "ReportType": _changed = ReportType != _data; ReportType = _data; break;
					case "ReportSoid": _changed = ReportSoid != _data; ReportSoid = _data; break;
					case "OriginatorName": _changed = OriginatorName != _data; OriginatorName = _data; break;
					case "OriginatorSoid": _changed = OriginatorSoid != _data; OriginatorSoid = _data; break;
					case "ReportFullName": _changed = ReportFullName != _data; ReportFullName = _data; break;
					case "RecordCount": int iRecordCount = 0; if (int.TryParse(_data, out iRecordCount)) { _changed = RecordCount != iRecordCount; RecordCount = iRecordCount; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 16;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("ReportType ".PadRight(fieldNameMaxWidth, '.') + " " + ReportType);
			sb.AppendLine("ReportSoid ".PadRight(fieldNameMaxWidth, '.') + " " + ReportSoid);
			sb.AppendLine("OriginatorName ".PadRight(fieldNameMaxWidth, '.') + " " + OriginatorName);
			sb.AppendLine("OriginatorSoid ".PadRight(fieldNameMaxWidth, '.') + " " + OriginatorSoid);
			sb.AppendLine("ReportFullName ".PadRight(fieldNameMaxWidth, '.') + " " + ReportFullName);
			sb.AppendLine("RecordCount ".PadRight(fieldNameMaxWidth, '.') + " " + RecordCount.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">ReportType [" + ReportType + "]< ");
			sb.Append(">ReportSoid [" + ReportSoid + "]< ");
			sb.Append(">OriginatorName [" + OriginatorName + "]< ");
			sb.Append(">OriginatorSoid [" + OriginatorSoid + "]< ");
			sb.Append(">ReportFullName [" + ReportFullName + "]< ");
			sb.Append(">RecordCount [" + RecordCount.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
