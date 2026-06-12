using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public class BanquetMember
	{
		public string BanquetYear { set; get; }
		public string BanquetAreaName { set; get; }
		public string BanquetDate { set; get; }
		public string BanquetVenue { set; get; }
		public string BanquetAddress { set; get; }
		public string BanquetMap { set; get; }
		public string BanquetRSVPDate { set; get; }
		public string ParticipantRSVPDate { set; get; }
		public bool WillAttend { set; get; }
		public string MealChoice { set; get; }
		public string Driver { set; get; }
		public bool IsDriver { set; get; }
		public string Guest { set; get; }
	}
}
