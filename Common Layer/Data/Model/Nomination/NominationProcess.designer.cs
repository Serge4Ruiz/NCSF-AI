using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class NominationProcess : Model, IModel
	{
		public const string FIELD_YEAR = "Year";
		public const string FIELD_NOMINATIONSTARTON = "NominationStartOn";
		public const string FIELD_NOMINATIONSTARTDATE = "NominationStartDate";
		public const string FIELD_NOMINATIONENDON = "NominationEndOn";
		public const string FIELD_NOMINATIONENDDATE = "NominationEndDate";
		public const string FIELD_APPLICATIONSTARTON = "ApplicationStartOn";
		public const string FIELD_APPLICATIONSTARTDATE = "ApplicationStartDate";
		public const string FIELD_APPLICATIONENDON = "ApplicationEndOn";
		public const string FIELD_APPLICATIONENDDATE = "ApplicationEndDate";
		public const string FIELD_SELECTIONPKGDUEON = "SelectionPkgDueOn";
		public const string FIELD_SELECTIONPKGDUEDATE = "SelectionPkgDueDate";
		public const string FIELD_SELECTIONMTGON = "SelectionMtgOn";
		public const string FIELD_SELECTIONMTGDATE = "SelectionMtgDate";
		public const string FIELD_INTERVIEWPKGDUEON = "InterviewPkgDueOn";
		public const string FIELD_INTERVIEWPKGDUEDATE = "InterviewPkgDueDate";
		public const string FIELD_INVITATIONSDUEON = "InvitationsDueOn";
		public const string FIELD_INVITATIONSDUEDATE = "InvitationsDueDate";
		public const string FIELD_INTERVIEWON = "InterviewOn";
		public const string FIELD_INTERVIEWDATE = "InterviewDate";
		public const string FIELD_DECISIONMTGON = "DecisionMtgOn";
		public const string FIELD_DECISIONMTGDATE = "DecisionMtgDate";
		public const string FIELD_NOTIFICATIONDUEON = "NotificationDueOn";
		public const string FIELD_NOTIFICATIONDUEDATE = "NotificationDueDate";
		public const string FIELD_NOMINATIONS = "Nominations";
		public const string FIELD_INTERVIEW = "Interview";


		public enum Fields
		{
			Year,
			NominationStartOn,
			NominationStartDate,
			NominationEndOn,
			NominationEndDate,
			ApplicationStartOn,
			ApplicationStartDate,
			ApplicationEndOn,
			ApplicationEndDate,
			SelectionPkgDueOn,
			SelectionPkgDueDate,
			SelectionMtgOn,
			SelectionMtgDate,
			InterviewPkgDueOn,
			InterviewPkgDueDate,
			InvitationsDueOn,
			InvitationsDueDate,
			InterviewOn,
			InterviewDate,
			DecisionMtgOn,
			DecisionMtgDate,
			NotificationDueOn,
			NotificationDueDate,
			Nominations,
			Interview,

		}

		private List<Nomination> _nominations;
		private Interview _Interview;


		public int Year { set; get; }
		public DateTime? NominationStartOn { set; get; }
		public string NominationStartDate { set; get; }
		public DateTime? NominationEndOn { set; get; }
		public string NominationEndDate { set; get; }
		public DateTime? ApplicationStartOn { set; get; }
		public string ApplicationStartDate { set; get; }
		public DateTime? ApplicationEndOn { set; get; }
		public string ApplicationEndDate { set; get; }
		public DateTime? SelectionPkgDueOn { set; get; }
		public string SelectionPkgDueDate { set; get; }
		public DateTime? SelectionMtgOn { set; get; }
		public string SelectionMtgDate { set; get; }
		public DateTime? InterviewPkgDueOn { set; get; }
		public string InterviewPkgDueDate { set; get; }
		public DateTime? InvitationsDueOn { set; get; }
		public string InvitationsDueDate { set; get; }
		public DateTime? InterviewOn { set; get; }
		public string InterviewDate { set; get; }
		public DateTime? DecisionMtgOn { set; get; }
		public string DecisionMtgDate { set; get; }
		public DateTime? NotificationDueOn { set; get; }
		public string NotificationDueDate { set; get; }
		public List<Nomination> Nominations { set { _nominations = value; } get { return _nominations ?? (_nominations = new List<Nomination>()); } }
		public Interview Interview { set { _Interview = value; } get { return _Interview ?? (_Interview = new Interview()); } }


		public NominationProcess() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Year": return Year;
				case "NominationStartOn": return NominationStartOn;
				case "NominationStartDate": return NominationStartDate;
				case "NominationEndOn": return NominationEndOn;
				case "NominationEndDate": return NominationEndDate;
				case "ApplicationStartOn": return ApplicationStartOn;
				case "ApplicationStartDate": return ApplicationStartDate;
				case "ApplicationEndOn": return ApplicationEndOn;
				case "ApplicationEndDate": return ApplicationEndDate;
				case "SelectionPkgDueOn": return SelectionPkgDueOn;
				case "SelectionPkgDueDate": return SelectionPkgDueDate;
				case "SelectionMtgOn": return SelectionMtgOn;
				case "SelectionMtgDate": return SelectionMtgDate;
				case "InterviewPkgDueOn": return InterviewPkgDueOn;
				case "InterviewPkgDueDate": return InterviewPkgDueDate;
				case "InvitationsDueOn": return InvitationsDueOn;
				case "InvitationsDueDate": return InvitationsDueDate;
				case "InterviewOn": return InterviewOn;
				case "InterviewDate": return InterviewDate;
				case "DecisionMtgOn": return DecisionMtgOn;
				case "DecisionMtgDate": return DecisionMtgDate;
				case "NotificationDueOn": return NotificationDueOn;
				case "NotificationDueDate": return NotificationDueDate;
				case "Nominations": return Nominations;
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
					case "NominationStartOn": DateTime dateNominationStartOn = new DateTime(); if (DateTime.TryParse(_data, out dateNominationStartOn)) { _changed = NominationStartOn != dateNominationStartOn; NominationStartOn = dateNominationStartOn; }; break;
					case "NominationStartDate": _changed = NominationStartDate != _data; NominationStartDate = _data; break;
					case "NominationEndOn": DateTime dateNominationEndOn = new DateTime(); if (DateTime.TryParse(_data, out dateNominationEndOn)) { _changed = NominationEndOn != dateNominationEndOn; NominationEndOn = dateNominationEndOn; }; break;
					case "NominationEndDate": _changed = NominationEndDate != _data; NominationEndDate = _data; break;
					case "ApplicationStartOn": DateTime dateApplicationStartOn = new DateTime(); if (DateTime.TryParse(_data, out dateApplicationStartOn)) { _changed = ApplicationStartOn != dateApplicationStartOn; ApplicationStartOn = dateApplicationStartOn; }; break;
					case "ApplicationStartDate": _changed = ApplicationStartDate != _data; ApplicationStartDate = _data; break;
					case "ApplicationEndOn": DateTime dateApplicationEndOn = new DateTime(); if (DateTime.TryParse(_data, out dateApplicationEndOn)) { _changed = ApplicationEndOn != dateApplicationEndOn; ApplicationEndOn = dateApplicationEndOn; }; break;
					case "ApplicationEndDate": _changed = ApplicationEndDate != _data; ApplicationEndDate = _data; break;
					case "SelectionPkgDueOn": DateTime dateSelectionPkgDueOn = new DateTime(); if (DateTime.TryParse(_data, out dateSelectionPkgDueOn)) { _changed = SelectionPkgDueOn != dateSelectionPkgDueOn; SelectionPkgDueOn = dateSelectionPkgDueOn; }; break;
					case "SelectionPkgDueDate": _changed = SelectionPkgDueDate != _data; SelectionPkgDueDate = _data; break;
					case "SelectionMtgOn": DateTime dateSelectionMtgOn = new DateTime(); if (DateTime.TryParse(_data, out dateSelectionMtgOn)) { _changed = SelectionMtgOn != dateSelectionMtgOn; SelectionMtgOn = dateSelectionMtgOn; }; break;
					case "SelectionMtgDate": _changed = SelectionMtgDate != _data; SelectionMtgDate = _data; break;
					case "InterviewPkgDueOn": DateTime dateInterviewPkgDueOn = new DateTime(); if (DateTime.TryParse(_data, out dateInterviewPkgDueOn)) { _changed = InterviewPkgDueOn != dateInterviewPkgDueOn; InterviewPkgDueOn = dateInterviewPkgDueOn; }; break;
					case "InterviewPkgDueDate": _changed = InterviewPkgDueDate != _data; InterviewPkgDueDate = _data; break;
					case "InvitationsDueOn": DateTime dateInvitationsDueOn = new DateTime(); if (DateTime.TryParse(_data, out dateInvitationsDueOn)) { _changed = InvitationsDueOn != dateInvitationsDueOn; InvitationsDueOn = dateInvitationsDueOn; }; break;
					case "InvitationsDueDate": _changed = InvitationsDueDate != _data; InvitationsDueDate = _data; break;
					case "InterviewOn": DateTime dateInterviewOn = new DateTime(); if (DateTime.TryParse(_data, out dateInterviewOn)) { _changed = InterviewOn != dateInterviewOn; InterviewOn = dateInterviewOn; }; break;
					case "InterviewDate": _changed = InterviewDate != _data; InterviewDate = _data; break;
					case "DecisionMtgOn": DateTime dateDecisionMtgOn = new DateTime(); if (DateTime.TryParse(_data, out dateDecisionMtgOn)) { _changed = DecisionMtgOn != dateDecisionMtgOn; DecisionMtgOn = dateDecisionMtgOn; }; break;
					case "DecisionMtgDate": _changed = DecisionMtgDate != _data; DecisionMtgDate = _data; break;
					case "NotificationDueOn": DateTime dateNotificationDueOn = new DateTime(); if (DateTime.TryParse(_data, out dateNotificationDueOn)) { _changed = NotificationDueOn != dateNotificationDueOn; NotificationDueOn = dateNotificationDueOn; }; break;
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
			sb.AppendLine("NominationStartOn ".PadRight(fieldNameMaxWidth, '.') + " " + NominationStartOn.ToString());
			sb.AppendLine("NominationStartDate ".PadRight(fieldNameMaxWidth, '.') + " " + NominationStartDate);
			sb.AppendLine("NominationEndOn ".PadRight(fieldNameMaxWidth, '.') + " " + NominationEndOn.ToString());
			sb.AppendLine("NominationEndDate ".PadRight(fieldNameMaxWidth, '.') + " " + NominationEndDate);
			sb.AppendLine("ApplicationStartOn ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationStartOn.ToString());
			sb.AppendLine("ApplicationStartDate ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationStartDate);
			sb.AppendLine("ApplicationEndOn ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationEndOn.ToString());
			sb.AppendLine("ApplicationEndDate ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationEndDate);
			sb.AppendLine("SelectionPkgDueOn ".PadRight(fieldNameMaxWidth, '.') + " " + SelectionPkgDueOn.ToString());
			sb.AppendLine("SelectionPkgDueDate ".PadRight(fieldNameMaxWidth, '.') + " " + SelectionPkgDueDate);
			sb.AppendLine("SelectionMtgOn ".PadRight(fieldNameMaxWidth, '.') + " " + SelectionMtgOn.ToString());
			sb.AppendLine("SelectionMtgDate ".PadRight(fieldNameMaxWidth, '.') + " " + SelectionMtgDate);
			sb.AppendLine("InterviewPkgDueOn ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewPkgDueOn.ToString());
			sb.AppendLine("InterviewPkgDueDate ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewPkgDueDate);
			sb.AppendLine("InvitationsDueOn ".PadRight(fieldNameMaxWidth, '.') + " " + InvitationsDueOn.ToString());
			sb.AppendLine("InvitationsDueDate ".PadRight(fieldNameMaxWidth, '.') + " " + InvitationsDueDate);
			sb.AppendLine("InterviewOn ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewOn.ToString());
			sb.AppendLine("InterviewDate ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewDate);
			sb.AppendLine("DecisionMtgOn ".PadRight(fieldNameMaxWidth, '.') + " " + DecisionMtgOn.ToString());
			sb.AppendLine("DecisionMtgDate ".PadRight(fieldNameMaxWidth, '.') + " " + DecisionMtgDate);
			sb.AppendLine("NotificationDueOn ".PadRight(fieldNameMaxWidth, '.') + " " + NotificationDueOn.ToString());
			sb.AppendLine("NotificationDueDate ".PadRight(fieldNameMaxWidth, '.') + " " + NotificationDueDate);
			sb.AppendLine("Nominations ".PadRight(fieldNameMaxWidth, '.') + " " + Nominations.Count() + " items");
			sb.AppendLine("Interview ".PadRight(fieldNameMaxWidth, '.') + " " + Interview.ToRowString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Year [" + Year.ToString() + "]< ");
			sb.Append(">NominationStartOn [" + NominationStartOn.ToString() + "]< ");
			sb.Append(">NominationStartDate [" + NominationStartDate + "]< ");
			sb.Append(">NominationEndOn [" + NominationEndOn.ToString() + "]< ");
			sb.Append(">NominationEndDate [" + NominationEndDate + "]< ");
			sb.Append(">ApplicationStartOn [" + ApplicationStartOn.ToString() + "]< ");
			sb.Append(">ApplicationStartDate [" + ApplicationStartDate + "]< ");
			sb.Append(">ApplicationEndOn [" + ApplicationEndOn.ToString() + "]< ");
			sb.Append(">ApplicationEndDate [" + ApplicationEndDate + "]< ");
			sb.Append(">SelectionPkgDueOn [" + SelectionPkgDueOn.ToString() + "]< ");
			sb.Append(">SelectionPkgDueDate [" + SelectionPkgDueDate + "]< ");
			sb.Append(">SelectionMtgOn [" + SelectionMtgOn.ToString() + "]< ");
			sb.Append(">SelectionMtgDate [" + SelectionMtgDate + "]< ");
			sb.Append(">InterviewPkgDueOn [" + InterviewPkgDueOn.ToString() + "]< ");
			sb.Append(">InterviewPkgDueDate [" + InterviewPkgDueDate + "]< ");
			sb.Append(">InvitationsDueOn [" + InvitationsDueOn.ToString() + "]< ");
			sb.Append(">InvitationsDueDate [" + InvitationsDueDate + "]< ");
			sb.Append(">InterviewOn [" + InterviewOn.ToString() + "]< ");
			sb.Append(">InterviewDate [" + InterviewDate + "]< ");
			sb.Append(">DecisionMtgOn [" + DecisionMtgOn.ToString() + "]< ");
			sb.Append(">DecisionMtgDate [" + DecisionMtgDate + "]< ");
			sb.Append(">NotificationDueOn [" + NotificationDueOn.ToString() + "]< ");
			sb.Append(">NotificationDueDate [" + NotificationDueDate + "]< ");
			sb.Append(">Nominations [" + Nominations.Count() + " items]< ");
			sb.Append(">Interview [" + Interview.ToRowString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
