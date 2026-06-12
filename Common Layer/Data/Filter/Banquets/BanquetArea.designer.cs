using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Banquets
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
		public bool? Active { set; get; }
		public string Color { set; get; }

	}
}
