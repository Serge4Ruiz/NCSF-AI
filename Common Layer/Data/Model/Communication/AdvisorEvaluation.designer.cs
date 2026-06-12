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
	public partial class AdvisorEvaluation : Model, IModel
	{
		public const string FIELD_DOCUMENTSOID = "DocumentSoid";
		public const string FIELD_STUDENTSOID = "StudentSoid";
		public const string FIELD_STUDENTNAME = "StudentName";
		public const string FIELD_ADVISORSOID = "AdvisorSoid";
		public const string FIELD_ADVISORNAME = "AdvisorName";
		public const string FIELD_Q1A = "Q1A";
		public const string FIELD_Q1B = "Q1B";
		public const string FIELD_Q1C = "Q1C";
		public const string FIELD_Q1D = "Q1D";
		public const string FIELD_Q1E = "Q1E";
		public const string FIELD_Q1F = "Q1F";
		public const string FIELD_Q2 = "Q2";
		public const string FIELD_Q3 = "Q3";
		public const string FIELD_Q3NOTE = "Q3Note";
		public const string FIELD_Q4 = "Q4";
		public const string FIELD_Q4NOTE = "Q4Note";
		public const string FIELD_Q5 = "Q5";
		public const string FIELD_COMMENTS = "Comments";
		public const string FIELD_NOTES = "Notes";


		public enum Fields
		{
			DocumentSoid,
			StudentSoid,
			StudentName,
			AdvisorSoid,
			AdvisorName,
			Q1A,
			Q1B,
			Q1C,
			Q1D,
			Q1E,
			Q1F,
			Q2,
			Q3,
			Q3Note,
			Q4,
			Q4Note,
			Q5,
			Comments,
			Notes,

		}



		public string DocumentSoid { set; get; }
		public string StudentSoid { set; get; }
		public string StudentName { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public bool Q1A { set; get; }
		public bool Q1B { set; get; }
		public bool Q1C { set; get; }
		public bool Q1D { set; get; }
		public bool Q1E { set; get; }
		public bool Q1F { set; get; }
		public bool Q2 { set; get; }
		public bool Q3 { set; get; }
		public string Q3Note { set; get; }
		public bool Q4 { set; get; }
		public string Q4Note { set; get; }
		public bool Q5 { set; get; }
		public string Comments { set; get; }
		public string Notes { set; get; }


		public AdvisorEvaluation() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "DocumentSoid": return DocumentSoid;
				case "StudentSoid": return StudentSoid;
				case "StudentName": return StudentName;
				case "AdvisorSoid": return AdvisorSoid;
				case "AdvisorName": return AdvisorName;
				case "Q1A": return Q1A;
				case "Q1B": return Q1B;
				case "Q1C": return Q1C;
				case "Q1D": return Q1D;
				case "Q1E": return Q1E;
				case "Q1F": return Q1F;
				case "Q2": return Q2;
				case "Q3": return Q3;
				case "Q3Note": return Q3Note;
				case "Q4": return Q4;
				case "Q4Note": return Q4Note;
				case "Q5": return Q5;
				case "Comments": return Comments;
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
					case "DocumentSoid": _changed = DocumentSoid != _data; DocumentSoid = _data; break;
					case "StudentSoid": _changed = StudentSoid != _data; StudentSoid = _data; break;
					case "StudentName": _changed = StudentName != _data; StudentName = _data; break;
					case "AdvisorSoid": _changed = AdvisorSoid != _data; AdvisorSoid = _data; break;
					case "AdvisorName": _changed = AdvisorName != _data; AdvisorName = _data; break;
					case "Q1A": bool bQ1A = false; if (bool.TryParse(_data, out bQ1A)) {  _changed = Q1A != bQ1A; Q1A = bQ1A; }; break;
					case "Q1B": bool bQ1B = false; if (bool.TryParse(_data, out bQ1B)) {  _changed = Q1B != bQ1B; Q1B = bQ1B; }; break;
					case "Q1C": bool bQ1C = false; if (bool.TryParse(_data, out bQ1C)) {  _changed = Q1C != bQ1C; Q1C = bQ1C; }; break;
					case "Q1D": bool bQ1D = false; if (bool.TryParse(_data, out bQ1D)) {  _changed = Q1D != bQ1D; Q1D = bQ1D; }; break;
					case "Q1E": bool bQ1E = false; if (bool.TryParse(_data, out bQ1E)) {  _changed = Q1E != bQ1E; Q1E = bQ1E; }; break;
					case "Q1F": bool bQ1F = false; if (bool.TryParse(_data, out bQ1F)) {  _changed = Q1F != bQ1F; Q1F = bQ1F; }; break;
					case "Q2": bool bQ2 = false; if (bool.TryParse(_data, out bQ2)) {  _changed = Q2 != bQ2; Q2 = bQ2; }; break;
					case "Q3": bool bQ3 = false; if (bool.TryParse(_data, out bQ3)) {  _changed = Q3 != bQ3; Q3 = bQ3; }; break;
					case "Q3Note": _changed = Q3Note != _data; Q3Note = _data; break;
					case "Q4": bool bQ4 = false; if (bool.TryParse(_data, out bQ4)) {  _changed = Q4 != bQ4; Q4 = bQ4; }; break;
					case "Q4Note": _changed = Q4Note != _data; Q4Note = _data; break;
					case "Q5": bool bQ5 = false; if (bool.TryParse(_data, out bQ5)) {  _changed = Q5 != bQ5; Q5 = bQ5; }; break;
					case "Comments": _changed = Comments != _data; Comments = _data; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 14;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("DocumentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentSoid);
			sb.AppendLine("StudentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + StudentSoid);
			sb.AppendLine("StudentName ".PadRight(fieldNameMaxWidth, '.') + " " + StudentName);
			sb.AppendLine("AdvisorSoid ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorSoid);
			sb.AppendLine("AdvisorName ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorName);
			sb.AppendLine("Q1A ".PadRight(fieldNameMaxWidth, '.') + " " + Q1A.ToString());
			sb.AppendLine("Q1B ".PadRight(fieldNameMaxWidth, '.') + " " + Q1B.ToString());
			sb.AppendLine("Q1C ".PadRight(fieldNameMaxWidth, '.') + " " + Q1C.ToString());
			sb.AppendLine("Q1D ".PadRight(fieldNameMaxWidth, '.') + " " + Q1D.ToString());
			sb.AppendLine("Q1E ".PadRight(fieldNameMaxWidth, '.') + " " + Q1E.ToString());
			sb.AppendLine("Q1F ".PadRight(fieldNameMaxWidth, '.') + " " + Q1F.ToString());
			sb.AppendLine("Q2 ".PadRight(fieldNameMaxWidth, '.') + " " + Q2.ToString());
			sb.AppendLine("Q3 ".PadRight(fieldNameMaxWidth, '.') + " " + Q3.ToString());
			sb.AppendLine("Q3Note ".PadRight(fieldNameMaxWidth, '.') + " " + Q3Note);
			sb.AppendLine("Q4 ".PadRight(fieldNameMaxWidth, '.') + " " + Q4.ToString());
			sb.AppendLine("Q4Note ".PadRight(fieldNameMaxWidth, '.') + " " + Q4Note);
			sb.AppendLine("Q5 ".PadRight(fieldNameMaxWidth, '.') + " " + Q5.ToString());
			sb.AppendLine("Comments ".PadRight(fieldNameMaxWidth, '.') + " " + Comments);
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">DocumentSoid [" + DocumentSoid + "]< ");
			sb.Append(">StudentSoid [" + StudentSoid + "]< ");
			sb.Append(">StudentName [" + StudentName + "]< ");
			sb.Append(">AdvisorSoid [" + AdvisorSoid + "]< ");
			sb.Append(">AdvisorName [" + AdvisorName + "]< ");
			sb.Append(">Q1A [" + Q1A.ToString() + "]< ");
			sb.Append(">Q1B [" + Q1B.ToString() + "]< ");
			sb.Append(">Q1C [" + Q1C.ToString() + "]< ");
			sb.Append(">Q1D [" + Q1D.ToString() + "]< ");
			sb.Append(">Q1E [" + Q1E.ToString() + "]< ");
			sb.Append(">Q1F [" + Q1F.ToString() + "]< ");
			sb.Append(">Q2 [" + Q2.ToString() + "]< ");
			sb.Append(">Q3 [" + Q3.ToString() + "]< ");
			sb.Append(">Q3Note [" + Q3Note + "]< ");
			sb.Append(">Q4 [" + Q4.ToString() + "]< ");
			sb.Append(">Q4Note [" + Q4Note + "]< ");
			sb.Append(">Q5 [" + Q5.ToString() + "]< ");
			sb.Append(">Comments [" + Comments + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
