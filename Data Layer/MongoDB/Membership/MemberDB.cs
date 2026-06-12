using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership
{
	public partial class MemberDB
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberShort> GetExpertise()
		{
			var collection = GetCollection();
			var builder = Builders<Model.Member>.Filter;
			var queries = new List<FilterDefinition<Model.Member>>
			{
				builder.Exists("Expertise", true),
				builder.Ne<string>("Expertise", null),
				builder.Ne("Expertise", ""),
				builder.Not(builder.Regex("Type", new BsonRegularExpression("Inactive", "i")))
			};
			var query = builder.And(queries);
			var projection = Builders<Model.Member>.Projection.Include("Soid")
															  .Include("NameFull")
															  .Include("Expertise");
			var result = collection.Find(query)
								   .Project<Model.Member>(projection)
								   .ToList();

			foreach (var item in result.OrderBy(x => x.Expertise))
			{
				yield return new CommonLayer.Data.API.Membership.MemberShort(item.ToModel());
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberShort> GetMemberShortList()
		{
			var collection = GetCollection();
			var builder = Builders<Model.Member>.Filter;
			var queries = new List<FilterDefinition<Model.Member>>
			{
				builder.Eq("IsStudent", false)
			};
			var query = builder.And(queries);
			var projection = Builders<Model.Member>.Projection.Include("Soid")
															  .Include("NameFirst")
															  .Include("NameMiddle")
															  .Include("NameLast")
															  .Include("NameFull")
															  .Include("Expertise")
															  .Include("IsAdvisor")
															  .Include("IsTrustee")
															  .Include("IsStaff");
			var result = collection.Find(query)
								   .Project<Model.Member>(projection)
								   .ToList();

			foreach (var item in result.OrderBy(x => x.NameLast))
			{
				yield return new CommonLayer.Data.API.Membership.MemberShort(item.ToModel());
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberYearChange> GetYearChangeMembers()
		{
			var collection = GetCollection();
			var builder = Builders<Model.Member>.Filter;
			var queries = new List<FilterDefinition<Model.Member>>();
			queries.Add(builder.Eq("IsStudent", true));
			queries.Add(builder.Eq("IsCandidate", true));
			var query = builder.Or(queries);
			var projection = Builders<Model.Member>.Projection.Include("Soid")
															  .Include("IsCandidate")
															  .Include("NameFull")
															  .Include("Type")
															  .Include("YearInCollege")
															  .Include("YearChangedOn")
															  .Include("Leaves");
			var result = collection.Find(query).Project<Model.Member>(projection).ToList();
			foreach (var item in result)
				yield return new CommonLayer.Data.API.Membership.MemberYearChange(item.ToModel());
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="filter"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberSummary> SearchSummary(CommonLayer.Data.Filter.Membership.Member filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Member>.Filter;
			var queries = new List<FilterDefinition<Model.Member>>();
			if (!filter.UserSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.UserSoid, "i");
				queries.Add(builder.Regex("UserSoid", regex));
			}
			if (!filter.AdvisorSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AdvisorSoid, "i");
				queries.Add(builder.Regex("AdvisorSoid", regex));
			}
			if (!filter.AdvisorName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AdvisorName, "i");
				queries.Add(builder.Regex("AdvisorName", regex));
			}
			if (!filter.AdvisorPhoneNumber.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AdvisorPhoneNumber, "i");
				queries.Add(builder.Regex("AdvisorPhoneNumber", regex));
			}
			if (!filter.AdvisorEmailAddress.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AdvisorEmailAddress, "i");
				queries.Add(builder.Regex("AdvisorEmailAddress", regex));
			}
			if (!filter.SchoolSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SchoolSoid, "i");
				queries.Add(builder.Regex("SchoolSoid", regex));
			}
			if (!filter.SchoolName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SchoolName, "i");
				queries.Add(builder.Regex("SchoolName", regex));
			}
			if (filter.Reference.HasValue)
			{
				queries.Add(builder.Eq("Reference", filter.Reference.Value));
			}
			if (!filter.Type.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Type, "i");
				queries.Add(builder.Regex("Type", regex));
			}
			if (!filter.NameFirst.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NameFirst, "i");
				queries.Add(builder.Regex("NameFirst", regex));
			}
			if (!filter.NameMiddle.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NameMiddle, "i");
				queries.Add(builder.Regex("NameMiddle", regex));
			}
			if (!filter.NameLast.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NameLast, "i");
				queries.Add(builder.Regex("NameLast", regex));
			}
			if (!filter.NameFull.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.NameFull, "i");
				queries.Add(builder.Regex("NameFull", regex));
			}
			if (filter.BornOn.HasValue)
			{
				queries.Add(builder.Eq("BornOn", new BsonDateTime(filter.BornOn.Value)));
			}
			if (!filter.BirthPlace.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.BirthPlace, "i");
				queries.Add(builder.Regex("BirthPlace", regex));
			}
			if (!filter.Citizenship.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Citizenship, "i");
				queries.Add(builder.Regex("Citizenship", regex));
			}
			if (!filter.MaritalStatus.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.MaritalStatus, "i");
				queries.Add(builder.Regex("MaritalStatus", regex));
			}
			if (!filter.SpouseName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SpouseName, "i");
				queries.Add(builder.Regex("SpouseName", regex));
			}
			if (!filter.BanquetAreaSoid.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.BanquetAreaSoid, "i");
				queries.Add(builder.Regex("BanquetAreaSoid", regex));
			}
			if (!filter.BanquetAreaName.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.BanquetAreaName, "i");
				queries.Add(builder.Regex("BanquetAreaName", regex));
			}
			if (!filter.Foundation.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Foundation, "i");
				queries.Add(builder.Regex("Foundation", regex));
			}
			if (!filter.University.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.University, "i");
				queries.Add(builder.Regex("University", regex));
			}
			if (!filter.Major.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Major, "i");
				queries.Add(builder.Regex("Major", regex));
			}
			if (!filter.EnteredDate.IsNullOrEmpty())
			{
				queries.Add(builder.Eq("EnteredDate", filter.EnteredDate));
			}
			if (!filter.AwardedDate.IsNullOrEmpty())
			{
				queries.Add(builder.Eq("AwardedDate", filter.AwardedDate));
			}
			if (!filter.SchoolStatus.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.SchoolStatus, "i");
				queries.Add(builder.Regex("SchoolStatus", regex));
			}
			if (!filter.Occupation.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Occupation, "i");
				queries.Add(builder.Regex("Occupation", regex));
			}
			if (!filter.Expertise.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Expertise, "i");
				queries.Add(builder.Regex("Expertise", regex));
			}
			if (!filter.Company.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Company, "i");
				queries.Add(builder.Regex("Company", regex));
			}
			if (!filter.HighSchool.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.HighSchool, "i");
				queries.Add(builder.Regex("HighSchool", regex));
			}
			if (!filter.YearInCollege.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.YearInCollege, "i");
				queries.Add(builder.Regex("YearInCollege", regex));
			}
			if (filter.UnderAchiever.HasValue)
			{
				queries.Add(builder.Eq("UnderAchiever", filter.UnderAchiever.Value));
			}
			if (filter.IsCandidate.HasValue)
			{
				queries.Add(builder.Eq("IsCandidate", filter.IsCandidate.Value));
			}
			if (filter.IsStudent.HasValue)
			{
				queries.Add(builder.Eq("IsStudent", filter.IsStudent.Value));
			}
			if (filter.IsGraduated.HasValue)
			{
				queries.Add(builder.Eq("IsGraduated", filter.IsGraduated.Value));
			}
			if (filter.IsAdvisor.HasValue)
			{
				queries.Add(builder.Eq("IsAdvisor", filter.IsAdvisor.Value));
			}
			if (filter.IsTrustee.HasValue)
			{
				queries.Add(builder.Eq("IsTrustee", filter.IsTrustee.Value));
			}
			if (filter.IsDonor.HasValue)
			{
				queries.Add(builder.Eq("IsDonor", filter.IsDonor.Value));
			}
			if (filter.IsStaff.HasValue)
			{
				queries.Add(builder.Eq("IsStaff", filter.IsStaff.Value));
			}
			if (filter.IsInactive.HasValue)
			{
				queries.Add(builder.Eq("IsInactive", filter.IsInactive.Value));
			}
			if (!filter.Source.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.Source, "i");
				queries.Add(builder.Regex("Source", regex));
			}
			if (filter.YearChangedOn.HasValue)
			{
				queries.Add(builder.Eq("YearChangedOn", new BsonDateTime(filter.YearChangedOn.Value)));
			}
			if (filter.FolderReference.HasValue)
			{
				queries.Add(builder.Eq("FolderReference", filter.FolderReference.Value));
			}
			if (filter.SelectedPicture.HasValue)
			{
				queries.Add(builder.Eq("SelectedPicture", filter.SelectedPicture.Value));
			}

			if (queries.Any())
			{
				var query = builder.And(queries);
				var projection = Builders<Model.Member>.Projection.Include("Soid")
																	.Include("Soid")
																	.Include("NameFull")
																	.Include("NameFirst")
																	.Include("NameLast")
																	.Include("Type")
																	.Include("AdvisorSoid")
																	.Include("AdvisorName")
																	.Include("Foundation")
																	.Include("BanquetAreaName")
																	.Include("BanquetAreaSoid")
																	.Include("University")
																	.Include("YearInCollege");

				var result = collection.Find(query).Project<Model.Member>(projection).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Membership.MemberSummary(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Membership.MemberSummary(item.ToModel());
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="filter"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberReportItem> Filter(Dictionary<string, string> filter)
		{
			var collection = GetCollection();
			var builder = Builders<Model.Member>.Filter;
			var queries = new List<FilterDefinition<Model.Member>>();
			var queriesType = new List<FilterDefinition<Model.Member>>();
			var queriesYinC = new List<FilterDefinition<Model.Member>>();
			foreach (string fieldName in filter.Keys)
			{
				switch (fieldName)
				{
					case "NameFirst":
					case "NameMiddle":
					case "NameLast":
					case "NameFull":
					case "BornOn":
					case "BirthPlace":
					case "University":
					case "Major":
					case "Occupation":
					case "Expertise":
					case "Company":
					case "HighSchool":
						var regex = new BsonRegularExpression(filter[fieldName], "i");
						queries.Add(builder.Regex(fieldName, regex));
						break;
					case "BanquetAreaName":
					case "Foundation":
					case "AdvisorSoid":
						queries.Add(builder.Regex(fieldName, filter[fieldName]));
						break;
					case "IsCandidate":
					case "IsStudent":
					case "IsGraduated":
					case "IsAdvisor":
					case "IsTrustee":
					case "IsDonor":
					case "IsStaff":
					case "IsInactive":
						queriesType.Add(builder.Eq(fieldName, true));
						break;
					case "IsFreshman":
					case "IsSophomore":
					case "IsJunior":
					case "IsSenior":
						queriesYinC.Add(builder.Regex("YearInCollege", fieldName.Substring(2)));
						break;
					case "Is5thYear":
						queriesYinC.Add(builder.Regex("YearInCollege", "5th Year"));
						break;
					case "IsGraduate1":
					case "IsGraduate2":
						queriesYinC.Add(builder.Regex("YearInCollege", $"Graduate {fieldName.DigitsOnly()}"));
						break;
				}
			}
			if (queriesType.Any())
				queries.Add(builder.Or(queriesType));
			if (queriesYinC.Any())
				queries.Add(builder.Or(queriesYinC));
			if (queries.Any())
			{
				var query = builder.And(queries);
				var result = collection.Find(query).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Membership.MemberReportItem(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Membership.MemberReportItem(item.ToModel());
			}
		}
	}
}
