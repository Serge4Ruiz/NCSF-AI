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
	public partial class MemberCheck : Model, IModel
	{
		public const string FIELD_CHECKSOID = "CheckSoid";
		public const string FIELD_AMOUNT = "Amount";
		public const string FIELD_CHECKNUMBER = "CheckNumber";
		public const string FIELD_PRINTEDON = "PrintedOn";


		public enum Fields
		{
			CheckSoid,
			Amount,
			CheckNumber,
			PrintedOn,

		}



		public string CheckSoid { set; get; }
		public float Amount { set; get; }
		public string CheckNumber { set; get; }
		public DateTime? PrintedOn { set; get; }


		public MemberCheck() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "CheckSoid": return CheckSoid;
				case "Amount": return Amount;
				case "CheckNumber": return CheckNumber;
				case "PrintedOn": return PrintedOn;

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
					case "CheckSoid": _changed = CheckSoid != _data; CheckSoid = _data; break;
					case "Amount": float fAmount = 0f; if (float.TryParse(_data, out fAmount)) { _changed = Amount != fAmount; Amount = fAmount; }; break;
					case "CheckNumber": _changed = CheckNumber != _data; CheckNumber = _data; break;
					case "PrintedOn": DateTime datePrintedOn = new DateTime(); if (DateTime.TryParse(_data, out datePrintedOn)) { _changed = PrintedOn != datePrintedOn; PrintedOn = datePrintedOn; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 13;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("CheckSoid ".PadRight(fieldNameMaxWidth, '.') + " " + CheckSoid);
			sb.AppendLine("Amount ".PadRight(fieldNameMaxWidth, '.') + " " + Amount.ToString());
			sb.AppendLine("CheckNumber ".PadRight(fieldNameMaxWidth, '.') + " " + CheckNumber);
			sb.AppendLine("PrintedOn ".PadRight(fieldNameMaxWidth, '.') + " " + PrintedOn.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">CheckSoid [" + CheckSoid + "]< ");
			sb.Append(">Amount [" + Amount.ToString() + "]< ");
			sb.Append(">CheckNumber [" + CheckNumber + "]< ");
			sb.Append(">PrintedOn [" + PrintedOn.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
