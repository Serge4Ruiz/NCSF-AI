using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class ApplicationField : Model
	{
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


		public ApplicationField() { }

		public ApplicationField(Data.Model.Nomination.ApplicationField applicationField)
		{
			Soid = applicationField.Soid;
			CreatedOn = applicationField.CreatedOn;
			CreatedBy = applicationField.CreatedBy;
			CreatedID = applicationField.CreatedID;
			CreatedAt = applicationField.CreatedAt;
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
	}
}
