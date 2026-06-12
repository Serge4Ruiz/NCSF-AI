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
	public partial class BanquetArea : BaseDocument
	{
		#region Variables
		private List<BanquetAreaHotel> _Hotels;

		#endregion

		#region Properties
		public string Area { set; get; }
		public string Venue { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZipCode { set; get; }
		public string Contact { set; get; }
		public string EmailAddress { set; get; }
		public string PhoneNumber { set; get; }
		public string Url { set; get; }
		public string Map { set; get; }
		public bool Active { set; get; }
		public string Color { set; get; }
		public List<BanquetAreaHotel> Hotels { set { _Hotels = value; } get { return _Hotels ?? (_Hotels = new List<BanquetAreaHotel>()); } }

		#endregion

		public BanquetArea()
			: base()
		{
		}

		public BanquetArea(CommonLayer.Data.Model.Banquets.BanquetArea banquetArea, string userSoid, string userName) : base(banquetArea)
		{
			if (banquetArea == null)
				return;
			if (banquetArea.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(banquetArea.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Area = banquetArea.Area;
			Venue = banquetArea.Venue;
			AddrStreet = banquetArea.AddrStreet;
			AddrCity = banquetArea.AddrCity;
			AddrState = banquetArea.AddrState;
			AddrZipCode = banquetArea.AddrZipCode;
			Contact = banquetArea.Contact;
			EmailAddress = banquetArea.EmailAddress;
			PhoneNumber = banquetArea.PhoneNumber;
			Url = banquetArea.Url;
			Map = banquetArea.Map;
			Active = banquetArea.Active;
			Color = banquetArea.Color;
			foreach (var banquetAreaHotel in banquetArea.Hotels)
				Hotels.Add(new BanquetAreaHotel(banquetAreaHotel, userSoid, userName));

		}

		public CommonLayer.Data.Model.Banquets.BanquetArea ToModel()
		{
			var banquetArea = new CommonLayer.Data.Model.Banquets.BanquetArea();
			banquetArea.Soid = Id.ToString();
			foreach (var update in Updates)
				banquetArea.Updates.Add(update.ToModel());
			banquetArea.CreatedAt = CreatedAt;
			banquetArea.CreatedBy = CreatedBy;
			banquetArea.CreatedID = CreatedID;
			banquetArea.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				banquetArea.Modifications.Add(update.ToModel());
			banquetArea.Area = Area;
			banquetArea.Venue = Venue;
			banquetArea.AddrStreet = AddrStreet;
			banquetArea.AddrCity = AddrCity;
			banquetArea.AddrState = AddrState;
			banquetArea.AddrZipCode = AddrZipCode;
			banquetArea.Contact = Contact;
			banquetArea.EmailAddress = EmailAddress;
			banquetArea.PhoneNumber = PhoneNumber;
			banquetArea.Url = Url;
			banquetArea.Map = Map;
			banquetArea.Active = Active;
			banquetArea.Color = Color;
			foreach (var banquetAreaHotel in Hotels)
				banquetArea.Hotels.Add(banquetAreaHotel.ToModel());

			return banquetArea;
		}
	}
}
