using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination
{
	public partial class NominationProcessDB
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="schoolName"></param>
		/// <param name="name"></param>
		/// <returns></returns>
		public List<string> SearchNomination(int year, string schoolName, string name)
		{
			var soids = new List<string>();
			var collection = GetCollection();
			var builder = Builders<Model.NominationProcess>.Filter;
			var queries = new List<FilterDefinition<Model.NominationProcess>>();
			if (year > 0)
			{
				queries.Add(builder.Eq("Nomination.Year", year));
			}
			//			if (!schoolName.IsNullOrEmpty())
			if (schoolName != null)
			{
				var regex = new BsonRegularExpression(schoolName, "i");
				queries.Add(builder.Eq("EmailAddress", regex));
			}
			if (name != null)
			{
				var regex = new BsonRegularExpression(name, "i");
				queries.Add(builder.Eq("FacilityName", regex));
			}
			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).ToList();
				foreach (var item in result)
				{
					soids.Add(item.Id.ToString());
				}
			}
			return soids;
		}
	}
}
