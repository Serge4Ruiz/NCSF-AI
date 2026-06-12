using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership
{
	public partial class MemberDB : DocumentList<Model.Member>
	{
		public MemberDB()
			: base(new Model.Member())
		{
		}

		public IEnumerable<CommonLayer.Data.API.Membership.Member> Search(CommonLayer.Data.Filter.Membership.Member filter)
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
			if (!filter.BirthdayDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.BirthdayDate, "i");
					queries.Add(builder.Regex("BirthdayDate", regex));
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
			if (filter.EnteredOn.HasValue)
			{
					queries.Add(builder.Eq("EnteredOn", new BsonDateTime(filter.EnteredOn.Value)));
			}
			if (!filter.EnteredDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.EnteredDate, "i");
					queries.Add(builder.Regex("EnteredDate", regex));
			}
			if (filter.AwardedOn.HasValue)
			{
					queries.Add(builder.Eq("AwardedOn", new BsonDateTime(filter.AwardedOn.Value)));
			}
			if (!filter.AwardedDate.IsNullOrEmpty())
			{
				var regex = new BsonRegularExpression(filter.AwardedDate, "i");
					queries.Add(builder.Regex("AwardedDate", regex));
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
				var result = collection.Find(query).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
				{
					yield return new CommonLayer.Data.API.Membership.Member(item.ToModel());
				}
			}
			else
			{
				var result = collection.Find(_ => true).Skip(filter.PageNumber * filter.PageSize).Limit(filter.PageSize).ToList();
				foreach (var item in result)
					yield return new CommonLayer.Data.API.Membership.Member(item.ToModel());
			}
		}

		public CommonLayer.Data.Model.Membership.Member GetMember(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				var db = new MemberDB();
				var doc = db.GetDocument(oid);
				if (doc == null)
					throw new Exception("Member not found for ID " + soid);
				return doc.ToModel();
			}
			throw new Exception("Invalid Soid");
		}

		public string SaveMember(CommonLayer.Data.Model.Membership.Member value, string userSoid, string userName)
		{
			var member = new Model.Member(value, userSoid, userName);
			var db = new MemberDB();
			value.Soid = member.Id.ToString();
			db.Save(member, value.Soid);
			return member.Id.ToString();
		}
	}
}
