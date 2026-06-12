using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Banquets
{
	public partial class BanquetAttendance : Model
	{
		public string BanquetSoid { set; get; }
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public bool? IsStudent { set; get; }
		public bool? IsAdvisor { set; get; }
		public bool? IsTrustee { set; get; }
		public string YearInCollege { set; get; }
		public string DocumentSoid { set; get; }
		public bool? RSVP { set; get; }
		public string RSVPTimestamp { set; get; }
		public bool? Attending { set; get; }
		public string Preference { set; get; }
		public bool? Present { set; get; }
		public string Comment { set; get; }
		public string EmailSoid { set; get; }
		public bool? Driver { set; get; }
		public int? TableNumber { set; get; }
		public int? Order { set; get; }

	}
}
