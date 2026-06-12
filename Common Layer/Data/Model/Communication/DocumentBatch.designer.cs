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
	public partial class DocumentBatch : Model, IModel
	{
		public const string FIELD_DOCUMENTTYPESOID = "DocumentTypeSoid";
		public const string FIELD_YEAR = "Year";
		public const string FIELD_BATCHNAME = "BatchName";
		public const string FIELD_SCHEDULEDON = "ScheduledOn";
		public const string FIELD_HANDLEDON = "HandledOn";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_DOCUMENTS = "Documents";


		public enum Fields
		{
			DocumentTypeSoid,
			Year,
			BatchName,
			ScheduledOn,
			HandledOn,
			Notes,
			Documents,

		}

		private List<Document> _documents;


		public string DocumentTypeSoid { set; get; }
		public int Year { set; get; }
		public string BatchName { set; get; }
		public DateTime ScheduledOn { set; get; }
		public DateTime? HandledOn { set; get; }
		public string Notes { set; get; }
		public List<Document> Documents { set { _documents = value; } get { return _documents ?? (_documents = new List<Document>()); } }


		public DocumentBatch() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "DocumentTypeSoid": return DocumentTypeSoid;
				case "Year": return Year;
				case "BatchName": return BatchName;
				case "ScheduledOn": return ScheduledOn;
				case "HandledOn": return HandledOn;
				case "Notes": return Notes;
				case "Documents": return Documents;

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
					case "DocumentTypeSoid": _changed = DocumentTypeSoid != _data; DocumentTypeSoid = _data; break;
					case "Year": int iYear = 0; if (int.TryParse(_data, out iYear)) { _changed = Year != iYear; Year = iYear; }; break;
					case "BatchName": _changed = BatchName != _data; BatchName = _data; break;
					case "ScheduledOn": DateTime dateScheduledOn = new DateTime(); if (DateTime.TryParse(_data, out dateScheduledOn)) { _changed = ScheduledOn != dateScheduledOn; ScheduledOn = dateScheduledOn; }; break;
					case "HandledOn": DateTime dateHandledOn = new DateTime(); if (DateTime.TryParse(_data, out dateHandledOn)) { _changed = HandledOn != dateHandledOn; HandledOn = dateHandledOn; }; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 18;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("DocumentTypeSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentTypeSoid);
			sb.AppendLine("Year ".PadRight(fieldNameMaxWidth, '.') + " " + Year.ToString());
			sb.AppendLine("BatchName ".PadRight(fieldNameMaxWidth, '.') + " " + BatchName);
			sb.AppendLine("ScheduledOn ".PadRight(fieldNameMaxWidth, '.') + " " + ScheduledOn.ToString());
			sb.AppendLine("HandledOn ".PadRight(fieldNameMaxWidth, '.') + " " + HandledOn.ToString());
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("Documents ".PadRight(fieldNameMaxWidth, '.') + " " + Documents.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">DocumentTypeSoid [" + DocumentTypeSoid + "]< ");
			sb.Append(">Year [" + Year.ToString() + "]< ");
			sb.Append(">BatchName [" + BatchName + "]< ");
			sb.Append(">ScheduledOn [" + ScheduledOn.ToString() + "]< ");
			sb.Append(">HandledOn [" + HandledOn.ToString() + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">Documents [" + Documents.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
