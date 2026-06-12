using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Membership
{
	public partial class MemberReport : Model, IModel
	{
		public const string FIELD_NAME = "Name";
		public const string FIELD_DESCRIPTION = "Description";
		public const string FIELD_DEFINITION = "Definition";
		public const string FIELD_FILTERFIELDS = "FilterFields";
		public const string FIELD_FILTERCOLUMNS = "FilterColumns";
		public const string FIELD_FILTERRUNS = "FilterRuns";


		public enum Fields
		{
			Name,
			Description,
			Definition,
			FilterFields,
			FilterColumns,
			FilterRuns,

		}

		private List<MemberReportFilter> _filterFields;
		private List<MemberReportColumn> _filterColumns;
		private List<MemberReportRun> _filterRuns;


		public string Name { set; get; }
		public string Description { set; get; }
		public string Definition { set; get; }
		public List<MemberReportFilter> FilterFields { set { _filterFields = value; } get { return _filterFields ?? (_filterFields = new List<MemberReportFilter>()); } }
		public List<MemberReportColumn> FilterColumns { set { _filterColumns = value; } get { return _filterColumns ?? (_filterColumns = new List<MemberReportColumn>()); } }
		public List<MemberReportRun> FilterRuns { set { _filterRuns = value; } get { return _filterRuns ?? (_filterRuns = new List<MemberReportRun>()); } }


		public MemberReport() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Name": return Name;
				case "Description": return Description;
				case "Definition": return Definition;
				case "FilterFields": return FilterFields;
				case "FilterColumns": return FilterColumns;
				case "FilterRuns": return FilterRuns;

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
					case "Name": _changed = Name != _data; Name = _data; break;
					case "Description": _changed = Description != _data; Description = _data; break;
					case "Definition": _changed = Definition != _data; Definition = _data; break;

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
			sb.AppendLine("Name ".PadRight(fieldNameMaxWidth, '.') + " " + Name);
			sb.AppendLine("Description ".PadRight(fieldNameMaxWidth, '.') + " " + Description);
			sb.AppendLine("Definition ".PadRight(fieldNameMaxWidth, '.') + " " + Definition);
			sb.AppendLine("FilterFields ".PadRight(fieldNameMaxWidth, '.') + " " + FilterFields.Count() + " items");
			sb.AppendLine("FilterColumns ".PadRight(fieldNameMaxWidth, '.') + " " + FilterColumns.Count() + " items");
			sb.AppendLine("FilterRuns ".PadRight(fieldNameMaxWidth, '.') + " " + FilterRuns.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Name [" + Name + "]< ");
			sb.Append(">Description [" + Description + "]< ");
			sb.Append(">Definition [" + Definition + "]< ");
			sb.Append(">FilterFields [" + FilterFields.Count() + " items]< ");
			sb.Append(">FilterColumns [" + FilterColumns.Count() + " items]< ");
			sb.Append(">FilterRuns [" + FilterRuns.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
