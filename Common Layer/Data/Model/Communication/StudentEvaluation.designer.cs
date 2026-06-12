using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Communication
{
	public partial class StudentEvaluation : Model, IModel
	{
		public const string FIELD_DOCUMENTSOID = "DocumentSoid";
		public const string FIELD_ADVISORSOID = "AdvisorSoid";
		public const string FIELD_ADVISORNAME = "AdvisorName";
		public const string FIELD_STUDENTSOID = "StudentSoid";
		public const string FIELD_STUDENTNAME = "StudentName";
		public const string FIELD_COMMUNICATION = "Communication";
		public const string FIELD_COMMUNICATIONNOTES = "CommunicationNotes";
		public const string FIELD_ACHIEVEMENTS = "Achievements";
		public const string FIELD_ACHIEVEMENTSNOTES = "AchievementsNotes";
		public const string FIELD_LEADERSHIPROLES = "LeadershipRoles";
		public const string FIELD_WORKROLES = "WorkRoles";
		public const string FIELD_RENEWAL = "Renewal";
		public const string FIELD_RENEWALNOTE = "RenewalNote";
		public const string FIELD_NEXTYEARADVISOR = "NextYearAdvisor";


		public enum Fields
		{
			DocumentSoid,
			AdvisorSoid,
			AdvisorName,
			StudentSoid,
			StudentName,
			Communication,
			CommunicationNotes,
			Achievements,
			AchievementsNotes,
			LeadershipRoles,
			WorkRoles,
			Renewal,
			RenewalNote,
			NextYearAdvisor,

		}



		public string DocumentSoid { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public string StudentSoid { set; get; }
		public string StudentName { set; get; }
		public bool Communication { set; get; }
		public string CommunicationNotes { set; get; }
		public bool Achievements { set; get; }
		public string AchievementsNotes { set; get; }
		public string LeadershipRoles { set; get; }
		public string WorkRoles { set; get; }
		public string Renewal { set; get; }
		public string RenewalNote { set; get; }
		public bool NextYearAdvisor { set; get; }


		public StudentEvaluation() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "DocumentSoid": return DocumentSoid;
				case "AdvisorSoid": return AdvisorSoid;
				case "AdvisorName": return AdvisorName;
				case "StudentSoid": return StudentSoid;
				case "StudentName": return StudentName;
				case "Communication": return Communication;
				case "CommunicationNotes": return CommunicationNotes;
				case "Achievements": return Achievements;
				case "AchievementsNotes": return AchievementsNotes;
				case "LeadershipRoles": return LeadershipRoles;
				case "WorkRoles": return WorkRoles;
				case "Renewal": return Renewal;
				case "RenewalNote": return RenewalNote;
				case "NextYearAdvisor": return NextYearAdvisor;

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
					case "DocumentSoid": _changed = DocumentSoid != _data; DocumentSoid = _data; break;
					case "AdvisorSoid": _changed = AdvisorSoid != _data; AdvisorSoid = _data; break;
					case "AdvisorName": _changed = AdvisorName != _data; AdvisorName = _data; break;
					case "StudentSoid": _changed = StudentSoid != _data; StudentSoid = _data; break;
					case "StudentName": _changed = StudentName != _data; StudentName = _data; break;
					case "Communication": bool bCommunication = false; if (bool.TryParse(_data, out bCommunication)) {  _changed = Communication != bCommunication; Communication = bCommunication; }; break;
					case "CommunicationNotes": _changed = CommunicationNotes != _data; CommunicationNotes = _data; break;
					case "Achievements": bool bAchievements = false; if (bool.TryParse(_data, out bAchievements)) {  _changed = Achievements != bAchievements; Achievements = bAchievements; }; break;
					case "AchievementsNotes": _changed = AchievementsNotes != _data; AchievementsNotes = _data; break;
					case "LeadershipRoles": _changed = LeadershipRoles != _data; LeadershipRoles = _data; break;
					case "WorkRoles": _changed = WorkRoles != _data; WorkRoles = _data; break;
					case "Renewal": _changed = Renewal != _data; Renewal = _data; break;
					case "RenewalNote": _changed = RenewalNote != _data; RenewalNote = _data; break;
					case "NextYearAdvisor": bool bNextYearAdvisor = false; if (bool.TryParse(_data, out bNextYearAdvisor)) {  _changed = NextYearAdvisor != bNextYearAdvisor; NextYearAdvisor = bNextYearAdvisor; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 20;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("DocumentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentSoid);
			sb.AppendLine("AdvisorSoid ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorSoid);
			sb.AppendLine("AdvisorName ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorName);
			sb.AppendLine("StudentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + StudentSoid);
			sb.AppendLine("StudentName ".PadRight(fieldNameMaxWidth, '.') + " " + StudentName);
			sb.AppendLine("Communication ".PadRight(fieldNameMaxWidth, '.') + " " + Communication.ToString());
			sb.AppendLine("CommunicationNotes ".PadRight(fieldNameMaxWidth, '.') + " " + CommunicationNotes);
			sb.AppendLine("Achievements ".PadRight(fieldNameMaxWidth, '.') + " " + Achievements.ToString());
			sb.AppendLine("AchievementsNotes ".PadRight(fieldNameMaxWidth, '.') + " " + AchievementsNotes);
			sb.AppendLine("LeadershipRoles ".PadRight(fieldNameMaxWidth, '.') + " " + LeadershipRoles);
			sb.AppendLine("WorkRoles ".PadRight(fieldNameMaxWidth, '.') + " " + WorkRoles);
			sb.AppendLine("Renewal ".PadRight(fieldNameMaxWidth, '.') + " " + Renewal);
			sb.AppendLine("RenewalNote ".PadRight(fieldNameMaxWidth, '.') + " " + RenewalNote);
			sb.AppendLine("NextYearAdvisor ".PadRight(fieldNameMaxWidth, '.') + " " + NextYearAdvisor.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">DocumentSoid [" + DocumentSoid + "]< ");
			sb.Append(">AdvisorSoid [" + AdvisorSoid + "]< ");
			sb.Append(">AdvisorName [" + AdvisorName + "]< ");
			sb.Append(">StudentSoid [" + StudentSoid + "]< ");
			sb.Append(">StudentName [" + StudentName + "]< ");
			sb.Append(">Communication [" + Communication.ToString() + "]< ");
			sb.Append(">CommunicationNotes [" + CommunicationNotes + "]< ");
			sb.Append(">Achievements [" + Achievements.ToString() + "]< ");
			sb.Append(">AchievementsNotes [" + AchievementsNotes + "]< ");
			sb.Append(">LeadershipRoles [" + LeadershipRoles + "]< ");
			sb.Append(">WorkRoles [" + WorkRoles + "]< ");
			sb.Append(">Renewal [" + Renewal + "]< ");
			sb.Append(">RenewalNote [" + RenewalNote + "]< ");
			sb.Append(">NextYearAdvisor [" + NextYearAdvisor.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
