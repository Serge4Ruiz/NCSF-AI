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
	public partial class BanquetHotelRoom : Model, IModel
	{
		public const string FIELD_BANQUETAREAHOTELSOID = "BanquetAreaHotelSoid";
		public const string FIELD_BANQUETSOID = "BanquetSoid";
		public const string FIELD_TRUSTEE1SOID = "Trustee1Soid";
		public const string FIELD_TRUSTEE2SOID = "Trustee2Soid";
		public const string FIELD_ROOMNUMBER = "RoomNumber";
		public const string FIELD_ROOMPRICE = "RoomPrice";
		public const string FIELD_ROOMTAX = "RoomTax";
		public const string FIELD_ROOMTOTAL = "RoomTotal";


		public enum Fields
		{
			BanquetAreaHotelSoid,
			BanquetSoid,
			Trustee1Soid,
			Trustee2Soid,
			RoomNumber,
			RoomPrice,
			RoomTax,
			RoomTotal,

		}



		public string BanquetAreaHotelSoid { set; get; }
		public string BanquetSoid { set; get; }
		public string Trustee1Soid { set; get; }
		public string Trustee2Soid { set; get; }
		public string RoomNumber { set; get; }
		public float RoomPrice { set; get; }
		public float RoomTax { set; get; }
		public float RoomTotal { set; get; }


		public BanquetHotelRoom() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "BanquetAreaHotelSoid": return BanquetAreaHotelSoid;
				case "BanquetSoid": return BanquetSoid;
				case "Trustee1Soid": return Trustee1Soid;
				case "Trustee2Soid": return Trustee2Soid;
				case "RoomNumber": return RoomNumber;
				case "RoomPrice": return RoomPrice;
				case "RoomTax": return RoomTax;
				case "RoomTotal": return RoomTotal;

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
					case "BanquetAreaHotelSoid": _changed = BanquetAreaHotelSoid != _data; BanquetAreaHotelSoid = _data; break;
					case "BanquetSoid": _changed = BanquetSoid != _data; BanquetSoid = _data; break;
					case "Trustee1Soid": _changed = Trustee1Soid != _data; Trustee1Soid = _data; break;
					case "Trustee2Soid": _changed = Trustee2Soid != _data; Trustee2Soid = _data; break;
					case "RoomNumber": _changed = RoomNumber != _data; RoomNumber = _data; break;
					case "RoomPrice": float fRoomPrice = 0f; if (float.TryParse(_data, out fRoomPrice)) { _changed = RoomPrice != fRoomPrice; RoomPrice = fRoomPrice; }; break;
					case "RoomTax": float fRoomTax = 0f; if (float.TryParse(_data, out fRoomTax)) { _changed = RoomTax != fRoomTax; RoomTax = fRoomTax; }; break;
					case "RoomTotal": float fRoomTotal = 0f; if (float.TryParse(_data, out fRoomTotal)) { _changed = RoomTotal != fRoomTotal; RoomTotal = fRoomTotal; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 22;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("BanquetAreaHotelSoid ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetAreaHotelSoid);
			sb.AppendLine("BanquetSoid ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetSoid);
			sb.AppendLine("Trustee1Soid ".PadRight(fieldNameMaxWidth, '.') + " " + Trustee1Soid);
			sb.AppendLine("Trustee2Soid ".PadRight(fieldNameMaxWidth, '.') + " " + Trustee2Soid);
			sb.AppendLine("RoomNumber ".PadRight(fieldNameMaxWidth, '.') + " " + RoomNumber);
			sb.AppendLine("RoomPrice ".PadRight(fieldNameMaxWidth, '.') + " " + RoomPrice.ToString());
			sb.AppendLine("RoomTax ".PadRight(fieldNameMaxWidth, '.') + " " + RoomTax.ToString());
			sb.AppendLine("RoomTotal ".PadRight(fieldNameMaxWidth, '.') + " " + RoomTotal.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">BanquetAreaHotelSoid [" + BanquetAreaHotelSoid + "]< ");
			sb.Append(">BanquetSoid [" + BanquetSoid + "]< ");
			sb.Append(">Trustee1Soid [" + Trustee1Soid + "]< ");
			sb.Append(">Trustee2Soid [" + Trustee2Soid + "]< ");
			sb.Append(">RoomNumber [" + RoomNumber + "]< ");
			sb.Append(">RoomPrice [" + RoomPrice.ToString() + "]< ");
			sb.Append(">RoomTax [" + RoomTax.ToString() + "]< ");
			sb.Append(">RoomTotal [" + RoomTotal.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
