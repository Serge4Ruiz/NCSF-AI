using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Banquets.Model
{
	[BsonIgnoreExtraElements]
	public partial class BanquetGuest : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string BanquetSoid { set; get; }
		public string BanquetAttendanceSoid { set; get; }
		public string Name { set; get; }
		public string Relationship { set; get; }
		public string MealChoice { set; get; }
		public bool Present { set; get; }
		public int TableNumber { set; get; }
		public int Order { set; get; }

		#endregion

		public BanquetGuest()
			: base()
		{
		}

		public BanquetGuest(CommonLayer.Data.Model.Banquets.BanquetGuest banquetGuest, string userSoid, string userName) : base(banquetGuest)
		{
			if (banquetGuest == null)
				return;
			if (banquetGuest.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(banquetGuest.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			BanquetSoid = banquetGuest.BanquetSoid;
			BanquetAttendanceSoid = banquetGuest.BanquetAttendanceSoid;
			Name = banquetGuest.Name;
			Relationship = banquetGuest.Relationship;
			MealChoice = banquetGuest.MealChoice;
			Present = banquetGuest.Present;
			TableNumber = banquetGuest.TableNumber;
			Order = banquetGuest.Order;

		}

		public CommonLayer.Data.Model.Banquets.BanquetGuest ToModel()
		{
			var banquetGuest = new CommonLayer.Data.Model.Banquets.BanquetGuest();
			banquetGuest.Soid = Id.ToString();
			foreach (var update in Updates)
				banquetGuest.Updates.Add(update.ToModel());
			banquetGuest.CreatedAt = CreatedAt;
			banquetGuest.CreatedBy = CreatedBy;
			banquetGuest.CreatedID = CreatedID;
			banquetGuest.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				banquetGuest.Modifications.Add(update.ToModel());
			banquetGuest.BanquetSoid = BanquetSoid;
			banquetGuest.BanquetAttendanceSoid = BanquetAttendanceSoid;
			banquetGuest.Name = Name;
			banquetGuest.Relationship = Relationship;
			banquetGuest.MealChoice = MealChoice;
			banquetGuest.Present = Present;
			banquetGuest.TableNumber = TableNumber;
			banquetGuest.Order = Order;

			return banquetGuest;
		}
	}
}
