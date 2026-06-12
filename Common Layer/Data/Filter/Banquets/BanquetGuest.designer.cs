using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Banquets
{
	public partial class BanquetGuest : Model
	{
		public string BanquetSoid { set; get; }
		public string BanquetAttendanceSoid { set; get; }
		public string Name { set; get; }
		public string Relationship { set; get; }
		public string MealChoice { set; get; }
		public bool? Present { set; get; }
		public int? TableNumber { set; get; }
		public int? Order { set; get; }

	}
}
