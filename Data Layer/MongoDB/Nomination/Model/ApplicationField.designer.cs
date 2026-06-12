using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination.Model
{
	[BsonIgnoreExtraElements]
	public partial class ApplicationField : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string Section { set; get; }
		public int Order { set; get; }
		public string Name { set; get; }
		public string DataType { set; get; }
		public int Size { set; get; }
		public int Width { set; get; }
		public bool AllowNull { set; get; }
		public bool Mandatory { set; get; }
		public string Label { set; get; }
		public string InputType { set; get; }
		public string Parameters { set; get; }
		public int ConditionalOn { set; get; }
		public bool Visible { set; get; }
		public bool Admin { set; get; }
		public string Category1 { set; get; }
		public string Category2 { set; get; }
		public string StudentInfo { set; get; }
		public string Validation { set; get; }
		public string Instructions { set; get; }

		#endregion

		public ApplicationField()
			: base()
		{
		}

		public ApplicationField(CommonLayer.Data.Model.Nomination.ApplicationField applicationField, string userSoid, string userName) : base(applicationField)
		{
			if (applicationField == null)
				return;
			if (applicationField.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(applicationField.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Section = applicationField.Section;
			Order = applicationField.Order;
			Name = applicationField.Name;
			DataType = applicationField.DataType;
			Size = applicationField.Size;
			Width = applicationField.Width;
			AllowNull = applicationField.AllowNull;
			Mandatory = applicationField.Mandatory;
			Label = applicationField.Label;
			InputType = applicationField.InputType;
			Parameters = applicationField.Parameters;
			ConditionalOn = applicationField.ConditionalOn;
			Visible = applicationField.Visible;
			Admin = applicationField.Admin;
			Category1 = applicationField.Category1;
			Category2 = applicationField.Category2;
			StudentInfo = applicationField.StudentInfo;
			Validation = applicationField.Validation;
			Instructions = applicationField.Instructions;

		}

		public CommonLayer.Data.Model.Nomination.ApplicationField ToModel()
		{
			var applicationField = new CommonLayer.Data.Model.Nomination.ApplicationField();
			applicationField.Soid = Id.ToString();
			foreach (var update in Updates)
				applicationField.Updates.Add(update.ToModel());
			applicationField.CreatedAt = CreatedAt;
			applicationField.CreatedBy = CreatedBy;
			applicationField.CreatedID = CreatedID;
			applicationField.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				applicationField.Modifications.Add(update.ToModel());
			applicationField.Section = Section;
			applicationField.Order = Order;
			applicationField.Name = Name;
			applicationField.DataType = DataType;
			applicationField.Size = Size;
			applicationField.Width = Width;
			applicationField.AllowNull = AllowNull;
			applicationField.Mandatory = Mandatory;
			applicationField.Label = Label;
			applicationField.InputType = InputType;
			applicationField.Parameters = Parameters;
			applicationField.ConditionalOn = ConditionalOn;
			applicationField.Visible = Visible;
			applicationField.Admin = Admin;
			applicationField.Category1 = Category1;
			applicationField.Category2 = Category2;
			applicationField.StudentInfo = StudentInfo;
			applicationField.Validation = Validation;
			applicationField.Instructions = Instructions;

			return applicationField;
		}
	}
}
