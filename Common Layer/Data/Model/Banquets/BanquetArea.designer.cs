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
	public partial class BanquetArea : Model, IModel
	{
		public const string FIELD_AREA = "Area";
		public const string FIELD_VENUE = "Venue";
		public const string FIELD_ADDRSTREET = "AddrStreet";
		public const string FIELD_ADDRCITY = "AddrCity";
		public const string FIELD_ADDRSTATE = "AddrState";
		public const string FIELD_ADDRZIPCODE = "AddrZipCode";
		public const string FIELD_CONTACT = "Contact";
		public const string FIELD_EMAILADDRESS = "EmailAddress";
		public const string FIELD_PHONENUMBER = "PhoneNumber";
		public const string FIELD_URL = "Url";
		public const string FIELD_MAP = "Map";
		public const string FIELD_ACTIVE = "Active";
		public const string FIELD_COLOR = "Color";
		public const string FIELD_HOTELS = "Hotels";


		public enum Fields
		{
			Area,
			Venue,
			AddrStreet,
			AddrCity,
			AddrState,
			AddrZipCode,
			Contact,
			EmailAddress,
			PhoneNumber,
			Url,
			Map,
			Active,
			Color,
			Hotels,

		}

		private List<BanquetAreaHotel> _hotels;


		public string Area { set; get; }
		public string Venue { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZipCode { set; get; }
		public string Contact { set; get; }
		public string EmailAddress { set; get; }
		public string PhoneNumber { set; get; }
		public string Url { set; get; }
		public string Map { set; get; }
		public bool Active { set; get; }
		public string Color { set; get; }
		public List<BanquetAreaHotel> Hotels { set { _hotels = value; } get { return _hotels ?? (_hotels = new List<BanquetAreaHotel>()); } }


		public BanquetArea() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Area": return Area;
				case "Venue": return Venue;
				case "AddrStreet": return AddrStreet;
				case "AddrCity": return AddrCity;
				case "AddrState": return AddrState;
				case "AddrZipCode": return AddrZipCode;
				case "Contact": return Contact;
				case "EmailAddress": return EmailAddress;
				case "PhoneNumber": return PhoneNumber;
				case "Url": return Url;
				case "Map": return Map;
				case "Active": return Active;
				case "Color": return Color;
				case "Hotels": return Hotels;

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
					case "Area": _changed = Area != _data; Area = _data; break;
					case "Venue": _changed = Venue != _data; Venue = _data; break;
					case "AddrStreet": _changed = AddrStreet != _data; AddrStreet = _data; break;
					case "AddrCity": _changed = AddrCity != _data; AddrCity = _data; break;
					case "AddrState": _changed = AddrState != _data; AddrState = _data; break;
					case "AddrZipCode": _changed = AddrZipCode != _data; AddrZipCode = _data; break;
					case "Contact": _changed = Contact != _data; Contact = _data; break;
					case "EmailAddress": _changed = EmailAddress != _data; EmailAddress = _data; break;
					case "PhoneNumber": _changed = PhoneNumber != _data; PhoneNumber = _data; break;
					case "Url": _changed = Url != _data; Url = _data; break;
					case "Map": _changed = Map != _data; Map = _data; break;
					case "Active": bool bActive = false; if (bool.TryParse(_data, out bActive)) {  _changed = Active != bActive; Active = bActive; }; break;
					case "Color": _changed = Color != _data; Color = _data; break;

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
			sb.AppendLine("Area ".PadRight(fieldNameMaxWidth, '.') + " " + Area);
			sb.AppendLine("Venue ".PadRight(fieldNameMaxWidth, '.') + " " + Venue);
			sb.AppendLine("AddrStreet ".PadRight(fieldNameMaxWidth, '.') + " " + AddrStreet);
			sb.AppendLine("AddrCity ".PadRight(fieldNameMaxWidth, '.') + " " + AddrCity);
			sb.AppendLine("AddrState ".PadRight(fieldNameMaxWidth, '.') + " " + AddrState);
			sb.AppendLine("AddrZipCode ".PadRight(fieldNameMaxWidth, '.') + " " + AddrZipCode);
			sb.AppendLine("Contact ".PadRight(fieldNameMaxWidth, '.') + " " + Contact);
			sb.AppendLine("EmailAddress ".PadRight(fieldNameMaxWidth, '.') + " " + EmailAddress);
			sb.AppendLine("PhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneNumber);
			sb.AppendLine("Url ".PadRight(fieldNameMaxWidth, '.') + " " + Url);
			sb.AppendLine("Map ".PadRight(fieldNameMaxWidth, '.') + " " + Map);
			sb.AppendLine("Active ".PadRight(fieldNameMaxWidth, '.') + " " + Active.ToString());
			sb.AppendLine("Color ".PadRight(fieldNameMaxWidth, '.') + " " + Color);
			sb.AppendLine("Hotels ".PadRight(fieldNameMaxWidth, '.') + " " + Hotels.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Area [" + Area + "]< ");
			sb.Append(">Venue [" + Venue + "]< ");
			sb.Append(">AddrStreet [" + AddrStreet + "]< ");
			sb.Append(">AddrCity [" + AddrCity + "]< ");
			sb.Append(">AddrState [" + AddrState + "]< ");
			sb.Append(">AddrZipCode [" + AddrZipCode + "]< ");
			sb.Append(">Contact [" + Contact + "]< ");
			sb.Append(">EmailAddress [" + EmailAddress + "]< ");
			sb.Append(">PhoneNumber [" + PhoneNumber + "]< ");
			sb.Append(">Url [" + Url + "]< ");
			sb.Append(">Map [" + Map + "]< ");
			sb.Append(">Active [" + Active.ToString() + "]< ");
			sb.Append(">Color [" + Color + "]< ");
			sb.Append(">Hotels [" + Hotels.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
