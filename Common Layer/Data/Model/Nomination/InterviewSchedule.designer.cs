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
	public partial class InterviewSchedule : Model, IModel
	{
		public const string FIELD_INTERVIEWTEAMSOID = "InterviewTeamSoid";
		public const string FIELD_INTERVIEWTEAMNAME = "InterviewTeamName";
		public const string FIELD_CANDIDATESOID = "CandidateSoid";
		public const string FIELD_CANDIDATENAME = "CandidateName";
		public const string FIELD_TIME = "Time";
		public const string FIELD_TIMESTAMP = "Timestamp";
		public const string FIELD_PRESENT = "Present";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_SLOT = "Slot";
		public const string FIELD_GPA = "GPA";
		public const string FIELD_RANK = "Rank";
		public const string FIELD_DISTANCE = "Distance";


		public enum Fields
		{
			InterviewTeamSoid,
			InterviewTeamName,
			CandidateSoid,
			CandidateName,
			Time,
			Timestamp,
			Present,
			Notes,
			Slot,
			GPA,
			Rank,
			Distance,

		}



		public string InterviewTeamSoid { set; get; }
		public string InterviewTeamName { set; get; }
		public string CandidateSoid { set; get; }
		public string CandidateName { set; get; }
		public DateTime? Time { set; get; }
		public string Timestamp { set; get; }
		public bool Present { set; get; }
		public string Notes { set; get; }
		public int Slot { set; get; }
		public float GPA { set; get; }
		public int Rank { set; get; }
		public int Distance { set; get; }


		public InterviewSchedule() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "InterviewTeamSoid": return InterviewTeamSoid;
				case "InterviewTeamName": return InterviewTeamName;
				case "CandidateSoid": return CandidateSoid;
				case "CandidateName": return CandidateName;
				case "Time": return Time;
				case "Timestamp": return Timestamp;
				case "Present": return Present;
				case "Notes": return Notes;
				case "Slot": return Slot;
				case "GPA": return GPA;
				case "Rank": return Rank;
				case "Distance": return Distance;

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
					case "InterviewTeamSoid": _changed = InterviewTeamSoid != _data; InterviewTeamSoid = _data; break;
					case "InterviewTeamName": _changed = InterviewTeamName != _data; InterviewTeamName = _data; break;
					case "CandidateSoid": _changed = CandidateSoid != _data; CandidateSoid = _data; break;
					case "CandidateName": _changed = CandidateName != _data; CandidateName = _data; break;
					case "Time": DateTime dateTime = new DateTime(); if (DateTime.TryParse(_data, out dateTime)) { _changed = Time != dateTime; Time = dateTime; }; break;
					case "Timestamp": _changed = Timestamp != _data; Timestamp = _data; break;
					case "Present": bool bPresent = false; if (bool.TryParse(_data, out bPresent)) {  _changed = Present != bPresent; Present = bPresent; }; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;
					case "Slot": int iSlot = 0; if (int.TryParse(_data, out iSlot)) { _changed = Slot != iSlot; Slot = iSlot; }; break;
					case "GPA": float fGPA = 0f; if (float.TryParse(_data, out fGPA)) { _changed = GPA != fGPA; GPA = fGPA; }; break;
					case "Rank": int iRank = 0; if (int.TryParse(_data, out iRank)) { _changed = Rank != iRank; Rank = iRank; }; break;
					case "Distance": int iDistance = 0; if (int.TryParse(_data, out iDistance)) { _changed = Distance != iDistance; Distance = iDistance; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 19;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("InterviewTeamSoid ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewTeamSoid);
			sb.AppendLine("InterviewTeamName ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewTeamName);
			sb.AppendLine("CandidateSoid ".PadRight(fieldNameMaxWidth, '.') + " " + CandidateSoid);
			sb.AppendLine("CandidateName ".PadRight(fieldNameMaxWidth, '.') + " " + CandidateName);
			sb.AppendLine("Time ".PadRight(fieldNameMaxWidth, '.') + " " + Time.ToString());
			sb.AppendLine("Timestamp ".PadRight(fieldNameMaxWidth, '.') + " " + Timestamp);
			sb.AppendLine("Present ".PadRight(fieldNameMaxWidth, '.') + " " + Present.ToString());
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("Slot ".PadRight(fieldNameMaxWidth, '.') + " " + Slot.ToString());
			sb.AppendLine("GPA ".PadRight(fieldNameMaxWidth, '.') + " " + GPA.ToString());
			sb.AppendLine("Rank ".PadRight(fieldNameMaxWidth, '.') + " " + Rank.ToString());
			sb.AppendLine("Distance ".PadRight(fieldNameMaxWidth, '.') + " " + Distance.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">InterviewTeamSoid [" + InterviewTeamSoid + "]< ");
			sb.Append(">InterviewTeamName [" + InterviewTeamName + "]< ");
			sb.Append(">CandidateSoid [" + CandidateSoid + "]< ");
			sb.Append(">CandidateName [" + CandidateName + "]< ");
			sb.Append(">Time [" + Time.ToString() + "]< ");
			sb.Append(">Timestamp [" + Timestamp + "]< ");
			sb.Append(">Present [" + Present.ToString() + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">Slot [" + Slot.ToString() + "]< ");
			sb.Append(">GPA [" + GPA.ToString() + "]< ");
			sb.Append(">Rank [" + Rank.ToString() + "]< ");
			sb.Append(">Distance [" + Distance.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
