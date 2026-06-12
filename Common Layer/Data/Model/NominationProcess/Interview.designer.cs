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
	public partial class Interview : Model, IModel
	{
		public const string FIELD_MPG = "MPG";
		public const string FIELD_FUELPRICE = "FuelPrice";
		public const string FIELD_MEALCHOICES = "MealChoices";
		public const string FIELD_TEAMCOUNT = "TeamCount";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_INTERVIEWTEAMS = "InterviewTeams";
		public const string FIELD_SCHEDULES = "Schedules";
		public const string FIELD_STARTTIME = "StartTime";


		public enum Fields
		{
			MPG,
			FuelPrice,
			MealChoices,
			TeamCount,
			Notes,
			InterviewTeams,
			Schedules,
			StartTime,

		}

		private List<InterviewTeam> _interviewTeams;
		private List<InterviewSchedule> _schedules;


		public float MPG { set; get; }
		public float FuelPrice { set; get; }
		public string MealChoices { set; get; }
		public int TeamCount { set; get; }
		public string Notes { set; get; }
		public List<InterviewTeam> InterviewTeams { set { _interviewTeams = value; } get { return _interviewTeams ?? (_interviewTeams = new List<InterviewTeam>()); } }
		public List<InterviewSchedule> Schedules { set { _schedules = value; } get { return _schedules ?? (_schedules = new List<InterviewSchedule>()); } }
		public string StartTime { set; get; }


		public Interview() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "MPG": return MPG;
				case "FuelPrice": return FuelPrice;
				case "MealChoices": return MealChoices;
				case "TeamCount": return TeamCount;
				case "Notes": return Notes;
				case "InterviewTeams": return InterviewTeams;
				case "Schedules": return Schedules;
				case "StartTime": return StartTime;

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
					case "MPG": float fMPG = 0f; if (float.TryParse(_data, out fMPG)) { _changed = MPG != fMPG; MPG = fMPG; }; break;
					case "FuelPrice": float fFuelPrice = 0f; if (float.TryParse(_data, out fFuelPrice)) { _changed = FuelPrice != fFuelPrice; FuelPrice = fFuelPrice; }; break;
					case "MealChoices": _changed = MealChoices != _data; MealChoices = _data; break;
					case "TeamCount": int iTeamCount = 0; if (int.TryParse(_data, out iTeamCount)) { _changed = TeamCount != iTeamCount; TeamCount = iTeamCount; }; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;
					case "StartTime": _changed = StartTime != _data; StartTime = _data; break;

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
			sb.AppendLine("MPG ".PadRight(fieldNameMaxWidth, '.') + " " + MPG.ToString());
			sb.AppendLine("FuelPrice ".PadRight(fieldNameMaxWidth, '.') + " " + FuelPrice.ToString());
			sb.AppendLine("MealChoices ".PadRight(fieldNameMaxWidth, '.') + " " + MealChoices);
			sb.AppendLine("TeamCount ".PadRight(fieldNameMaxWidth, '.') + " " + TeamCount.ToString());
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("InterviewTeams ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewTeams.Count() + " items");
			sb.AppendLine("Schedules ".PadRight(fieldNameMaxWidth, '.') + " " + Schedules.Count() + " items");
			sb.AppendLine("StartTime ".PadRight(fieldNameMaxWidth, '.') + " " + StartTime);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">MPG [" + MPG.ToString() + "]< ");
			sb.Append(">FuelPrice [" + FuelPrice.ToString() + "]< ");
			sb.Append(">MealChoices [" + MealChoices + "]< ");
			sb.Append(">TeamCount [" + TeamCount.ToString() + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">InterviewTeams [" + InterviewTeams.Count() + " items]< ");
			sb.Append(">Schedules [" + Schedules.Count() + " items]< ");
			sb.Append(">StartTime [" + StartTime + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
