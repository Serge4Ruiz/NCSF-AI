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
	public partial class BanquetAreaHotel : Model, IModel
	{
		public const string FIELD_BANQUETAREASOID = "BanquetAreaSoid";
		public const string FIELD_HOTELNAME = "HotelName";
		public const string FIELD_ADDRSTREET = "AddrStreet";
		public const string FIELD_ADDRCITY = "AddrCity";
		public const string FIELD_ADDRSTATE = "AddrState";
		public const string FIELD_ADDRZIP = "AddrZip";
		public const string FIELD_PHONE = "Phone";
		public const string FIELD_EMAIL = "Email";
		public const string FIELD_CONTACT = "Contact";
		public const string FIELD_URL = "Url";
		public const string FIELD_MAP = "Map";
		public const string FIELD_ACTIVE = "Active";


		public enum Fields
		{
			BanquetAreaSoid,
			HotelName,
			AddrStreet,
			AddrCity,
			AddrState,
			AddrZip,
			Phone,
			Email,
			Contact,
			Url,
			Map,
			Active,

		}



		public string BanquetAreaSoid { set; get; }
		public string HotelName { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZip { set; get; }
		public string Phone { set; get; }
		public string Email { set; get; }
		public string Contact { set; get; }
		public string Url { set; get; }
		public string Map { set; get; }
		public bool Active { set; get; }


		public BanquetAreaHotel() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "BanquetAreaSoid": return BanquetAreaSoid;
				case "HotelName": return HotelName;
				case "AddrStreet": return AddrStreet;
				case "AddrCity": return AddrCity;
				case "AddrState": return AddrState;
				case "AddrZip": return AddrZip;
				case "Phone": return Phone;
				case "Email": return Email;
				case "Contact": return Contact;
				case "Url": return Url;
				case "Map": return Map;
				case "Active": return Active;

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
					case "BanquetAreaSoid": _changed = BanquetAreaSoid != _data; BanquetAreaSoid = _data; break;
					case "HotelName": _changed = HotelName != _data; HotelName = _data; break;
					case "AddrStreet": _changed = AddrStreet != _data; AddrStreet = _data; break;
					case "AddrCity": _changed = AddrCity != _data; AddrCity = _data; break;
					case "AddrState": _changed = AddrState != _data; AddrState = _data; break;
					case "AddrZip": _changed = AddrZip != _data; AddrZip = _data; break;
					case "Phone": _changed = Phone != _data; Phone = _data; break;
					case "Email": _changed = Email != _data; Email = _data; break;
					case "Contact": _changed = Contact != _data; Contact = _data; break;
					case "Url": _changed = Url != _data; Url = _data; break;
					case "Map": _changed = Map != _data; Map = _data; break;
					case "Active": bool bActive = false; if (bool.TryParse(_data, out bActive)) {  _changed = Active != bActive; Active = bActive; }; break;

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
			sb.AppendLine("BanquetAreaSoid ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetAreaSoid);
			sb.AppendLine("HotelName ".PadRight(fieldNameMaxWidth, '.') + " " + HotelName);
			sb.AppendLine("AddrStreet ".PadRight(fieldNameMaxWidth, '.') + " " + AddrStreet);
			sb.AppendLine("AddrCity ".PadRight(fieldNameMaxWidth, '.') + " " + AddrCity);
			sb.AppendLine("AddrState ".PadRight(fieldNameMaxWidth, '.') + " " + AddrState);
			sb.AppendLine("AddrZip ".PadRight(fieldNameMaxWidth, '.') + " " + AddrZip);
			sb.AppendLine("Phone ".PadRight(fieldNameMaxWidth, '.') + " " + Phone);
			sb.AppendLine("Email ".PadRight(fieldNameMaxWidth, '.') + " " + Email);
			sb.AppendLine("Contact ".PadRight(fieldNameMaxWidth, '.') + " " + Contact);
			sb.AppendLine("Url ".PadRight(fieldNameMaxWidth, '.') + " " + Url);
			sb.AppendLine("Map ".PadRight(fieldNameMaxWidth, '.') + " " + Map);
			sb.AppendLine("Active ".PadRight(fieldNameMaxWidth, '.') + " " + Active.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">BanquetAreaSoid [" + BanquetAreaSoid + "]< ");
			sb.Append(">HotelName [" + HotelName + "]< ");
			sb.Append(">AddrStreet [" + AddrStreet + "]< ");
			sb.Append(">AddrCity [" + AddrCity + "]< ");
			sb.Append(">AddrState [" + AddrState + "]< ");
			sb.Append(">AddrZip [" + AddrZip + "]< ");
			sb.Append(">Phone [" + Phone + "]< ");
			sb.Append(">Email [" + Email + "]< ");
			sb.Append(">Contact [" + Contact + "]< ");
			sb.Append(">Url [" + Url + "]< ");
			sb.Append(">Map [" + Map + "]< ");
			sb.Append(">Active [" + Active.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
