using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.BusinessLayer.Admin
{
	public partial class ReportDefinitionManager
	{
		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlAdminReportDefinition();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlAdminReportDefinition();
			serializer.DeserializeCollection(clearExisting);
		}
	}
}
