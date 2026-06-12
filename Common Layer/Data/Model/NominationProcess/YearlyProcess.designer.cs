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
	public partial class YearlyProcess : Model, IModel
	{
		public const string FIELD_YEAR = "Year";
		public const string FIELD_NOMINATIONSTARTDATE = "NominationStartDate";
		public const string FIELD_NOMINATIONENDDATE = "NominationEndDate";
		public const string FIELD_APPLICATIONSTARTDATE = "ApplicationStartDate";
		public const string FIELD_APPLICATIONENDDATE = "ApplicationEndDate";
		public const string FIELD_SELECTIONPKGDUEDATE = "SelectionPkgDueDate";
		public const string FIELD_SELECTIONMTGDATE = "SelectionMtgDate";
		public const string FIELD_INTERVIEWPKGDUEDATE = "InterviewPkgDueDate";
		public const string FIELD_INVITATIONSDUEDATE = "InvitationsDueDate";
		public const string FIELD_INTERVIEWDATE = "InterviewDate";
		public const string FIELD_DECISIONMTGDATE = "DecisionMtgDate";
		public const string FIELD_NOTIFICATIONDUEDATE = "NotificationDueDate";
		public const string FIELD_INTERVIEW = "Interview";


		public enum Fields
		{
			Year,
			NominationStartDate,
			NominationEndDate,
			ApplicationStartDate,
			ApplicationEndDate,
			SelectionPkgDueDate,
			SelectionMtgDate,
			InterviewPkgDueDate,
			InvitationsDueDate,
			InterviewDate,
			DecisionMtgDate,
			NotificationDueDate,
			Interview,

		}

		private Interview _Interview;


		public int Year { set; get; }
		public string NominationStartDate { set; get; }
		public string NominationEndDate { set; get; }
		public string ApplicationStartDate { set; get; }
		public string ApplicationEndDate { set; get; }
		public string SelectionPkgDueDate { set; get; }
		public string SelectionMtgDate { set; get; }
		public string InterviewPkgDueDate { set; get; }
		public string InvitationsDueDate { set; get; }
		public string InterviewDate { set; get; }
		public string DecisionMtgDate { set; get; }
		public string NotificationDueDate { set; get; }
		public Interview Interview { set { _Interview = value; } get { return _Interview ?? (_Interview = new Interview()); } }


		public YearlyProcess() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Year": return Year;
				case "NominationStartDate": return NominationStartDate;
				case "NominationEndDate": return NominationEndDate;
				case "ApplicationStartDate": return ApplicationStartDate;
				case "ApplicationEndDate": return ApplicationEndDate;
				case "SelectionPkgDueDate": return SelectionPkgDueDate;
				case "SelectionMtgDate": return SelectionMtgDate;
				case "InterviewPkgDueDate": return InterviewPkgDueDate;
				case "InvitationsDueDate": return InvitationsDueDate;
				case "InterviewDate": return InterviewDate;
				case "DecisionMtgDate": return DecisionMtgDate;
				case "NotificationDueDate": return NotificationDueDate;
				case "Interview": return Interview;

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
					case "Year": int iYear = 0; if (int.TryParse(_data, out iYear)) { _changed = Year != iYear; Year = iYear; }; break;
					case "NominationStartDate": _changed = NominationStartDate != _data; NominationStartDate = _data; break;
					case "NominationEndDate": _changed = NominationEndDate != _data; NominationEndDate = _data; break;
					case "ApplicationStartDate": _changed = ApplicationStartDate != _data; ApplicationStartDate = _data; break;
					case "ApplicationEndDate": _changed = ApplicationEndDate != _data; ApplicationEndDate = _data; break;
					case "SelectionPkgDueDate": _changed = SelectionPkgDueDate != _data; SelectionPkgDueDate = _data; break;
					case "SelectionMtgDate": _changed = SelectionMtgDate != _data; SelectionMtgDate = _data; break;
					case "InterviewPkgDueDate": _changed = InterviewPkgDueDate != _data; InterviewPkgDueDate = _data; break;
					case "InvitationsDueDate": _changed = InvitationsDueDate != _data; InvitationsDueDate = _data; break;
					case "InterviewDate": _changed = InterviewDate != _data; InterviewDate = _data; break;
					case "DecisionMtgDate": _changed = DecisionMtgDate != _data; DecisionMtgDate = _data; break;
					case "NotificationDueDate": _changed = NotificationDueDate != _data; NotificationDueDate = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 22;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("Year ".PadRight(fieldNameMaxWidth, '.') + " " + Year.ToString());
			sb.AppendLine("NominationStartDate ".PadRight(fieldNameMaxWidth, '.') + " " + NominationStartDate);
			sb.AppendLine("NominationEndDate ".PadRight(fieldNameMaxWidth, '.') + " " + NominationEndDate);
			sb.AppendLine("ApplicationStartDate ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationStartDate);
			sb.AppendLine("ApplicationEndDate ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationEndDate);
			sb.AppendLine("SelectionPkgDueDate ".PadRight(fieldNameMaxWidth, '.') + " " + SelectionPkgDueDate);
			sb.AppendLine("SelectionMtgDate ".PadRight(fieldNameMaxWidth, '.') + " " + SelectionMtgDate);
			sb.AppendLine("InterviewPkgDueDate ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewPkgDueDate);
			sb.AppendLine("InvitationsDueDate ".PadRight(fieldNameMaxWidth, '.') + " " + InvitationsDueDate);
			sb.AppendLine("InterviewDate ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewDate);
			sb.AppendLine("DecisionMtgDate ".PadRight(fieldNameMaxWidth, '.') + " " + DecisionMtgDate);
			sb.AppendLine("NotificationDueDate ".PadRight(fieldNameMaxWidth, '.') + " " + NotificationDueDate);
			sb.AppendLine("Interview ".PadRight(fieldNameMaxWidth, '.') + " " + Interview.ToRowString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Year [" + Year.ToString() + "]< ");
			sb.Append(">NominationStartDate [" + NominationStartDate + "]< ");
			sb.Append(">NominationEndDate [" + NominationEndDate + "]< ");
			sb.Append(">ApplicationStartDate [" + ApplicationStartDate + "]< ");
			sb.Append(">ApplicationEndDate [" + ApplicationEndDate + "]< ");
			sb.Append(">SelectionPkgDueDate [" + SelectionPkgDueDate + "]< ");
			sb.Append(">SelectionMtgDate [" + SelectionMtgDate + "]< ");
			sb.Append(">InterviewPkgDueDate [" + InterviewPkgDueDate + "]< ");
			sb.Append(">InvitationsDueDate [" + InvitationsDueDate + "]< ");
			sb.Append(">InterviewDate [" + InterviewDate + "]< ");
			sb.Append(">DecisionMtgDate [" + DecisionMtgDate + "]< ");
			sb.Append(">NotificationDueDate [" + NotificationDueDate + "]< ");
			sb.Append(">Interview [" + Interview.ToRowString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
