using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership
{
	public partial class MemberChangeDB
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberChange> GetMemberChangesForUser(string userSoid)
		{
			var collection = GetCollection();
			var builder = Builders<Model.MemberChange>.Filter;
			var queries = new List<FilterDefinition<Model.MemberChange>>();
			queries.Add(builder.Ne("FieldName", "Picture"));
			queries.Add(builder.Not(builder.ElemMatch("MemberChangeReviewers", Builders<Model.MemberChangeReviewer>.Filter.Eq("MemberSoid", userSoid))));
			var query = builder.And(queries);
			var projection = Builders<Model.MemberChange>.Projection.Include("Soid")
																	.Include("CreatedOn")
																	.Include("MemberName")
																	.Include("MemberSoid")
																	.Include("FieldName")
																	.Include("OldValue")
																	.Include("NewValue");
			var result = collection.Find(query).Project<Model.MemberChange>(projection).ToList();
			foreach (var item in result)
				yield return new CommonLayer.Data.API.Membership.MemberChange(item.ToModel());
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberChangePicture> GetMemberChangePicture(string userSoid)
		{
			var collection = GetCollection();
			var builder = Builders<Model.MemberChange>.Filter;
			var queries = new List<FilterDefinition<Model.MemberChange>>();
			queries.Add(builder.Eq("FieldName", "Picture"));
			queries.Add(builder.Not(builder.ElemMatch("MemberChangeReviewers", Builders<Model.MemberChangeReviewer>.Filter.Eq("MemberSoid", userSoid))));
			var query = builder.And(queries);
			var projection = Builders<Model.MemberChange>.Projection.Include("Soid")
																	.Include("MemberName")
																	.Include("MemberSoid")
																	.Include("NewValue");
			var result = collection.Find(query)
								   .Project<Model.MemberChange>(projection)
								   .ToList();
			foreach (var item in result)
				yield return new CommonLayer.Data.API.Membership.MemberChangePicture(item.ToModel());
		}
	}
}
