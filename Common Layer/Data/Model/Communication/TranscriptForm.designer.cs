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
	public partial class TranscriptForm : Model, IModel
	{
		public const string FIELD_DOCUMENTSOID = "DocumentSoid";
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_MEMBERNAME = "MemberName";
		public const string FIELD_GPA = "GPA";
		public const string FIELD_SENTON = "SentOn";
		public const string FIELD_NOTES = "Notes";


		public enum Fields
		{
			DocumentSoid,
			MemberSoid,
			MemberName,
			GPA,
			SentOn,
			Notes,

		}



		public string DocumentSoid { set; get; }
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public float GPA { set; get; }
		public DateTime? SentOn { set; get; }
		public string Notes { set; get; }


		public TranscriptForm() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "DocumentSoid": return DocumentSoid;
				case "MemberSoid": return MemberSoid;
				case "MemberName": return MemberName;
				case "GPA": return GPA;
				case "SentOn": return SentOn;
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
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "MemberName": _changed = MemberName != _data; MemberName = _data; break;
					case "GPA": float fGPA = 0f; if (float.TryParse(_data, out fGPA)) { _changed = GPA != fGPA; GPA = fGPA; }; break;
					case "SentOn": DateTime dateSentOn = new DateTime(); if (DateTime.TryParse(_data, out dateSentOn)) { _changed = SentOn != dateSentOn; SentOn = dateSentOn; }; break;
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
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);
			sb.AppendLine("GPA ".PadRight(fieldNameMaxWidth, '.') + " " + GPA.ToString());
			sb.AppendLine("SentOn ".PadRight(fieldNameMaxWidth, '.') + " " + SentOn.ToString());
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">DocumentSoid [" + DocumentSoid + "]< ");
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">MemberName [" + MemberName + "]< ");
			sb.Append(">GPA [" + GPA.ToString() + "]< ");
			sb.Append(">SentOn [" + SentOn.ToString() + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
