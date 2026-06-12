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
	public partial class BanquetAttendance : BaseObject
	{
		#region Variables
		private List<BanquetGuest> _Guests;

		#endregion

		#region Properties
		public string BanquetSoid { set; get; }
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public bool IsStudent { set; get; }
		public bool IsAdvisor { set; get; }
		public bool IsTrustee { set; get; }
		public string YearInCollege { set; get; }
		public string DocumentSoid { set; get; }
		public bool RSVP { set; get; }
		public string RSVPTimestamp { set; get; }
		public bool Attending { set; get; }
		public string Preference { set; get; }
		public bool Present { set; get; }
		public string Comment { set; get; }
		public string EmailSoid { set; get; }
		public bool Driver { set; get; }
		public int TableNumber { set; get; }
		public int Order { set; get; }
		public List<BanquetGuest> Guests { set { _Guests = value; } get { return _Guests ?? (_Guests = new List<BanquetGuest>()); } }

		#endregion

		public BanquetAttendance()
			: base()
		{
		}

		public BanquetAttendance(CommonLayer.Data.Model.Banquets.BanquetAttendance banquetAttendance, string userSoid, string userName) : base(banquetAttendance)
		{
			if (banquetAttendance == null)
				return;
			if (banquetAttendance.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(banquetAttendance.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			BanquetSoid = banquetAttendance.BanquetSoid;
			MemberSoid = banquetAttendance.MemberSoid;
			MemberName = banquetAttendance.MemberName;
			AdvisorSoid = banquetAttendance.AdvisorSoid;
			AdvisorName = banquetAttendance.AdvisorName;
			IsStudent = banquetAttendance.IsStudent;
			IsAdvisor = banquetAttendance.IsAdvisor;
			IsTrustee = banquetAttendance.IsTrustee;
			YearInCollege = banquetAttendance.YearInCollege;
			DocumentSoid = banquetAttendance.DocumentSoid;
			RSVP = banquetAttendance.RSVP;
			RSVPTimestamp = banquetAttendance.RSVPTimestamp;
			Attending = banquetAttendance.Attending;
			Preference = banquetAttendance.Preference;
			Present = banquetAttendance.Present;
			Comment = banquetAttendance.Comment;
			EmailSoid = banquetAttendance.EmailSoid;
			Driver = banquetAttendance.Driver;
			TableNumber = banquetAttendance.TableNumber;
			Order = banquetAttendance.Order;
			foreach (var banquetGuest in banquetAttendance.Guests)
				Guests.Add(new BanquetGuest(banquetGuest, userSoid, userName));

		}

		public CommonLayer.Data.Model.Banquets.BanquetAttendance ToModel()
		{
			var banquetAttendance = new CommonLayer.Data.Model.Banquets.BanquetAttendance();
			banquetAttendance.Soid = Id.ToString();
			foreach (var update in Updates)
				banquetAttendance.Updates.Add(update.ToModel());
			banquetAttendance.CreatedAt = CreatedAt;
			banquetAttendance.CreatedBy = CreatedBy;
			banquetAttendance.CreatedID = CreatedID;
			banquetAttendance.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				banquetAttendance.Modifications.Add(update.ToModel());
			banquetAttendance.BanquetSoid = BanquetSoid;
			banquetAttendance.MemberSoid = MemberSoid;
			banquetAttendance.MemberName = MemberName;
			banquetAttendance.AdvisorSoid = AdvisorSoid;
			banquetAttendance.AdvisorName = AdvisorName;
			banquetAttendance.IsStudent = IsStudent;
			banquetAttendance.IsAdvisor = IsAdvisor;
			banquetAttendance.IsTrustee = IsTrustee;
			banquetAttendance.YearInCollege = YearInCollege;
			banquetAttendance.DocumentSoid = DocumentSoid;
			banquetAttendance.RSVP = RSVP;
			banquetAttendance.RSVPTimestamp = RSVPTimestamp;
			banquetAttendance.Attending = Attending;
			banquetAttendance.Preference = Preference;
			banquetAttendance.Present = Present;
			banquetAttendance.Comment = Comment;
			banquetAttendance.EmailSoid = EmailSoid;
			banquetAttendance.Driver = Driver;
			banquetAttendance.TableNumber = TableNumber;
			banquetAttendance.Order = Order;
			foreach (var banquetGuest in Guests)
				banquetAttendance.Guests.Add(banquetGuest.ToModel());

			return banquetAttendance;
		}
	}
}
