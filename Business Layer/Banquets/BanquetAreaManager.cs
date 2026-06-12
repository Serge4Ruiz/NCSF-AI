using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.BusinessLayer.Banquets
{
	public partial class BanquetAreaManager
	{
		/// <summary>
		/// 
		/// </summary>
		public void AddBanquetArea()
		{
			var mgrBanquetAreas = new ServiceLayer.Banquets.BanquetAreaManager();
			mgrBanquetAreas.AddBanquetArea();
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlBanquetArea();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlBanquetArea();
			serializer.DeserializeCollection(clearExisting);
		}

	}
}
