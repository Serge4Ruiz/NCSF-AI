using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Banquets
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
		public bool? Active { set; get; }

	}
}
