using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination
{
	public partial class SchoolDB
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="name"></param>
		/// <param name="city"></param>
		/// <returns></returns>
		public List<string> SearchSchools(string name, string city)
		{
			var soids = new List<string>();
			var collection = GetCollection();
			var builder = Builders<Model.School>.Filter;
			var queries = new List<FilterDefinition<Model.School>>();
			if (!string.IsNullOrEmpty(name))
			{
				var regex = new BsonRegularExpression(name, "i");
				queries.Add(builder.Eq("Name", regex));
			}
			if (!string.IsNullOrEmpty(city))
			{
				var regex = new BsonRegularExpression(city, "i");
				queries.Add(builder.Eq("Addresses.City", regex));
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
