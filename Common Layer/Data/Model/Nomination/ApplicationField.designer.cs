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
	public partial class ApplicationField : Model, IModel
	{
		public const string FIELD_SECTION = "Section";
		public const string FIELD_ORDER = "Order";
		public const string FIELD_NAME = "Name";
		public const string FIELD_DATATYPE = "DataType";
		public const string FIELD_SIZE = "Size";
		public const string FIELD_WIDTH = "Width";
		public const string FIELD_ALLOWNULL = "AllowNull";
		public const string FIELD_MANDATORY = "Mandatory";
		public const string FIELD_LABEL = "Label";
		public const string FIELD_INPUTTYPE = "InputType";
		public const string FIELD_PARAMETERS = "Parameters";
		public const string FIELD_CONDITIONALON = "ConditionalOn";
		public const string FIELD_VISIBLE = "Visible";
		public const string FIELD_ADMIN = "Admin";
		public const string FIELD_CATEGORY1 = "Category1";
		public const string FIELD_CATEGORY2 = "Category2";
		public const string FIELD_STUDENTINFO = "StudentInfo";
		public const string FIELD_VALIDATION = "Validation";
		public const string FIELD_INSTRUCTIONS = "Instructions";


		public enum Fields
		{
			Section,
			Order,
			Name,
			DataType,
			Size,
			Width,
			AllowNull,
			Mandatory,
			Label,
			InputType,
			Parameters,
			ConditionalOn,
			Visible,
			Admin,
			Category1,
			Category2,
			StudentInfo,
			Validation,
			Instructions,

		}



		public string Section { set; get; }
		public int Order { set; get; }
		public string Name { set; get; }
		public string DataType { set; get; }
		public int Size { set; get; }
		public int Width { set; get; }
		public bool AllowNull { set; get; }
		public bool Mandatory { set; get; }
		public string Label { set; get; }
		public string InputType { set; get; }
		public string Parameters { set; get; }
		public int ConditionalOn { set; get; }
		public bool Visible { set; get; }
		public bool Admin { set; get; }
		public string Category1 { set; get; }
		public string Category2 { set; get; }
		public string StudentInfo { set; get; }
		public string Validation { set; get; }
		public string Instructions { set; get; }


		public ApplicationField() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Section": return Section;
				case "Order": return Order;
				case "Name": return Name;
				case "DataType": return DataType;
				case "Size": return Size;
				case "Width": return Width;
				case "AllowNull": return AllowNull;
				case "Mandatory": return Mandatory;
				case "Label": return Label;
				case "InputType": return InputType;
				case "Parameters": return Parameters;
				case "ConditionalOn": return ConditionalOn;
				case "Visible": return Visible;
				case "Admin": return Admin;
				case "Category1": return Category1;
				case "Category2": return Category2;
				case "StudentInfo": return StudentInfo;
				case "Validation": return Validation;
				case "Instructions": return Instructions;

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
					case "Section": _changed = Section != _data; Section = _data; break;
					case "Order": int iOrder = 0; if (int.TryParse(_data, out iOrder)) { _changed = Order != iOrder; Order = iOrder; }; break;
					case "Name": _changed = Name != _data; Name = _data; break;
					case "DataType": _changed = DataType != _data; DataType = _data; break;
					case "Size": int iSize = 0; if (int.TryParse(_data, out iSize)) { _changed = Size != iSize; Size = iSize; }; break;
					case "Width": int iWidth = 0; if (int.TryParse(_data, out iWidth)) { _changed = Width != iWidth; Width = iWidth; }; break;
					case "AllowNull": bool bAllowNull = false; if (bool.TryParse(_data, out bAllowNull)) {  _changed = AllowNull != bAllowNull; AllowNull = bAllowNull; }; break;
					case "Mandatory": bool bMandatory = false; if (bool.TryParse(_data, out bMandatory)) {  _changed = Mandatory != bMandatory; Mandatory = bMandatory; }; break;
					case "Label": _changed = Label != _data; Label = _data; break;
					case "InputType": _changed = InputType != _data; InputType = _data; break;
					case "Parameters": _changed = Parameters != _data; Parameters = _data; break;
					case "ConditionalOn": int iConditionalOn = 0; if (int.TryParse(_data, out iConditionalOn)) { _changed = ConditionalOn != iConditionalOn; ConditionalOn = iConditionalOn; }; break;
					case "Visible": bool bVisible = false; if (bool.TryParse(_data, out bVisible)) {  _changed = Visible != bVisible; Visible = bVisible; }; break;
					case "Admin": bool bAdmin = false; if (bool.TryParse(_data, out bAdmin)) {  _changed = Admin != bAdmin; Admin = bAdmin; }; break;
					case "Category1": _changed = Category1 != _data; Category1 = _data; break;
					case "Category2": _changed = Category2 != _data; Category2 = _data; break;
					case "StudentInfo": _changed = StudentInfo != _data; StudentInfo = _data; break;
					case "Validation": _changed = Validation != _data; Validation = _data; break;
					case "Instructions": _changed = Instructions != _data; Instructions = _data; break;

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
			sb.AppendLine("Section ".PadRight(fieldNameMaxWidth, '.') + " " + Section);
			sb.AppendLine("Order ".PadRight(fieldNameMaxWidth, '.') + " " + Order.ToString());
			sb.AppendLine("Name ".PadRight(fieldNameMaxWidth, '.') + " " + Name);
			sb.AppendLine("DataType ".PadRight(fieldNameMaxWidth, '.') + " " + DataType);
			sb.AppendLine("Size ".PadRight(fieldNameMaxWidth, '.') + " " + Size.ToString());
			sb.AppendLine("Width ".PadRight(fieldNameMaxWidth, '.') + " " + Width.ToString());
			sb.AppendLine("AllowNull ".PadRight(fieldNameMaxWidth, '.') + " " + AllowNull.ToString());
			sb.AppendLine("Mandatory ".PadRight(fieldNameMaxWidth, '.') + " " + Mandatory.ToString());
			sb.AppendLine("Label ".PadRight(fieldNameMaxWidth, '.') + " " + Label);
			sb.AppendLine("InputType ".PadRight(fieldNameMaxWidth, '.') + " " + InputType);
			sb.AppendLine("Parameters ".PadRight(fieldNameMaxWidth, '.') + " " + Parameters);
			sb.AppendLine("ConditionalOn ".PadRight(fieldNameMaxWidth, '.') + " " + ConditionalOn.ToString());
			sb.AppendLine("Visible ".PadRight(fieldNameMaxWidth, '.') + " " + Visible.ToString());
			sb.AppendLine("Admin ".PadRight(fieldNameMaxWidth, '.') + " " + Admin.ToString());
			sb.AppendLine("Category1 ".PadRight(fieldNameMaxWidth, '.') + " " + Category1);
			sb.AppendLine("Category2 ".PadRight(fieldNameMaxWidth, '.') + " " + Category2);
			sb.AppendLine("StudentInfo ".PadRight(fieldNameMaxWidth, '.') + " " + StudentInfo);
			sb.AppendLine("Validation ".PadRight(fieldNameMaxWidth, '.') + " " + Validation);
			sb.AppendLine("Instructions ".PadRight(fieldNameMaxWidth, '.') + " " + Instructions);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Section [" + Section + "]< ");
			sb.Append(">Order [" + Order.ToString() + "]< ");
			sb.Append(">Name [" + Name + "]< ");
			sb.Append(">DataType [" + DataType + "]< ");
			sb.Append(">Size [" + Size.ToString() + "]< ");
			sb.Append(">Width [" + Width.ToString() + "]< ");
			sb.Append(">AllowNull [" + AllowNull.ToString() + "]< ");
			sb.Append(">Mandatory [" + Mandatory.ToString() + "]< ");
			sb.Append(">Label [" + Label + "]< ");
			sb.Append(">InputType [" + InputType + "]< ");
			sb.Append(">Parameters [" + Parameters + "]< ");
			sb.Append(">ConditionalOn [" + ConditionalOn.ToString() + "]< ");
			sb.Append(">Visible [" + Visible.ToString() + "]< ");
			sb.Append(">Admin [" + Admin.ToString() + "]< ");
			sb.Append(">Category1 [" + Category1 + "]< ");
			sb.Append(">Category2 [" + Category2 + "]< ");
			sb.Append(">StudentInfo [" + StudentInfo + "]< ");
			sb.Append(">Validation [" + Validation + "]< ");
			sb.Append(">Instructions [" + Instructions + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
