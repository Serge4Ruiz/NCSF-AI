using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Banquets
{
	public partial class Banquet : Model
	{
		public string BanquetProcessSoid { set; get; }
		public string BanquetAreaSoid { set; get; }
		public string BanquetAreaName { set; get; }
		public DateTime? BanquetDate { set; get; }
		public string BanquetDateTime { set; get; }
		public DateTime? ReservationOn { set; get; }
		public string ReservationDate { set; get; }
		public DateTime? ReservedOn { set; get; }
		public string ReservedDate { set; get; }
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
		public string MealChoices { set; get; }
		public DateTime? EmailOn { set; get; }
		public DateTime? EmailedOn { set; get; }
		public string DocumentName { set; get; }
		public DateTime? RSVPBy { set; get; }
		public string RSVPDate { set; get; }
		public bool? ReservationCompleted { set; get; }
		public string Notes { set; get; }
		public string SpeakerSoid { set; get; }
		public string ChaplainSoid { set; get; }
		public int? TableCount { set; get; }
		public DateTime? MealInfoSentOn { set; get; }
		public string MealInfoSentDate { set; get; }
		public string DocumentTypeSoid { set; get; }
		public string DocumentBatchSoid { set; get; }

	}
}
