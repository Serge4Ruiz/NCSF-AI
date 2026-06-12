using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class Candidate : Model, IModel
	{
		public const string FIELD_APPLICATIONSOID = "ApplicationSoid";
		public const string FIELD_YEAR = "Year";
		public const string FIELD_RANK = "Rank";
		public const string FIELD_GPA = "GPA";
		public const string FIELD_FIRSTNAME = "FirstName";
		public const string FIELD_LASTNAME = "LastName";
		public const string FIELD_FULLNAME = "FullName";
		public const string FIELD_ADDRSTREET = "AddrStreet";
		public const string FIELD_ADDRCITY = "AddrCity";
		public const string FIELD_ADDRZIPCODE = "AddrZipCode";
		public const string FIELD_PHONENUMBER = "PhoneNumber";
		public const string FIELD_EMAILADDRESS = "EmailAddress";
		public const string FIELD_INTERVIEWSOID = "InterviewSoid";
		public const string FIELD_DISTANCE = "Distance";
		public const string FIELD_TRAVELCOST = "TravelCost";
		public const string FIELD_TOLLS = "Tolls";
		public const string FIELD_HOTEL = "Hotel";
		public const string FIELD_PAYMENT = "Payment";
		public const string FIELD_MEAL = "Meal";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_SLOT = "Slot";
		public const string FIELD_INTERVIEWERNAMES = "InterviewerNames";
		public const string FIELD_INTERVIEWTIME = "InterviewTime";
		public const string FIELD_INTERVIEWTIMESTAMP = "InterviewTimestamp";
		public const string FIELD_APPROVEDON = "ApprovedOn";
		public const string FIELD_APPROVEDDATE = "ApprovedDate";
		public const string FIELD_ALTERNATEON = "AlternateOn";
		public const string FIELD_ALTERNATEDATE = "AlternateDate";
		public const string FIELD_REJECTEDON = "RejectedOn";
		public const string FIELD_REJECTEDDATE = "RejectedDate";
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_STATUS = "Status";
		public const string FIELD_DECISION = "Decision";
		public const string FIELD_PRESENT = "Present";
		public const string FIELD_GPAWEIGHTED = "GPAWeighted";
		public const string FIELD_INTERVIEWTIMESLOT = "InterviewTimeSlot";
		public const string FIELD_GPANONWEIGHTED = "GPANonWeighted";
		public const string FIELD_GUESTS = "Guests";


		public enum Fields
		{
			ApplicationSoid,
			Year,
			Rank,
			GPA,
			FirstName,
			LastName,
			FullName,
			AddrStreet,
			AddrCity,
			AddrZipCode,
			PhoneNumber,
			EmailAddress,
			InterviewSoid,
			Distance,
			TravelCost,
			Tolls,
			Hotel,
			Payment,
			Meal,
			Notes,
			Slot,
			InterviewerNames,
			InterviewTime,
			InterviewTimestamp,
			ApprovedOn,
			ApprovedDate,
			AlternateOn,
			AlternateDate,
			RejectedOn,
			RejectedDate,
			MemberSoid,
			Status,
			Decision,
			Present,
			GPAWeighted,
			InterviewTimeSlot,
			GPANonWeighted,
			Guests,

		}

		private List<CandidateGuest> _guests;


		public string ApplicationSoid { set; get; }
		public int Year { set; get; }
		public int Rank { set; get; }
		public float GPA { set; get; }
		public string FirstName { set; get; }
		public string LastName { set; get; }
		public string FullName { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrZipCode { set; get; }
		public string PhoneNumber { set; get; }
		public string EmailAddress { set; get; }
		public string InterviewSoid { set; get; }
		public float Distance { set; get; }
		public float TravelCost { set; get; }
		public float Tolls { set; get; }
		public float Hotel { set; get; }
		public float Payment { set; get; }
		public string Meal { set; get; }
		public string Notes { set; get; }
		public int Slot { set; get; }
		public string InterviewerNames { set; get; }
		public DateTime InterviewTime { set; get; }
		public string InterviewTimestamp { set; get; }
		public DateTime? ApprovedOn { set; get; }
		public string ApprovedDate { set; get; }
		public DateTime? AlternateOn { set; get; }
		public string AlternateDate { set; get; }
		public DateTime? RejectedOn { set; get; }
		public string RejectedDate { set; get; }
		public string MemberSoid { set; get; }
		public string Status { set; get; }
		public string Decision { set; get; }
		public bool Present { set; get; }
		public float GPAWeighted { set; get; }
		public string InterviewTimeSlot { set; get; }
		public float GPANonWeighted { set; get; }
		public List<CandidateGuest> Guests { set { _guests = value; } get { return _guests ?? (_guests = new List<CandidateGuest>()); } }


		public Candidate() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "ApplicationSoid": return ApplicationSoid;
				case "Year": return Year;
				case "Rank": return Rank;
				case "GPA": return GPA;
				case "FirstName": return FirstName;
				case "LastName": return LastName;
				case "FullName": return FullName;
				case "AddrStreet": return AddrStreet;
				case "AddrCity": return AddrCity;
				case "AddrZipCode": return AddrZipCode;
				case "PhoneNumber": return PhoneNumber;
				case "EmailAddress": return EmailAddress;
				case "InterviewSoid": return InterviewSoid;
				case "Distance": return Distance;
				case "TravelCost": return TravelCost;
				case "Tolls": return Tolls;
				case "Hotel": return Hotel;
				case "Payment": return Payment;
				case "Meal": return Meal;
				case "Notes": return Notes;
				case "Slot": return Slot;
				case "InterviewerNames": return InterviewerNames;
				case "InterviewTime": return InterviewTime;
				case "InterviewTimestamp": return InterviewTimestamp;
				case "ApprovedOn": return ApprovedOn;
				case "ApprovedDate": return ApprovedDate;
				case "AlternateOn": return AlternateOn;
				case "AlternateDate": return AlternateDate;
				case "RejectedOn": return RejectedOn;
				case "RejectedDate": return RejectedDate;
				case "MemberSoid": return MemberSoid;
				case "Status": return Status;
				case "Decision": return Decision;
				case "Present": return Present;
				case "GPAWeighted": return GPAWeighted;
				case "InterviewTimeSlot": return InterviewTimeSlot;
				case "GPANonWeighted": return GPANonWeighted;
				case "Guests": return Guests;

			}
			return base.GetValue(fieldName);
		}

		public override CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string fieldName, string data)
		{
			var updateResult = base.Update(userName, userSoid, fieldName, data);
			if (!updateResult.Changed)
			{
				_userName = userName;
				_userSoid = userSoid;
				_fieldName = fieldName;
				_data = data;
				_display = data;
				var value = GetValue(_fieldName);
				_value = value == null ? null : value.ToString();
				TransformData();
				switch (fieldName)
				{
					case "ApplicationSoid": _changed = ApplicationSoid != _data; ApplicationSoid = _data; break;
					case "Year": int iYear = 0; if (int.TryParse(_data, out iYear)) { _changed = Year != iYear; Year = iYear; }; break;
					case "Rank": int iRank = 0; if (int.TryParse(_data, out iRank)) { _changed = Rank != iRank; Rank = iRank; }; break;
					case "GPA": float fGPA = 0f; if (float.TryParse(_data, out fGPA)) { _changed = GPA != fGPA; GPA = fGPA; }; break;
					case "FirstName": _changed = FirstName != _data; FirstName = _data; break;
					case "LastName": _changed = LastName != _data; LastName = _data; break;
					case "FullName": _changed = FullName != _data; FullName = _data; break;
					case "AddrStreet": _changed = AddrStreet != _data; AddrStreet = _data; break;
					case "AddrCity": _changed = AddrCity != _data; AddrCity = _data; break;
					case "AddrZipCode": _changed = AddrZipCode != _data; AddrZipCode = _data; break;
					case "PhoneNumber": _changed = PhoneNumber != _data; PhoneNumber = _data; break;
					case "EmailAddress": _changed = EmailAddress != _data; EmailAddress = _data; break;
					case "InterviewSoid": _changed = InterviewSoid != _data; InterviewSoid = _data; break;
					case "Distance": float fDistance = 0f; if (float.TryParse(_data, out fDistance)) { _changed = Distance != fDistance; Distance = fDistance; }; break;
					case "TravelCost": float fTravelCost = 0f; if (float.TryParse(_data, out fTravelCost)) { _changed = TravelCost != fTravelCost; TravelCost = fTravelCost; }; break;
					case "Tolls": float fTolls = 0f; if (float.TryParse(_data, out fTolls)) { _changed = Tolls != fTolls; Tolls = fTolls; }; break;
					case "Hotel": float fHotel = 0f; if (float.TryParse(_data, out fHotel)) { _changed = Hotel != fHotel; Hotel = fHotel; }; break;
					case "Payment": float fPayment = 0f; if (float.TryParse(_data, out fPayment)) { _changed = Payment != fPayment; Payment = fPayment; }; break;
					case "Meal": _changed = Meal != _data; Meal = _data; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;
					case "Slot": int iSlot = 0; if (int.TryParse(_data, out iSlot)) { _changed = Slot != iSlot; Slot = iSlot; }; break;
					case "InterviewerNames": _changed = InterviewerNames != _data; InterviewerNames = _data; break;
					case "InterviewTime": DateTime dateInterviewTime = new DateTime(); if (DateTime.TryParse(_data, out dateInterviewTime)) { _changed = InterviewTime != dateInterviewTime; InterviewTime = dateInterviewTime; }; break;
					case "InterviewTimestamp": _changed = InterviewTimestamp != _data; InterviewTimestamp = _data; break;
					case "ApprovedOn": DateTime dateApprovedOn = new DateTime(); if (DateTime.TryParse(_data, out dateApprovedOn)) { _changed = ApprovedOn != dateApprovedOn; ApprovedOn = dateApprovedOn; }; break;
					case "ApprovedDate": _changed = ApprovedDate != _data; ApprovedDate = _data; break;
					case "AlternateOn": DateTime dateAlternateOn = new DateTime(); if (DateTime.TryParse(_data, out dateAlternateOn)) { _changed = AlternateOn != dateAlternateOn; AlternateOn = dateAlternateOn; }; break;
					case "AlternateDate": _changed = AlternateDate != _data; AlternateDate = _data; break;
					case "RejectedOn": DateTime dateRejectedOn = new DateTime(); if (DateTime.TryParse(_data, out dateRejectedOn)) { _changed = RejectedOn != dateRejectedOn; RejectedOn = dateRejectedOn; }; break;
					case "RejectedDate": _changed = RejectedDate != _data; RejectedDate = _data; break;
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "Status": _changed = Status != _data; Status = _data; break;
					case "Decision": _changed = Decision != _data; Decision = _data; break;
					case "Present": bool bPresent = false; if (bool.TryParse(_data, out bPresent)) {  _changed = Present != bPresent; Present = bPresent; }; break;
					case "GPAWeighted": float fGPAWeighted = 0f; if (float.TryParse(_data, out fGPAWeighted)) { _changed = GPAWeighted != fGPAWeighted; GPAWeighted = fGPAWeighted; }; break;
					case "InterviewTimeSlot": _changed = InterviewTimeSlot != _data; InterviewTimeSlot = _data; break;
					case "GPANonWeighted": float fGPANonWeighted = 0f; if (float.TryParse(_data, out fGPANonWeighted)) { _changed = GPANonWeighted != fGPANonWeighted; GPANonWeighted = fGPANonWeighted; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 20;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("ApplicationSoid ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationSoid);
			sb.AppendLine("Year ".PadRight(fieldNameMaxWidth, '.') + " " + Year.ToString());
			sb.AppendLine("Rank ".PadRight(fieldNameMaxWidth, '.') + " " + Rank.ToString());
			sb.AppendLine("GPA ".PadRight(fieldNameMaxWidth, '.') + " " + GPA.ToString());
			sb.AppendLine("FirstName ".PadRight(fieldNameMaxWidth, '.') + " " + FirstName);
			sb.AppendLine("LastName ".PadRight(fieldNameMaxWidth, '.') + " " + LastName);
			sb.AppendLine("FullName ".PadRight(fieldNameMaxWidth, '.') + " " + FullName);
			sb.AppendLine("AddrStreet ".PadRight(fieldNameMaxWidth, '.') + " " + AddrStreet);
			sb.AppendLine("AddrCity ".PadRight(fieldNameMaxWidth, '.') + " " + AddrCity);
			sb.AppendLine("AddrZipCode ".PadRight(fieldNameMaxWidth, '.') + " " + AddrZipCode);
			sb.AppendLine("PhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneNumber);
			sb.AppendLine("EmailAddress ".PadRight(fieldNameMaxWidth, '.') + " " + EmailAddress);
			sb.AppendLine("InterviewSoid ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewSoid);
			sb.AppendLine("Distance ".PadRight(fieldNameMaxWidth, '.') + " " + Distance.ToString());
			sb.AppendLine("TravelCost ".PadRight(fieldNameMaxWidth, '.') + " " + TravelCost.ToString());
			sb.AppendLine("Tolls ".PadRight(fieldNameMaxWidth, '.') + " " + Tolls.ToString());
			sb.AppendLine("Hotel ".PadRight(fieldNameMaxWidth, '.') + " " + Hotel.ToString());
			sb.AppendLine("Payment ".PadRight(fieldNameMaxWidth, '.') + " " + Payment.ToString());
			sb.AppendLine("Meal ".PadRight(fieldNameMaxWidth, '.') + " " + Meal);
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("Slot ".PadRight(fieldNameMaxWidth, '.') + " " + Slot.ToString());
			sb.AppendLine("InterviewerNames ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewerNames);
			sb.AppendLine("InterviewTime ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewTime.ToString());
			sb.AppendLine("InterviewTimestamp ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewTimestamp);
			sb.AppendLine("ApprovedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ApprovedOn.ToString());
			sb.AppendLine("ApprovedDate ".PadRight(fieldNameMaxWidth, '.') + " " + ApprovedDate);
			sb.AppendLine("AlternateOn ".PadRight(fieldNameMaxWidth, '.') + " " + AlternateOn.ToString());
			sb.AppendLine("AlternateDate ".PadRight(fieldNameMaxWidth, '.') + " " + AlternateDate);
			sb.AppendLine("RejectedOn ".PadRight(fieldNameMaxWidth, '.') + " " + RejectedOn.ToString());
			sb.AppendLine("RejectedDate ".PadRight(fieldNameMaxWidth, '.') + " " + RejectedDate);
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("Status ".PadRight(fieldNameMaxWidth, '.') + " " + Status);
			sb.AppendLine("Decision ".PadRight(fieldNameMaxWidth, '.') + " " + Decision);
			sb.AppendLine("Present ".PadRight(fieldNameMaxWidth, '.') + " " + Present.ToString());
			sb.AppendLine("GPAWeighted ".PadRight(fieldNameMaxWidth, '.') + " " + GPAWeighted.ToString());
			sb.AppendLine("InterviewTimeSlot ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewTimeSlot);
			sb.AppendLine("GPANonWeighted ".PadRight(fieldNameMaxWidth, '.') + " " + GPANonWeighted.ToString());
			sb.AppendLine("Guests ".PadRight(fieldNameMaxWidth, '.') + " " + Guests.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">ApplicationSoid [" + ApplicationSoid + "]< ");
			sb.Append(">Year [" + Year.ToString() + "]< ");
			sb.Append(">Rank [" + Rank.ToString() + "]< ");
			sb.Append(">GPA [" + GPA.ToString() + "]< ");
			sb.Append(">FirstName [" + FirstName + "]< ");
			sb.Append(">LastName [" + LastName + "]< ");
			sb.Append(">FullName [" + FullName + "]< ");
			sb.Append(">AddrStreet [" + AddrStreet + "]< ");
			sb.Append(">AddrCity [" + AddrCity + "]< ");
			sb.Append(">AddrZipCode [" + AddrZipCode + "]< ");
			sb.Append(">PhoneNumber [" + PhoneNumber + "]< ");
			sb.Append(">EmailAddress [" + EmailAddress + "]< ");
			sb.Append(">InterviewSoid [" + InterviewSoid + "]< ");
			sb.Append(">Distance [" + Distance.ToString() + "]< ");
			sb.Append(">TravelCost [" + TravelCost.ToString() + "]< ");
			sb.Append(">Tolls [" + Tolls.ToString() + "]< ");
			sb.Append(">Hotel [" + Hotel.ToString() + "]< ");
			sb.Append(">Payment [" + Payment.ToString() + "]< ");
			sb.Append(">Meal [" + Meal + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">Slot [" + Slot.ToString() + "]< ");
			sb.Append(">InterviewerNames [" + InterviewerNames + "]< ");
			sb.Append(">InterviewTime [" + InterviewTime.ToString() + "]< ");
			sb.Append(">InterviewTimestamp [" + InterviewTimestamp + "]< ");
			sb.Append(">ApprovedOn [" + ApprovedOn.ToString() + "]< ");
			sb.Append(">ApprovedDate [" + ApprovedDate + "]< ");
			sb.Append(">AlternateOn [" + AlternateOn.ToString() + "]< ");
			sb.Append(">AlternateDate [" + AlternateDate + "]< ");
			sb.Append(">RejectedOn [" + RejectedOn.ToString() + "]< ");
			sb.Append(">RejectedDate [" + RejectedDate + "]< ");
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">Status [" + Status + "]< ");
			sb.Append(">Decision [" + Decision + "]< ");
			sb.Append(">Present [" + Present.ToString() + "]< ");
			sb.Append(">GPAWeighted [" + GPAWeighted.ToString() + "]< ");
			sb.Append(">InterviewTimeSlot [" + InterviewTimeSlot + "]< ");
			sb.Append(">GPANonWeighted [" + GPANonWeighted.ToString() + "]< ");
			sb.Append(">Guests [" + Guests.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
