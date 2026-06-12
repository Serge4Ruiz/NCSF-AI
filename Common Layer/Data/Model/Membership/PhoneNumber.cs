using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Model.Membership
{
	public partial class PhoneNumber
	{
		public string Full
		{
			get { return string.Format("[{0}] {1} x-{2}", Name, Number, Extension); }
		}
	}
}
