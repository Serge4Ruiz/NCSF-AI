using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Admin
{
	public partial class TaskAttachment : Model, IModel
	{
		public const string FIELD_FILENAME = "FileName";
		public const string FIELD_SIZE = "Size";
		public const string FIELD_REFERENCE = "Reference";
		public const string FIELD_POSTEDBYSOID = "PostedBySoid";
		public const string FIELD_POSTEDBYNAME = "PostedByName";


		public enum Fields
		{
			FileName,
			Size,
			Reference,
			PostedBySoid,
			PostedByName,

		}



		public string FileName { set; get; }
		public int Size { set; get; }
		public Guid Reference { set; get; }
		public string PostedBySoid { set; get; }
		public string PostedByName { set; get; }


		public TaskAttachment() {
			Reference = Guid.NewGuid();
		}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "FileName": return FileName;
				case "Size": return Size;
				case "Reference": return Reference;
				case "PostedBySoid": return PostedBySoid;
				case "PostedByName": return PostedByName;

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
					case "FileName": _changed = FileName != _data; FileName = _data; break;
					case "Size": int iSize = 0; if (int.TryParse(_data, out iSize)) { _changed = Size != iSize; Size = iSize; }; break;

					case "PostedBySoid": _changed = PostedBySoid != _data; PostedBySoid = _data; break;
					case "PostedByName": _changed = PostedByName != _data; PostedByName = _data; break;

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
			sb.AppendLine("FileName ".PadRight(fieldNameMaxWidth, '.') + " " + FileName);
			sb.AppendLine("Size ".PadRight(fieldNameMaxWidth, '.') + " " + Size.ToString());
			sb.AppendLine("Reference ".PadRight(fieldNameMaxWidth, '.') + " " + Reference.ToString());
			sb.AppendLine("PostedBySoid ".PadRight(fieldNameMaxWidth, '.') + " " + PostedBySoid);
			sb.AppendLine("PostedByName ".PadRight(fieldNameMaxWidth, '.') + " " + PostedByName);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">FileName [" + FileName + "]< ");
			sb.Append(">Size [" + Size.ToString() + "]< ");
			sb.Append(">Reference [" + Reference.ToString() + "]< ");
			sb.Append(">PostedBySoid [" + PostedBySoid + "]< ");
			sb.Append(">PostedByName [" + PostedByName + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
