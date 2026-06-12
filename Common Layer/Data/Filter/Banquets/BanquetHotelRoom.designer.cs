using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Banquets
{
	public partial class BanquetHotelRoom : Model
	{
		public string BanquetAreaHotelSoid { set; get; }
		public string BanquetSoid { set; get; }
		public string Trustee1Soid { set; get; }
		public string Trustee2Soid { set; get; }
		public string RoomNumber { set; get; }
		public float? RoomPrice { set; get; }
		public float? RoomTax { set; get; }
		public float? RoomTotal { set; get; }

	}
}
