using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Banquets
{
	public partial class BanquetArea : Model
	{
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
		public int HotelsCount { set; get; }


		public BanquetArea() { }

		public BanquetArea(Data.Model.Banquets.BanquetArea banquetArea)
		{
			Soid = banquetArea.Soid;
			CreatedOn = banquetArea.CreatedOn;
			CreatedBy = banquetArea.CreatedBy;
			CreatedID = banquetArea.CreatedID;
			CreatedAt = banquetArea.CreatedAt;
			Area = banquetArea.Area;
			Venue = banquetArea.Venue;
			AddrStreet = banquetArea.AddrStreet;
			AddrCity = banquetArea.AddrCity;
			AddrState = banquetArea.AddrState;
			AddrZipCode = banquetArea.AddrZipCode;
			Contact = banquetArea.Contact;
			EmailAddress = banquetArea.EmailAddress;
			PhoneNumber = banquetArea.PhoneNumber;
			Url = banquetArea.Url;
			Map = banquetArea.Map;
			Active = banquetArea.Active;
			Color = banquetArea.Color;
			HotelsCount = banquetArea.Hotels.Count();

		}
	}
}
