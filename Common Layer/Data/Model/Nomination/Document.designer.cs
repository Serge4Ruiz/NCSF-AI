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
	public partial class Document : Model, IModel
	{
		public const string FIELD_DOCUMENTTYPE = "DocumentType";
		public const string FIELD_FILENAME = "FileName";
		public const string FIELD_EXTENSION = "Extension";
		public const string FIELD_FILETYPE = "FileType";
		public const string FIELD_LENGTH = "Length";
		public const string FIELD_MIMETYPE = "MimeType";
		public const string FIELD_REFERENCE = "Reference";
		public const string FIELD_DELETEDON = "DeletedOn";
		public const string FIELD_DELETEID = "DeleteID";
		public const string FIELD_DELETEDBY = "DeletedBy";


		public enum Fields
		{
			DocumentType,
			FileName,
			Extension,
			FileType,
			Length,
			MimeType,
			Reference,
			DeletedOn,
			DeleteID,
			DeletedBy,

		}



		public string DocumentType { set; get; }
		public string FileName { set; get; }
		public string Extension { set; get; }
		public string FileType { set; get; }
		public long Length { set; get; }
		public string MimeType { set; get; }
		public string Reference { set; get; }
		public string DeletedOn { set; get; }
		public string DeleteID { set; get; }
		public string DeletedBy { set; get; }


		public Document() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "DocumentType": return DocumentType;
				case "FileName": return FileName;
				case "Extension": return Extension;
				case "FileType": return FileType;
				case "Length": return Length;
				case "MimeType": return MimeType;
				case "Reference": return Reference;
				case "DeletedOn": return DeletedOn;
				case "DeleteID": return DeleteID;
				case "DeletedBy": return DeletedBy;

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
					case "DocumentType": _changed = DocumentType != _data; DocumentType = _data; break;
					case "FileName": _changed = FileName != _data; FileName = _data; break;
					case "Extension": _changed = Extension != _data; Extension = _data; break;
					case "FileType": _changed = FileType != _data; FileType = _data; break;

					case "MimeType": _changed = MimeType != _data; MimeType = _data; break;
					case "Reference": _changed = Reference != _data; Reference = _data; break;
					case "DeletedOn": _changed = DeletedOn != _data; DeletedOn = _data; break;
					case "DeleteID": _changed = DeleteID != _data; DeleteID = _data; break;
					case "DeletedBy": _changed = DeletedBy != _data; DeletedBy = _data; break;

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
			sb.AppendLine("DocumentType ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentType);
			sb.AppendLine("FileName ".PadRight(fieldNameMaxWidth, '.') + " " + FileName);
			sb.AppendLine("Extension ".PadRight(fieldNameMaxWidth, '.') + " " + Extension);
			sb.AppendLine("FileType ".PadRight(fieldNameMaxWidth, '.') + " " + FileType);
			sb.AppendLine("Length ".PadRight(fieldNameMaxWidth, '.') + " " + Length.ToString());
			sb.AppendLine("MimeType ".PadRight(fieldNameMaxWidth, '.') + " " + MimeType);
			sb.AppendLine("Reference ".PadRight(fieldNameMaxWidth, '.') + " " + Reference);
			sb.AppendLine("DeletedOn ".PadRight(fieldNameMaxWidth, '.') + " " + DeletedOn);
			sb.AppendLine("DeleteID ".PadRight(fieldNameMaxWidth, '.') + " " + DeleteID);
			sb.AppendLine("DeletedBy ".PadRight(fieldNameMaxWidth, '.') + " " + DeletedBy);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">DocumentType [" + DocumentType + "]< ");
			sb.Append(">FileName [" + FileName + "]< ");
			sb.Append(">Extension [" + Extension + "]< ");
			sb.Append(">FileType [" + FileType + "]< ");
			sb.Append(">Length [" + Length.ToString() + "]< ");
			sb.Append(">MimeType [" + MimeType + "]< ");
			sb.Append(">Reference [" + Reference + "]< ");
			sb.Append(">DeletedOn [" + DeletedOn + "]< ");
			sb.Append(">DeleteID [" + DeleteID + "]< ");
			sb.Append(">DeletedBy [" + DeletedBy + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
