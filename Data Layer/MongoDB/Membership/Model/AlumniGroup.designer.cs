using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership.Model
{
	[BsonIgnoreExtraElements]
	public partial class AlumniGroup : BaseDocument
	{
		#region Variables
		private List<AlumniGroupMember> _Members;

		#endregion

		#region Properties
		public int Year { set; get; }
		public int Order { set; get; }
		public string GroupName { set; get; }
		public int CheckCount { set; get; }
		public float CheckAmount { set; get; }
		public List<AlumniGroupMember> Members { set { _Members = value; } get { return _Members ?? (_Members = new List<AlumniGroupMember>()); } }

		#endregion

		public AlumniGroup()
			: base()
		{
		}

		public AlumniGroup(CommonLayer.Data.Model.Membership.AlumniGroup alumniGroup, string userSoid, string userName) : base(alumniGroup)
		{
			if (alumniGroup == null)
				return;
			if (alumniGroup.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(alumniGroup.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Year = alumniGroup.Year;
			Order = alumniGroup.Order;
			GroupName = alumniGroup.GroupName;
			CheckCount = alumniGroup.CheckCount;
			CheckAmount = alumniGroup.CheckAmount;
			foreach (var alumniGroupMember in alumniGroup.Members)
				Members.Add(new AlumniGroupMember(alumniGroupMember, userSoid, userName));

		}

		public CommonLayer.Data.Model.Membership.AlumniGroup ToModel()
		{
			var alumniGroup = new CommonLayer.Data.Model.Membership.AlumniGroup();
			alumniGroup.Soid = Id.ToString();
			foreach (var update in Updates)
				alumniGroup.Updates.Add(update.ToModel());
			alumniGroup.CreatedAt = CreatedAt;
			alumniGroup.CreatedBy = CreatedBy;
			alumniGroup.CreatedID = CreatedID;
			alumniGroup.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				alumniGroup.Modifications.Add(update.ToModel());
			alumniGroup.Year = Year;
			alumniGroup.Order = Order;
			alumniGroup.GroupName = GroupName;
			alumniGroup.CheckCount = CheckCount;
			alumniGroup.CheckAmount = CheckAmount;
			foreach (var alumniGroupMember in Members)
				alumniGroup.Members.Add(alumniGroupMember.ToModel());

			return alumniGroup;
		}
	}
}
