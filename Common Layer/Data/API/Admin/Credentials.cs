using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Admin
{
	public class Credentials
	{
		public string Username { get; set; }
		public string Password { get; set; }
		public string Source { set; get; }
		public string Token { set; get; }
	}
}
