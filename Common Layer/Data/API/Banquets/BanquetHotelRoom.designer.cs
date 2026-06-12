using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Banquets
{
	public partial class BanquetHotelRoom : Model
	{
		public string BanquetAreaHotelSoid { set; get; }
		public string BanquetSoid { set; get; }
		public string Trustee1Soid { set; get; }
		public string Trustee2Soid { set; get; }
		public string RoomNumber { set; get; }
		public float RoomPrice { set; get; }
		public float RoomTax { set; get; }
		public float RoomTotal { set; get; }


		public BanquetHotelRoom() { }

		public BanquetHotelRoom(Data.Model.Banquets.BanquetHotelRoom banquetHotelRoom)
		{
			Soid = banquetHotelRoom.Soid;
			CreatedOn = banquetHotelRoom.CreatedOn;
			CreatedBy = banquetHotelRoom.CreatedBy;
			CreatedID = banquetHotelRoom.CreatedID;
			CreatedAt = banquetHotelRoom.CreatedAt;
			BanquetAreaHotelSoid = banquetHotelRoom.BanquetAreaHotelSoid;
			BanquetSoid = banquetHotelRoom.BanquetSoid;
			Trustee1Soid = banquetHotelRoom.Trustee1Soid;
			Trustee2Soid = banquetHotelRoom.Trustee2Soid;
			RoomNumber = banquetHotelRoom.RoomNumber;
			RoomPrice = banquetHotelRoom.RoomPrice;
			RoomTax = banquetHotelRoom.RoomTax;
			RoomTotal = banquetHotelRoom.RoomTotal;

		}
	}
}
