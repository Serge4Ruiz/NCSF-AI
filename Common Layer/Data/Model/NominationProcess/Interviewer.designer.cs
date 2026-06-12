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
	public partial class Interviewer : Model, IModel
	{
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_MEMBERNAME = "MemberName";
		public const string FIELD_ISTRUSTEE = "IsTrustee";
		public const string FIELD_ISADVISOR = "IsAdvisor";
		public const string FIELD_INTERVIEWTEAMSOID = "InterviewTeamSoid";
		public const string FIELD_MEAL = "Meal";
		public const string FIELD_NOTES = "Notes";


		public enum Fields
		{
			MemberSoid,
			MemberName,
			IsTrustee,
			IsAdvisor,
			InterviewTeamSoid,
			Meal,
			Notes,

		}



		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public bool IsTrustee { set; get; }
		public bool IsAdvisor { set; get; }
		public string InterviewTeamSoid { set; get; }
		public string Meal { set; get; }
		public string Notes { set; get; }


		public Interviewer() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "MemberSoid": return MemberSoid;
				case "MemberName": return MemberName;
				case "IsTrustee": return IsTrustee;
				case "IsAdvisor": return IsAdvisor;
				case "InterviewTeamSoid": return InterviewTeamSoid;
				case "Meal": return Meal;
				case "Notes": return Notes;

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
					case "MemberName": _changed = MemberName != _data; MemberName = _data; break;
					case "IsTrustee": bool bIsTrustee = false; if (bool.TryParse(_data, out bIsTrustee)) {  _changed = IsTrustee != bIsTrustee; IsTrustee = bIsTrustee; }; break;
					case "IsAdvisor": bool bIsAdvisor = false; if (bool.TryParse(_data, out bIsAdvisor)) {  _changed = IsAdvisor != bIsAdvisor; IsAdvisor = bIsAdvisor; }; break;
					case "InterviewTeamSoid": _changed = InterviewTeamSoid != _data; InterviewTeamSoid = _data; break;
					case "Meal": _changed = Meal != _data; Meal = _data; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;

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
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);
			sb.AppendLine("IsTrustee ".PadRight(fieldNameMaxWidth, '.') + " " + IsTrustee.ToString());
			sb.AppendLine("IsAdvisor ".PadRight(fieldNameMaxWidth, '.') + " " + IsAdvisor.ToString());
			sb.AppendLine("InterviewTeamSoid ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewTeamSoid);
			sb.AppendLine("Meal ".PadRight(fieldNameMaxWidth, '.') + " " + Meal);
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">MemberName [" + MemberName + "]< ");
			sb.Append(">IsTrustee [" + IsTrustee.ToString() + "]< ");
			sb.Append(">IsAdvisor [" + IsAdvisor.ToString() + "]< ");
			sb.Append(">InterviewTeamSoid [" + InterviewTeamSoid + "]< ");
			sb.Append(">Meal [" + Meal + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
