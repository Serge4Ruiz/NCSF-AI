using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Banquets
{
	public partial class BanquetGuest : Model, IModel
	{
		public const string FIELD_BANQUETSOID = "BanquetSoid";
		public const string FIELD_BANQUETATTENDANCESOID = "BanquetAttendanceSoid";
		public const string FIELD_NAME = "Name";
		public const string FIELD_RELATIONSHIP = "Relationship";
		public const string FIELD_MEALCHOICE = "MealChoice";
		public const string FIELD_PRESENT = "Present";
		public const string FIELD_TABLENUMBER = "TableNumber";
		public const string FIELD_ORDER = "Order";


		public enum Fields
		{
			BanquetSoid,
			BanquetAttendanceSoid,
			Name,
			Relationship,
			MealChoice,
			Present,
			TableNumber,
			Order,

		}



		public string BanquetSoid { set; get; }
		public string BanquetAttendanceSoid { set; get; }
		public string Name { set; get; }
		public string Relationship { set; get; }
		public string MealChoice { set; get; }
		public bool Present { set; get; }
		public int TableNumber { set; get; }
		public int Order { set; get; }


		public BanquetGuest() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "BanquetSoid": return BanquetSoid;
				case "BanquetAttendanceSoid": return BanquetAttendanceSoid;
				case "Name": return Name;
				case "Relationship": return Relationship;
				case "MealChoice": return MealChoice;
				case "Present": return Present;
				case "TableNumber": return TableNumber;
				case "Order": return Order;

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
					case "BanquetSoid": _changed = BanquetSoid != _data; BanquetSoid = _data; break;
					case "BanquetAttendanceSoid": _changed = BanquetAttendanceSoid != _data; BanquetAttendanceSoid = _data; break;
					case "Name": _changed = Name != _data; Name = _data; break;
					case "Relationship": _changed = Relationship != _data; Relationship = _data; break;
					case "MealChoice": _changed = MealChoice != _data; MealChoice = _data; break;
					case "Present": bool bPresent = false; if (bool.TryParse(_data, out bPresent)) {  _changed = Present != bPresent; Present = bPresent; }; break;
					case "TableNumber": int iTableNumber = 0; if (int.TryParse(_data, out iTableNumber)) { _changed = TableNumber != iTableNumber; TableNumber = iTableNumber; }; break;
					case "Order": int iOrder = 0; if (int.TryParse(_data, out iOrder)) { _changed = Order != iOrder; Order = iOrder; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 23;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("BanquetSoid ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetSoid);
			sb.AppendLine("BanquetAttendanceSoid ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetAttendanceSoid);
			sb.AppendLine("Name ".PadRight(fieldNameMaxWidth, '.') + " " + Name);
			sb.AppendLine("Relationship ".PadRight(fieldNameMaxWidth, '.') + " " + Relationship);
			sb.AppendLine("MealChoice ".PadRight(fieldNameMaxWidth, '.') + " " + MealChoice);
			sb.AppendLine("Present ".PadRight(fieldNameMaxWidth, '.') + " " + Present.ToString());
			sb.AppendLine("TableNumber ".PadRight(fieldNameMaxWidth, '.') + " " + TableNumber.ToString());
			sb.AppendLine("Order ".PadRight(fieldNameMaxWidth, '.') + " " + Order.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">BanquetSoid [" + BanquetSoid + "]< ");
			sb.Append(">BanquetAttendanceSoid [" + BanquetAttendanceSoid + "]< ");
			sb.Append(">Name [" + Name + "]< ");
			sb.Append(">Relationship [" + Relationship + "]< ");
			sb.Append(">MealChoice [" + MealChoice + "]< ");
			sb.Append(">Present [" + Present.ToString() + "]< ");
			sb.Append(">TableNumber [" + TableNumber.ToString() + "]< ");
			sb.Append(">Order [" + Order.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
