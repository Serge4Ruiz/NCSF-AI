using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.NominationProcess
{
	public partial class Candidate : Model, IModel
	{
		public const string FIELD_APPROVEDON = "ApprovedOn";
		public const string FIELD_ALTERNATEON = "AlternateOn";
		public const string FIELD_REJECTEDON = "RejectedOn";
		public const string FIELD_STATUS = "Status";
		public const string FIELD_SLOT = "Slot";
		public const string FIELD_INTERVIEWERNAMES = "InterviewerNames";
		public const string FIELD_INTERVIEWTIME = "InterviewTime";
		public const string FIELD_DISTANCE = "Distance";
		public const string FIELD_TRAVELCOST = "TravelCost";
		public const string FIELD_TOLLS = "Tolls";
		public const string FIELD_HOTEL = "Hotel";
		public const string FIELD_PAYMENT = "Payment";
		public const string FIELD_MEAL = "Meal";
		public const string FIELD_GUESTS = "Guests";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_PRESENT = "Present";
		public const string FIELD_DECISION = "Decision";


		public enum Fields
		{
			ApprovedOn,
			AlternateOn,
			RejectedOn,
			Status,
			Slot,
			InterviewerNames,
			InterviewTime,
			Distance,
			TravelCost,
			Tolls,
			Hotel,
			Payment,
			Meal,
			Guests,
			Notes,
			Present,
			Decision,

		}

		private List<CandidateGuest> _guests;


		public string ApprovedOn { set; get; }
		public string AlternateOn { set; get; }
		public string RejectedOn { set; get; }
		public string Status { set; get; }
		public int Slot { set; get; }
		public string InterviewerNames { set; get; }
		public string InterviewTime { set; get; }
		public float Distance { set; get; }
		public float TravelCost { set; get; }
		public float Tolls { set; get; }
		public float Hotel { set; get; }
		public float Payment { set; get; }
		public string Meal { set; get; }
		public List<CandidateGuest> Guests { set { _guests = value; } get { return _guests ?? (_guests = new List<CandidateGuest>()); } }
		public string Notes { set; get; }
		public bool Present { set; get; }
		public string Decision { set; get; }


		public Candidate() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "ApprovedOn": return ApprovedOn;
				case "AlternateOn": return AlternateOn;
				case "RejectedOn": return RejectedOn;
				case "Status": return Status;
				case "Slot": return Slot;
				case "InterviewerNames": return InterviewerNames;
				case "InterviewTime": return InterviewTime;
				case "Distance": return Distance;
				case "TravelCost": return TravelCost;
				case "Tolls": return Tolls;
				case "Hotel": return Hotel;
				case "Payment": return Payment;
				case "Meal": return Meal;
				case "Guests": return Guests;
				case "Notes": return Notes;
				case "Present": return Present;
				case "Decision": return Decision;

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
					case "ApprovedOn": _changed = ApprovedOn != _data; ApprovedOn = _data; break;
					case "AlternateOn": _changed = AlternateOn != _data; AlternateOn = _data; break;
					case "RejectedOn": _changed = RejectedOn != _data; RejectedOn = _data; break;
					case "Status": _changed = Status != _data; Status = _data; break;
					case "Slot": int iSlot = 0; if (int.TryParse(_data, out iSlot)) { _changed = Slot != iSlot; Slot = iSlot; }; break;
					case "InterviewerNames": _changed = InterviewerNames != _data; InterviewerNames = _data; break;
					case "InterviewTime": _changed = InterviewTime != _data; InterviewTime = _data; break;
					case "Distance": float fDistance = 0f; if (float.TryParse(_data, out fDistance)) { _changed = Distance != fDistance; Distance = fDistance; }; break;
					case "TravelCost": float fTravelCost = 0f; if (float.TryParse(_data, out fTravelCost)) { _changed = TravelCost != fTravelCost; TravelCost = fTravelCost; }; break;
					case "Tolls": float fTolls = 0f; if (float.TryParse(_data, out fTolls)) { _changed = Tolls != fTolls; Tolls = fTolls; }; break;
					case "Hotel": float fHotel = 0f; if (float.TryParse(_data, out fHotel)) { _changed = Hotel != fHotel; Hotel = fHotel; }; break;
					case "Payment": float fPayment = 0f; if (float.TryParse(_data, out fPayment)) { _changed = Payment != fPayment; Payment = fPayment; }; break;
					case "Meal": _changed = Meal != _data; Meal = _data; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;
					case "Present": bool bPresent = false; if (bool.TryParse(_data, out bPresent)) {  _changed = Present != bPresent; Present = bPresent; }; break;
					case "Decision": _changed = Decision != _data; Decision = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 18;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("ApprovedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ApprovedOn);
			sb.AppendLine("AlternateOn ".PadRight(fieldNameMaxWidth, '.') + " " + AlternateOn);
			sb.AppendLine("RejectedOn ".PadRight(fieldNameMaxWidth, '.') + " " + RejectedOn);
			sb.AppendLine("Status ".PadRight(fieldNameMaxWidth, '.') + " " + Status);
			sb.AppendLine("Slot ".PadRight(fieldNameMaxWidth, '.') + " " + Slot.ToString());
			sb.AppendLine("InterviewerNames ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewerNames);
			sb.AppendLine("InterviewTime ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewTime);
			sb.AppendLine("Distance ".PadRight(fieldNameMaxWidth, '.') + " " + Distance.ToString());
			sb.AppendLine("TravelCost ".PadRight(fieldNameMaxWidth, '.') + " " + TravelCost.ToString());
			sb.AppendLine("Tolls ".PadRight(fieldNameMaxWidth, '.') + " " + Tolls.ToString());
			sb.AppendLine("Hotel ".PadRight(fieldNameMaxWidth, '.') + " " + Hotel.ToString());
			sb.AppendLine("Payment ".PadRight(fieldNameMaxWidth, '.') + " " + Payment.ToString());
			sb.AppendLine("Meal ".PadRight(fieldNameMaxWidth, '.') + " " + Meal);
			sb.AppendLine("Guests ".PadRight(fieldNameMaxWidth, '.') + " " + Guests.Count() + " items");
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("Present ".PadRight(fieldNameMaxWidth, '.') + " " + Present.ToString());
			sb.AppendLine("Decision ".PadRight(fieldNameMaxWidth, '.') + " " + Decision);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">ApprovedOn [" + ApprovedOn + "]< ");
			sb.Append(">AlternateOn [" + AlternateOn + "]< ");
			sb.Append(">RejectedOn [" + RejectedOn + "]< ");
			sb.Append(">Status [" + Status + "]< ");
			sb.Append(">Slot [" + Slot.ToString() + "]< ");
			sb.Append(">InterviewerNames [" + InterviewerNames + "]< ");
			sb.Append(">InterviewTime [" + InterviewTime + "]< ");
			sb.Append(">Distance [" + Distance.ToString() + "]< ");
			sb.Append(">TravelCost [" + TravelCost.ToString() + "]< ");
			sb.Append(">Tolls [" + Tolls.ToString() + "]< ");
			sb.Append(">Hotel [" + Hotel.ToString() + "]< ");
			sb.Append(">Payment [" + Payment.ToString() + "]< ");
			sb.Append(">Meal [" + Meal + "]< ");
			sb.Append(">Guests [" + Guests.Count() + " items]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">Present [" + Present.ToString() + "]< ");
			sb.Append(">Decision [" + Decision + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
