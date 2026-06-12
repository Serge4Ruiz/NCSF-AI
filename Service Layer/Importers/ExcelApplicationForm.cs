using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Importers
{
	public class ExcelApplicationForm : ExcelReader
	{
		public ExcelApplicationForm()
			: base("Nomination Requirements.xlsx", null)
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void ReadDocument()
		{
			var mgrApplicationFields = new NCSF.Portal.DataAccessLayer.Nomination.ApplicationFieldManager();
			List<string> sections = new List<string>() { "ApplicationSelf", "ApplicationParent", "ApplicationDependent" };
			int row = 2;
			foreach (string section in sections)
			{
				bool inSection = false;
				do
				{
					row++;
					inSection = Convert.ToString(_sheet.Cells[row, 1].Value) == section;
				}
				while (!inSection);
				row++;
				row++;
				do
				{
					string fieldName = Convert.ToString(_sheet.Cells[row, 3].Value);
					var field = mgrApplicationFields.GetApplicationFieldList().FirstOrDefault(f => f.Section == section && f.Name == fieldName);
					if (field == null)
					{
						field = new CommonLayer.Data.Model.Nomination.ApplicationField();
						field.Name = fieldName;
					}
					field.Section = section;
					field.Order = Convert.ToInt32(_sheet.Cells[row, 2].Value);
					field.DataType = Convert.ToString(_sheet.Cells[row, 4].Value);
					field.Size = Convert.ToInt32(_sheet.Cells[row, 5].Value);
					field.AllowNull = _sheet.Cells[row, 6].Value.ToString() == "yes";
					field.Label = Convert.ToString(_sheet.Cells[row, 7].Value);
					field.Visible = true;
					field.StudentInfo = Convert.ToString(_sheet.Cells[row, 11].Value);
					field.Validation = Convert.ToString(_sheet.Cells[row, 12].Value);
					field.Instructions = Convert.ToString(_sheet.Cells[row, 13].Value);
					mgrApplicationFields.SaveApplicationField(field, null, null);
					row++;
				}
				while (_sheet.Cells[row, 2].Value != null);
			}
		}
	}
}
