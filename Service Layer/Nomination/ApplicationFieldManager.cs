using NCSF.Portal.CommonLayer.Core.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Nomination
{
	public partial class ApplicationFieldManager
	{
		/// <summary>
		/// 
		/// </summary>
		public void AdjustApplicationForm()
		{
			foreach (var field in GetApplicationFieldList())
			{
				if (field.InputType.IsNullOrEmpty())
					field.InputType = "textbox";
				if (field.InputType == "textbox" && field.Validation.IsNullOrEmpty())
					field.Width = 400;
				//field.Mandatory = !field.AllowNull;
				SaveApplicationField(field);
			}
		}
	}
}
