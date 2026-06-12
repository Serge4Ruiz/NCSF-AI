using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Banquets
{
	public partial class BanquetAreaManager
	{
		/// <summary>
		/// 
		/// </summary>
		public void AddBanquetArea()
		{
			var banquetArea = new CommonLayer.Data.Model.Banquets.BanquetArea();
			banquetArea.CreatedOn = DateTime.UtcNow;
			SaveBanquetArea(banquetArea);
		}
	}
}
