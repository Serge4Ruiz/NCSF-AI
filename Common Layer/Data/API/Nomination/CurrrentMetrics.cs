using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public class CurrrentMetrics
	{
		public int GreenSize { get; set; }
		public int YellowSize { get; set; }
		public int RedSize { get; set; }
		public int Approved { get; set; }
		public int Pending { get; set; }
		public int Rejected { get; set; }
		public int Alternate { get; set; }
		public int Underachiever { get; set; }
		public int Declined { get; set; }
		public int NotConsidered { get; set; }
	}
}
