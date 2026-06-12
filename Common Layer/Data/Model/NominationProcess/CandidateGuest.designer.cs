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
	public partial class CandidateGuest : Model, IModel
	{
		public const string FIELD_CANDIDATESOID = "CandidateSoid";
		public const string FIELD_RELATIONSHIP = "Relationship";
		public const string FIELD_MEAL = "Meal";
		public const string FIELD_NOTES = "Notes";


		public enum Fields
		{
			CandidateSoid,
			Relationship,
			Meal,
			Notes,

		}



		public string CandidateSoid { set; get; }
		public string Relationship { set; get; }
		public string Meal { set; get; }
		public string Notes { set; get; }


		public CandidateGuest() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "CandidateSoid": return CandidateSoid;
				case "Relationship": return Relationship;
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
					case "CandidateSoid": _changed = CandidateSoid != _data; CandidateSoid = _data; break;
					case "Relationship": _changed = Relationship != _data; Relationship = _data; break;
					case "Meal": _changed = Meal != _data; Meal = _data; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 15;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("CandidateSoid ".PadRight(fieldNameMaxWidth, '.') + " " + CandidateSoid);
			sb.AppendLine("Relationship ".PadRight(fieldNameMaxWidth, '.') + " " + Relationship);
			sb.AppendLine("Meal ".PadRight(fieldNameMaxWidth, '.') + " " + Meal);
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">CandidateSoid [" + CandidateSoid + "]< ");
			sb.Append(">Relationship [" + Relationship + "]< ");
			sb.Append(">Meal [" + Meal + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
