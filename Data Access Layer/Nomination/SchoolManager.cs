using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.DataAccessLayer.Nomination
{
	public partial class SchoolManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="name"></param>
		/// <param name="city"></param>
		/// <returns></returns>
		public List<string> SearchSchools(string name, string city)
		{
			var dbSchools = new DataLayer.MongoDB.Nomination.SchoolDB();
			return dbSchools.SearchSchools(name, city);
		}
	}
}
