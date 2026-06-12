using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Core.Utility
{

	public class BatchUpdateModel<T>
	{
		public T Item { get; set; }
		public List<string> FieldUpdates { get; set; }
	}
}
