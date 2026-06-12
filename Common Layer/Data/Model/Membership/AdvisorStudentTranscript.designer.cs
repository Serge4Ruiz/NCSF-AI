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
	public partial class AdvisorStudentTranscript : Model, IModel
	{
		public const string FIELD_GPA = "GPA";
		public const string FIELD_PERIODSTART = "PeriodStart";
		public const string FIELD_PERIODEND = "PeriodEnd";
		public const string FIELD_REPORTEDON = "ReportedOn";
		public const string FIELD_COMMENT = "Comment";


		public enum Fields
		{
			GPA,
			PeriodStart,
			PeriodEnd,
			ReportedOn,
			Comment,

		}



		public string GPA { set; get; }
		public string PeriodStart { set; get; }
		public string PeriodEnd { set; get; }
		public string ReportedOn { set; get; }
		public string Comment { set; get; }


		public AdvisorStudentTranscript() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "GPA": return GPA;
				case "PeriodStart": return PeriodStart;
				case "PeriodEnd": return PeriodEnd;
				case "ReportedOn": return ReportedOn;
				case "Comment": return Comment;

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
					case "GPA": _changed = GPA != _data; GPA = _data; break;
					case "PeriodStart": _changed = PeriodStart != _data; PeriodStart = _data; break;
					case "PeriodEnd": _changed = PeriodEnd != _data; PeriodEnd = _data; break;
					case "ReportedOn": _changed = ReportedOn != _data; ReportedOn = _data; break;
					case "Comment": _changed = Comment != _data; Comment = _data; break;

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
			sb.AppendLine("GPA ".PadRight(fieldNameMaxWidth, '.') + " " + GPA);
			sb.AppendLine("PeriodStart ".PadRight(fieldNameMaxWidth, '.') + " " + PeriodStart);
			sb.AppendLine("PeriodEnd ".PadRight(fieldNameMaxWidth, '.') + " " + PeriodEnd);
			sb.AppendLine("ReportedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ReportedOn);
			sb.AppendLine("Comment ".PadRight(fieldNameMaxWidth, '.') + " " + Comment);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">GPA [" + GPA + "]< ");
			sb.Append(">PeriodStart [" + PeriodStart + "]< ");
			sb.Append(">PeriodEnd [" + PeriodEnd + "]< ");
			sb.Append(">ReportedOn [" + ReportedOn + "]< ");
			sb.Append(">Comment [" + Comment + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
