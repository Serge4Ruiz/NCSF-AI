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
	public partial class ApplicationDependent : Model, IModel
	{
		public const string FIELD_FULLNAME = "FullName";
		public const string FIELD_RELATIONSHIP = "Relationship";
		public const string FIELD_BIRTHYEAR = "BirthYear";
		public const string FIELD_PARENT1DEGREE = "Parent1Degree";
		public const string FIELD_PARENT2DEGREE = "Parent2Degree";
		public const string FIELD_COMMENT = "Comment";


		public enum Fields
		{
			FullName,
			Relationship,
			BirthYear,
			Parent1Degree,
			Parent2Degree,
			Comment,

		}



		public string FullName { set; get; }
		public string Relationship { set; get; }
		public int BirthYear { set; get; }
		public float Parent1Degree { set; get; }
		public float Parent2Degree { set; get; }
		public string Comment { set; get; }


		public ApplicationDependent() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "FullName": return FullName;
				case "Relationship": return Relationship;
				case "BirthYear": return BirthYear;
				case "Parent1Degree": return Parent1Degree;
				case "Parent2Degree": return Parent2Degree;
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
					case "FullName": _changed = FullName != _data; FullName = _data; break;
					case "Relationship": _changed = Relationship != _data; Relationship = _data; break;
					case "BirthYear": int iBirthYear = 0; if (int.TryParse(_data, out iBirthYear)) { _changed = BirthYear != iBirthYear; BirthYear = iBirthYear; }; break;
					case "Parent1Degree": float fParent1Degree = 0f; if (float.TryParse(_data, out fParent1Degree)) { _changed = Parent1Degree != fParent1Degree; Parent1Degree = fParent1Degree; }; break;
					case "Parent2Degree": float fParent2Degree = 0f; if (float.TryParse(_data, out fParent2Degree)) { _changed = Parent2Degree != fParent2Degree; Parent2Degree = fParent2Degree; }; break;
					case "Comment": _changed = Comment != _data; Comment = _data; break;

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
			sb.AppendLine("FullName ".PadRight(fieldNameMaxWidth, '.') + " " + FullName);
			sb.AppendLine("Relationship ".PadRight(fieldNameMaxWidth, '.') + " " + Relationship);
			sb.AppendLine("BirthYear ".PadRight(fieldNameMaxWidth, '.') + " " + BirthYear.ToString());
			sb.AppendLine("Parent1Degree ".PadRight(fieldNameMaxWidth, '.') + " " + Parent1Degree.ToString());
			sb.AppendLine("Parent2Degree ".PadRight(fieldNameMaxWidth, '.') + " " + Parent2Degree.ToString());
			sb.AppendLine("Comment ".PadRight(fieldNameMaxWidth, '.') + " " + Comment);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">FullName [" + FullName + "]< ");
			sb.Append(">Relationship [" + Relationship + "]< ");
			sb.Append(">BirthYear [" + BirthYear.ToString() + "]< ");
			sb.Append(">Parent1Degree [" + Parent1Degree.ToString() + "]< ");
			sb.Append(">Parent2Degree [" + Parent2Degree.ToString() + "]< ");
			sb.Append(">Comment [" + Comment + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
