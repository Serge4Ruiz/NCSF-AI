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
	public partial class DocumentType : Model, IModel
	{
		public const string FIELD_CATEGORY = "Category";
		public const string FIELD_DOCUMENTNAME = "DocumentName";
		public const string FIELD_FILENAME = "FileName";
		public const string FIELD_DESCRIPTION = "Description";
		public const string FIELD_URL = "Url";
		public const string FIELD_FROMCODE = "FromCode";
		public const string FIELD_FORSTUDENT = "ForStudent";
		public const string FIELD_FORADVISOR = "ForAdvisor";
		public const string FIELD_FORTRUSTEE = "ForTrustee";
		public const string FIELD_FORGRADUATES = "ForGraduates";
		public const string FIELD_CONTENT = "Content";
		public const string FIELD_RESPONSECONTROL = "ResponseControl";
		public const string FIELD_BATCHES = "Batches";


		public enum Fields
		{
			Category,
			DocumentName,
			FileName,
			Description,
			Url,
			FromCode,
			ForStudent,
			ForAdvisor,
			ForTrustee,
			ForGraduates,
			Content,
			ResponseControl,
			Batches,

		}

		private List<DocumentBatch> _batches;


		public string Category { set; get; }
		public string DocumentName { set; get; }
		public string FileName { set; get; }
		public string Description { set; get; }
		public string Url { set; get; }
		public bool FromCode { set; get; }
		public bool ForStudent { set; get; }
		public bool ForAdvisor { set; get; }
		public bool ForTrustee { set; get; }
		public bool ForGraduates { set; get; }
		public string Content { set; get; }
		public string ResponseControl { set; get; }
		public List<DocumentBatch> Batches { set { _batches = value; } get { return _batches ?? (_batches = new List<DocumentBatch>()); } }


		public DocumentType() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Category": return Category;
				case "DocumentName": return DocumentName;
				case "FileName": return FileName;
				case "Description": return Description;
				case "Url": return Url;
				case "FromCode": return FromCode;
				case "ForStudent": return ForStudent;
				case "ForAdvisor": return ForAdvisor;
				case "ForTrustee": return ForTrustee;
				case "ForGraduates": return ForGraduates;
				case "Content": return Content;
				case "ResponseControl": return ResponseControl;
				case "Batches": return Batches;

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
					case "Category": _changed = Category != _data; Category = _data; break;
					case "DocumentName": _changed = DocumentName != _data; DocumentName = _data; break;
					case "FileName": _changed = FileName != _data; FileName = _data; break;
					case "Description": _changed = Description != _data; Description = _data; break;
					case "Url": _changed = Url != _data; Url = _data; break;
					case "FromCode": bool bFromCode = false; if (bool.TryParse(_data, out bFromCode)) {  _changed = FromCode != bFromCode; FromCode = bFromCode; }; break;
					case "ForStudent": bool bForStudent = false; if (bool.TryParse(_data, out bForStudent)) {  _changed = ForStudent != bForStudent; ForStudent = bForStudent; }; break;
					case "ForAdvisor": bool bForAdvisor = false; if (bool.TryParse(_data, out bForAdvisor)) {  _changed = ForAdvisor != bForAdvisor; ForAdvisor = bForAdvisor; }; break;
					case "ForTrustee": bool bForTrustee = false; if (bool.TryParse(_data, out bForTrustee)) {  _changed = ForTrustee != bForTrustee; ForTrustee = bForTrustee; }; break;
					case "ForGraduates": bool bForGraduates = false; if (bool.TryParse(_data, out bForGraduates)) {  _changed = ForGraduates != bForGraduates; ForGraduates = bForGraduates; }; break;
					case "Content": _changed = Content != _data; Content = _data; break;
					case "ResponseControl": _changed = ResponseControl != _data; ResponseControl = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 17;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("Category ".PadRight(fieldNameMaxWidth, '.') + " " + Category);
			sb.AppendLine("DocumentName ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentName);
			sb.AppendLine("FileName ".PadRight(fieldNameMaxWidth, '.') + " " + FileName);
			sb.AppendLine("Description ".PadRight(fieldNameMaxWidth, '.') + " " + Description);
			sb.AppendLine("Url ".PadRight(fieldNameMaxWidth, '.') + " " + Url);
			sb.AppendLine("FromCode ".PadRight(fieldNameMaxWidth, '.') + " " + FromCode.ToString());
			sb.AppendLine("ForStudent ".PadRight(fieldNameMaxWidth, '.') + " " + ForStudent.ToString());
			sb.AppendLine("ForAdvisor ".PadRight(fieldNameMaxWidth, '.') + " " + ForAdvisor.ToString());
			sb.AppendLine("ForTrustee ".PadRight(fieldNameMaxWidth, '.') + " " + ForTrustee.ToString());
			sb.AppendLine("ForGraduates ".PadRight(fieldNameMaxWidth, '.') + " " + ForGraduates.ToString());
			sb.AppendLine("Content ".PadRight(fieldNameMaxWidth, '.') + " " + Content);
			sb.AppendLine("ResponseControl ".PadRight(fieldNameMaxWidth, '.') + " " + ResponseControl);
			sb.AppendLine("Batches ".PadRight(fieldNameMaxWidth, '.') + " " + Batches.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Category [" + Category + "]< ");
			sb.Append(">DocumentName [" + DocumentName + "]< ");
			sb.Append(">FileName [" + FileName + "]< ");
			sb.Append(">Description [" + Description + "]< ");
			sb.Append(">Url [" + Url + "]< ");
			sb.Append(">FromCode [" + FromCode.ToString() + "]< ");
			sb.Append(">ForStudent [" + ForStudent.ToString() + "]< ");
			sb.Append(">ForAdvisor [" + ForAdvisor.ToString() + "]< ");
			sb.Append(">ForTrustee [" + ForTrustee.ToString() + "]< ");
			sb.Append(">ForGraduates [" + ForGraduates.ToString() + "]< ");
			sb.Append(">Content [" + Content + "]< ");
			sb.Append(">ResponseControl [" + ResponseControl + "]< ");
			sb.Append(">Batches [" + Batches.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
