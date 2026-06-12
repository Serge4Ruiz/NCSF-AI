using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class Check : Model
	{
		public string StudentName { set; get; }
		public string StudentSoid { set; get; }
		public string YearInCollege { set; get; }
		public float? Amount { set; get; }
		public string CheckNumber { set; get; }
		public string Recipient { set; get; }
		public string AddressSoid { set; get; }
		public DateTime? PrintedOn { set; get; }
		public string PrintedOnDate { set; get; }
		public DateTime? SentOn { set; get; }
		public DateTime? ReturnedOn { set; get; }
		public string Comments { set; get; }
		public bool? Cashed { set; get; }
		public string FileMakerProSoid { set; get; }
		public string Error { set; get; }

	}
}
