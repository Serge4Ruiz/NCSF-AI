using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class Candidate
	{
		public string ApplicationNameFull { set; get; }
		public string ApplicationSATTotal { set; get; }
		public int ApplicationRank { set; get; }

		public float Total
		{
			get
			{
				return TravelCost + Tolls + Hotel;
			}
		}
	}
}
