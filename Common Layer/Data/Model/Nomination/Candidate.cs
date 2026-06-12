using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class Candidate
	{
		public int Meals(string mealChoice)
		{
			int count = Guests.Count(g => g.Meal == mealChoice);
			if (Meal == mealChoice)
				count++;
			return count;
		}

		public float Total
		{
			get
			{
				return TravelCost + Tolls + Hotel;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		partial void TransformData()
		{
			switch (_fieldName)
			{
				case CommonLayer.Data.Model.Nomination.Candidate.FIELD_DISTANCE:
				case CommonLayer.Data.Model.Nomination.Candidate.FIELD_HOTEL:
				case CommonLayer.Data.Model.Nomination.Candidate.FIELD_PAYMENT:
				case CommonLayer.Data.Model.Nomination.Candidate.FIELD_TOLLS:
				case CommonLayer.Data.Model.Nomination.Candidate.FIELD_TRAVELCOST:
					_display = string.Format("{0:0.00}", float.Parse(_data));
					//var mgrProcesses = new NominationProcessManager();
					//var process = mgrProcesses.GetCurrentProcess();
					//var interview = process.Interview;
					//_candidate.TravelCost = 2 * interview.FuelPrice / interview.MPG * _candidate.Distance + _candidate.Tolls;
					//_candidate.Payment = _candidate.TravelCost + _candidate.Hotel;
					break;
			}
		}
	}
}
