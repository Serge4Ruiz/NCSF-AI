using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.Model.Admin
{
	public class AdminPackage
	{
		public DateTime Timestamp { set; get; }
		public List<User> UserList { set; get; } = new List<User>();
		//public List<> List { set; get; } = new List<>();
		//public List<> List { set; get; } = new List<>();
		//public List<> List { set; get; } = new List<>();
		//public List<> List { set; get; } = new List<>();
	}
}
