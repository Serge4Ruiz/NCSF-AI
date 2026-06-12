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
	public partial class BanquetAreaHotel : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string BanquetAreaSoid { set; get; }
		public string HotelName { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZip { set; get; }
		public string Phone { set; get; }
		public string Email { set; get; }
		public string Contact { set; get; }
		public string Url { set; get; }
		public string Map { set; get; }
		public bool Active { set; get; }

		#endregion

		public BanquetAreaHotel()
			: base()
		{
		}

		public BanquetAreaHotel(CommonLayer.Data.Model.Banquets.BanquetAreaHotel banquetAreaHotel, string userSoid, string userName) : base(banquetAreaHotel)
		{
			if (banquetAreaHotel == null)
				return;
			if (banquetAreaHotel.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(banquetAreaHotel.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			BanquetAreaSoid = banquetAreaHotel.BanquetAreaSoid;
			HotelName = banquetAreaHotel.HotelName;
			AddrStreet = banquetAreaHotel.AddrStreet;
			AddrCity = banquetAreaHotel.AddrCity;
			AddrState = banquetAreaHotel.AddrState;
			AddrZip = banquetAreaHotel.AddrZip;
			Phone = banquetAreaHotel.Phone;
			Email = banquetAreaHotel.Email;
			Contact = banquetAreaHotel.Contact;
			Url = banquetAreaHotel.Url;
			Map = banquetAreaHotel.Map;
			Active = banquetAreaHotel.Active;

		}

		public CommonLayer.Data.Model.Banquets.BanquetAreaHotel ToModel()
		{
			var banquetAreaHotel = new CommonLayer.Data.Model.Banquets.BanquetAreaHotel();
			banquetAreaHotel.Soid = Id.ToString();
			foreach (var update in Updates)
				banquetAreaHotel.Updates.Add(update.ToModel());
			banquetAreaHotel.CreatedAt = CreatedAt;
			banquetAreaHotel.CreatedBy = CreatedBy;
			banquetAreaHotel.CreatedID = CreatedID;
			banquetAreaHotel.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				banquetAreaHotel.Modifications.Add(update.ToModel());
			banquetAreaHotel.BanquetAreaSoid = BanquetAreaSoid;
			banquetAreaHotel.HotelName = HotelName;
			banquetAreaHotel.AddrStreet = AddrStreet;
			banquetAreaHotel.AddrCity = AddrCity;
			banquetAreaHotel.AddrState = AddrState;
			banquetAreaHotel.AddrZip = AddrZip;
			banquetAreaHotel.Phone = Phone;
			banquetAreaHotel.Email = Email;
			banquetAreaHotel.Contact = Contact;
			banquetAreaHotel.Url = Url;
			banquetAreaHotel.Map = Map;
			banquetAreaHotel.Active = Active;

			return banquetAreaHotel;
		}
	}
}
