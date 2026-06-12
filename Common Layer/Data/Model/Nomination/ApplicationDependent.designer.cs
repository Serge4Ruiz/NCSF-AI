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
	public partial class ApplicationDependent : Model, IModel
	{
		public const string FIELD_FULLNAME = "FullName";
		public const string FIELD_RELATIONSHIP = "Relationship";
		public const string FIELD_BIRTHYEAR = "BirthYear";
		public const string FIELD_FATHERDEGREE = "FatherDegree";
		public const string FIELD_MOTHERDEGREE = "MotherDegree";
		public const string FIELD_COMMENT = "Comment";


		public enum Fields
		{
			FullName,
			Relationship,
			BirthYear,
			FatherDegree,
			MotherDegree,
			Comment,

		}



		public string FullName { set; get; }
		public string Relationship { set; get; }
		public int BirthYear { set; get; }
		public float FatherDegree { set; get; }
		public float MotherDegree { set; get; }
		public string Comment { set; get; }


		public ApplicationDependent() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "FullName": return FullName;
				case "Relationship": return Relationship;
				case "BirthYear": return BirthYear;
				case "FatherDegree": return FatherDegree;
				case "MotherDegree": return MotherDegree;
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
					case "FatherDegree": float fFatherDegree = 0f; if (float.TryParse(_data, out fFatherDegree)) { _changed = FatherDegree != fFatherDegree; FatherDegree = fFatherDegree; }; break;
					case "MotherDegree": float fMotherDegree = 0f; if (float.TryParse(_data, out fMotherDegree)) { _changed = MotherDegree != fMotherDegree; MotherDegree = fMotherDegree; }; break;
					case "Comment": _changed = Comment != _data; Comment = _data; break;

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
			sb.AppendLine("FullName ".PadRight(fieldNameMaxWidth, '.') + " " + FullName);
			sb.AppendLine("Relationship ".PadRight(fieldNameMaxWidth, '.') + " " + Relationship);
			sb.AppendLine("BirthYear ".PadRight(fieldNameMaxWidth, '.') + " " + BirthYear.ToString());
			sb.AppendLine("FatherDegree ".PadRight(fieldNameMaxWidth, '.') + " " + FatherDegree.ToString());
			sb.AppendLine("MotherDegree ".PadRight(fieldNameMaxWidth, '.') + " " + MotherDegree.ToString());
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
			sb.Append(">FatherDegree [" + FatherDegree.ToString() + "]< ");
			sb.Append(">MotherDegree [" + MotherDegree.ToString() + "]< ");
			sb.Append(">Comment [" + Comment + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
