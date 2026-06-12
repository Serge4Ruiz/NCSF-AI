using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Banquets
{
	public partial class BanquetGuest : Model
	{
		public string BanquetSoid { set; get; }
		public string BanquetAttendanceSoid { set; get; }
		public string Name { set; get; }
		public string Relationship { set; get; }
		public string MealChoice { set; get; }
		public bool Present { set; get; }
		public int TableNumber { set; get; }
		public int Order { set; get; }


		public BanquetGuest() { }

		public BanquetGuest(Data.Model.Banquets.BanquetGuest banquetGuest)
		{
			Soid = banquetGuest.Soid;
			CreatedOn = banquetGuest.CreatedOn;
			CreatedBy = banquetGuest.CreatedBy;
			CreatedID = banquetGuest.CreatedID;
			CreatedAt = banquetGuest.CreatedAt;
			BanquetSoid = banquetGuest.BanquetSoid;
			BanquetAttendanceSoid = banquetGuest.BanquetAttendanceSoid;
			Name = banquetGuest.Name;
			Relationship = banquetGuest.Relationship;
			MealChoice = banquetGuest.MealChoice;
			Present = banquetGuest.Present;
			TableNumber = banquetGuest.TableNumber;
			Order = banquetGuest.Order;

		}
	}
}
