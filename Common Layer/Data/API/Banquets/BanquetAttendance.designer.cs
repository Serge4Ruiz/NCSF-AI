using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Banquets
{
	public partial class BanquetAttendance : Model
	{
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
		public int GuestsCount { set; get; }


		public BanquetAttendance() { }

		public BanquetAttendance(Data.Model.Banquets.BanquetAttendance banquetAttendance)
		{
			Soid = banquetAttendance.Soid;
			CreatedOn = banquetAttendance.CreatedOn;
			CreatedBy = banquetAttendance.CreatedBy;
			CreatedID = banquetAttendance.CreatedID;
			CreatedAt = banquetAttendance.CreatedAt;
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
			GuestsCount = banquetAttendance.Guests.Count();

		}
	}
}
