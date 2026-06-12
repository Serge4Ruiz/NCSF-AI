using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Core.Utility
{
	public class ChangeRequest
	{
		public string UserName { set; get; }
		public string UserSoid { set; get; }
		public string ObjectSoid { set; get; }
		public string FieldName { set; get; }
		public string Data { set; get; }

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
			return string.Format("{0} [{1}] : {2} | {3} | {4}", UserName, UserSoid, ObjectSoid, FieldName, Data);
		}
	}
}
