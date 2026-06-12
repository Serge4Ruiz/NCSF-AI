using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Banquets
{
	public partial class BanquetAreaHotel : Model
	{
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


		public BanquetAreaHotel() { }

		public BanquetAreaHotel(Data.Model.Banquets.BanquetAreaHotel banquetAreaHotel)
		{
			Soid = banquetAreaHotel.Soid;
			CreatedOn = banquetAreaHotel.CreatedOn;
			CreatedBy = banquetAreaHotel.CreatedBy;
			CreatedID = banquetAreaHotel.CreatedID;
			CreatedAt = banquetAreaHotel.CreatedAt;
			BanquetAreaSoid = banquetAreaHotel.BanquetAreaSoid;
			HotelName = banquetAreaHotel.HotelName;
			AddrStreet = banquetAreaHotel.AddrStreet;
			AddrCity = banquetAreaHotel.AddrCity;
			AddrState = banquetAreaHotel.AddrState;
			AddrZip = banquetAreaHotel.AddrZip;
			Phone = banquetAreaHotel.Phone;
			Email = banquetAreaHotel.Email;
			Contact = banquetAreaHotel.Contact;
			Url = banquetAreaHotel.Url;
			Map = banquetAreaHotel.Map;
			Active = banquetAreaHotel.Active;

		}
	}
}
