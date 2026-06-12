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
	public partial class BanquetHotelRoom : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string BanquetAreaHotelSoid { set; get; }
		public string BanquetSoid { set; get; }
		public string Trustee1Soid { set; get; }
		public string Trustee2Soid { set; get; }
		public string RoomNumber { set; get; }
		public float RoomPrice { set; get; }
		public float RoomTax { set; get; }
		public float RoomTotal { set; get; }

		#endregion

		public BanquetHotelRoom()
			: base()
		{
		}

		public BanquetHotelRoom(CommonLayer.Data.Model.Banquets.BanquetHotelRoom banquetHotelRoom, string userSoid, string userName) : base(banquetHotelRoom)
		{
			if (banquetHotelRoom == null)
				return;
			if (banquetHotelRoom.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(banquetHotelRoom.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			BanquetAreaHotelSoid = banquetHotelRoom.BanquetAreaHotelSoid;
			BanquetSoid = banquetHotelRoom.BanquetSoid;
			Trustee1Soid = banquetHotelRoom.Trustee1Soid;
			Trustee2Soid = banquetHotelRoom.Trustee2Soid;
			RoomNumber = banquetHotelRoom.RoomNumber;
			RoomPrice = banquetHotelRoom.RoomPrice;
			RoomTax = banquetHotelRoom.RoomTax;
			RoomTotal = banquetHotelRoom.RoomTotal;

		}

		public CommonLayer.Data.Model.Banquets.BanquetHotelRoom ToModel()
		{
			var banquetHotelRoom = new CommonLayer.Data.Model.Banquets.BanquetHotelRoom();
			banquetHotelRoom.Soid = Id.ToString();
			foreach (var update in Updates)
				banquetHotelRoom.Updates.Add(update.ToModel());
			banquetHotelRoom.CreatedAt = CreatedAt;
			banquetHotelRoom.CreatedBy = CreatedBy;
			banquetHotelRoom.CreatedID = CreatedID;
			banquetHotelRoom.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				banquetHotelRoom.Modifications.Add(update.ToModel());
			banquetHotelRoom.BanquetAreaHotelSoid = BanquetAreaHotelSoid;
			banquetHotelRoom.BanquetSoid = BanquetSoid;
			banquetHotelRoom.Trustee1Soid = Trustee1Soid;
			banquetHotelRoom.Trustee2Soid = Trustee2Soid;
			banquetHotelRoom.RoomNumber = RoomNumber;
			banquetHotelRoom.RoomPrice = RoomPrice;
			banquetHotelRoom.RoomTax = RoomTax;
			banquetHotelRoom.RoomTotal = RoomTotal;

			return banquetHotelRoom;
		}
	}
}
