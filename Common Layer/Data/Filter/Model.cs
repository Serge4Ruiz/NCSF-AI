using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.Filter
{
	public class Model
	{
		public int PageSize { set; get; }
		public int PageNumber { set; get; }
		public string Soid { set; get; }
		public int? SqlId { set; get; }
		public DateTime? CreatedOn { set; get; }
		public string CreatedID { set; get; }
		public string CreatedBy { set; get; }
		public string CreatedAt { set; get; }
		public DateTime? LastSavedOn { set; get; }
	}
}
