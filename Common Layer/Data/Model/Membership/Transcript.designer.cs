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
	public partial class Transcript : Model, IModel
	{
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_UNIVERSITY = "University";
		public const string FIELD_GPA = "GPA";
		public const string FIELD_PERIODSTART = "PeriodStart";
		public const string FIELD_PERIODEND = "PeriodEnd";
		public const string FIELD_REPORTEDON = "ReportedOn";
		public const string FIELD_COMMENT = "Comment";
		public const string FIELD_FILEMAKERPROSOID = "FileMakerProSoid";
		public const string FIELD_ERROR = "Error";
		public const string FIELD_PERIODSTARTDATE = "PeriodStartDate";
		public const string FIELD_PERIODENDDATE = "PeriodEndDate";
		public const string FIELD_REPORTEDONDATE = "ReportedOnDate";


		public enum Fields
		{
			MemberSoid,
			University,
			GPA,
			PeriodStart,
			PeriodEnd,
			ReportedOn,
			Comment,
			FileMakerProSoid,
			Error,
			PeriodStartDate,
			PeriodEndDate,
			ReportedOnDate,

		}



		public string MemberSoid { set; get; }
		public string University { set; get; }
		public float GPA { set; get; }
		public DateTime PeriodStart { set; get; }
		public DateTime PeriodEnd { set; get; }
		public DateTime ReportedOn { set; get; }
		public string Comment { set; get; }
		public string FileMakerProSoid { set; get; }
		public string Error { set; get; }
		public string PeriodStartDate { set; get; }
		public string PeriodEndDate { set; get; }
		public string ReportedOnDate { set; get; }


		public Transcript() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "MemberSoid": return MemberSoid;
				case "University": return University;
				case "GPA": return GPA;
				case "PeriodStart": return PeriodStart;
				case "PeriodEnd": return PeriodEnd;
				case "ReportedOn": return ReportedOn;
				case "Comment": return Comment;
				case "FileMakerProSoid": return FileMakerProSoid;
				case "Error": return Error;
				case "PeriodStartDate": return PeriodStartDate;
				case "PeriodEndDate": return PeriodEndDate;
				case "ReportedOnDate": return ReportedOnDate;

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
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "University": _changed = University != _data; University = _data; break;
					case "GPA": float fGPA = 0f; if (float.TryParse(_data, out fGPA)) { _changed = GPA != fGPA; GPA = fGPA; }; break;
					case "PeriodStart": DateTime datePeriodStart = new DateTime(); if (DateTime.TryParse(_data, out datePeriodStart)) { _changed = PeriodStart != datePeriodStart; PeriodStart = datePeriodStart; }; break;
					case "PeriodEnd": DateTime datePeriodEnd = new DateTime(); if (DateTime.TryParse(_data, out datePeriodEnd)) { _changed = PeriodEnd != datePeriodEnd; PeriodEnd = datePeriodEnd; }; break;
					case "ReportedOn": DateTime dateReportedOn = new DateTime(); if (DateTime.TryParse(_data, out dateReportedOn)) { _changed = ReportedOn != dateReportedOn; ReportedOn = dateReportedOn; }; break;
					case "Comment": _changed = Comment != _data; Comment = _data; break;
					case "FileMakerProSoid": _changed = FileMakerProSoid != _data; FileMakerProSoid = _data; break;
					case "Error": _changed = Error != _data; Error = _data; break;
					case "PeriodStartDate": _changed = PeriodStartDate != _data; PeriodStartDate = _data; break;
					case "PeriodEndDate": _changed = PeriodEndDate != _data; PeriodEndDate = _data; break;
					case "ReportedOnDate": _changed = ReportedOnDate != _data; ReportedOnDate = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 18;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("University ".PadRight(fieldNameMaxWidth, '.') + " " + University);
			sb.AppendLine("GPA ".PadRight(fieldNameMaxWidth, '.') + " " + GPA.ToString());
			sb.AppendLine("PeriodStart ".PadRight(fieldNameMaxWidth, '.') + " " + PeriodStart.ToString());
			sb.AppendLine("PeriodEnd ".PadRight(fieldNameMaxWidth, '.') + " " + PeriodEnd.ToString());
			sb.AppendLine("ReportedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ReportedOn.ToString());
			sb.AppendLine("Comment ".PadRight(fieldNameMaxWidth, '.') + " " + Comment);
			sb.AppendLine("FileMakerProSoid ".PadRight(fieldNameMaxWidth, '.') + " " + FileMakerProSoid);
			sb.AppendLine("Error ".PadRight(fieldNameMaxWidth, '.') + " " + Error);
			sb.AppendLine("PeriodStartDate ".PadRight(fieldNameMaxWidth, '.') + " " + PeriodStartDate);
			sb.AppendLine("PeriodEndDate ".PadRight(fieldNameMaxWidth, '.') + " " + PeriodEndDate);
			sb.AppendLine("ReportedOnDate ".PadRight(fieldNameMaxWidth, '.') + " " + ReportedOnDate);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">University [" + University + "]< ");
			sb.Append(">GPA [" + GPA.ToString() + "]< ");
			sb.Append(">PeriodStart [" + PeriodStart.ToString() + "]< ");
			sb.Append(">PeriodEnd [" + PeriodEnd.ToString() + "]< ");
			sb.Append(">ReportedOn [" + ReportedOn.ToString() + "]< ");
			sb.Append(">Comment [" + Comment + "]< ");
			sb.Append(">FileMakerProSoid [" + FileMakerProSoid + "]< ");
			sb.Append(">Error [" + Error + "]< ");
			sb.Append(">PeriodStartDate [" + PeriodStartDate + "]< ");
			sb.Append(">PeriodEndDate [" + PeriodEndDate + "]< ");
			sb.Append(">ReportedOnDate [" + ReportedOnDate + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
