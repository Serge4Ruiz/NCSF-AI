using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	public class ExcelSelectionPackage : ExcelWriter
	{
		public ExcelSelectionPackage()
			: base(_year.ToString(), "Nomination")
		{
			FileName = string.Format("SelectionPackage-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
			_year = DateTime.Today.AddMonths(2).Year;
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			_xlPkg.Workbook.Worksheets.Delete(0);
			_ws = _xlPkg.Workbook.Worksheets.Add("Applicants");
			_ws.Cells[1, 1].Value = "#";
			_ws.Cells[1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
			_ws.Cells[1, 2].Value = "Name / School Name\r\nGPA / College / Major / Career\r\nMasonic Relatives";
			_ws.Cells[1, 3].Value = "Activities / Work";
			_ws.Cells[1, 4].Value = "Family Income\r\n$ / Yr. Available\r\nComments";
			var header = _ws.Cells[1, 1, 1, 4];
			foreach (var cell in header)
			{
				cell.Style.WrapText = true;
				cell.Style.Font.Bold = true;
				cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
				cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(194, 194, 194));
				CreateBorder(cell);
			}
			header.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thick;
			var mgrApplications = new DataAccessLayer.Nomination.ApplicationManager();
			var qry = mgrApplications.GetApplicationList().Where(a => a.CompletedDate != null && a.Year == DateTime.Today.Year).OrderBy(a => a.Rank);
			int rowIndex = 2;
			foreach (var application in qry)
			{
				#region Column 1
				var range = _ws.Cells[rowIndex, 1];
				range.Value = application.Rank;
				range.Style.Font.Bold = true;
				range.Style.Font.Size = 14;
				range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Top;
				range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
				#endregion
				#region Column 2
				range = _ws.Cells[rowIndex, 2];
				range.IsRichText = true;
				range.Style.WrapText = true;
				range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Top;
				var richTextCollection = _ws.Cells[rowIndex, 2].RichText;
				var richText = richTextCollection.Add(string.Format("{0} {1} {2}\r\n", application.NameFirst, application.NameMiddle, application.NameLast).Replace("  ", " "));
				richText.Bold = true;
				richText.Size = 14;
				richText = richTextCollection.Add(application.SchoolName);
				richText.Bold = false;
				richText.Size = 11;
				richText = richTextCollection.Add(string.Format(" ({0})\r\n", application.AddrCity));
				richText.Italic = true;
				richText = richTextCollection.Add(string.Format("{0:0.000}/{1:0.000}\r\n", application.GPANonWeighted, application.GPAWeighted));
				richText.Bold = true;
				richText.Size = 14;
				richText = richTextCollection.Add(application.ApplicationSelf.University + "\r\n");
				richText.Bold = true;
				richText.Size = 11;
				richText.Italic = true;
				richText = richTextCollection.Add(application.ApplicationSelf.Major + "\r\n");
				richText.Bold = false;
				richText = richTextCollection.Add(application.ApplicationSelf.Profession + "\r\n");
				richText = richTextCollection.Add(application.ApplicationSelf.MasonicRelatives);
				#endregion
				#region Column 3
				range = _ws.Cells[rowIndex, 3];
				range.IsRichText = true;
				range.Style.WrapText = true;
				range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Top;
				richTextCollection = _ws.Cells[rowIndex, 3].RichText;
				if (application.ApplicationSelf.StudentBodyOffices != null && application.ApplicationSelf.StudentBodyOffices.Trim().Length > 0)
				{
					richText = richTextCollection.Add("Offices - ");
					richText.Bold = true;
					richText = richTextCollection.Add(application.ApplicationSelf.StudentBodyOffices + "\r\n");
					richText.Bold = false;
				}
				if (application.ApplicationSelf.MusicAndDrama != null && application.ApplicationSelf.MusicAndDrama.Trim().Length > 0)
				{
					richText = richTextCollection.Add("Music - ");
					richText.Bold = true;
					richText = richTextCollection.Add(application.ApplicationSelf.MusicAndDrama + "\r\n");
					richText.Bold = false;
				}
				if (application.ApplicationSelf.Sports != null && application.ApplicationSelf.Sports.Trim().Length > 0)
				{
					richText = richTextCollection.Add("Sports - ");
					richText.Bold = true;
					richText = richTextCollection.Add(application.ApplicationSelf.Sports + "\r\n");
					richText.Bold = false;
				}
				if (application.ApplicationSelf.ChurchActivities != null && application.ApplicationSelf.ChurchActivities.Trim().Length > 0)
				{
					richText = richTextCollection.Add("Church - ");
					richText.Bold = true;
					richText = richTextCollection.Add(application.ApplicationSelf.ChurchActivities + "\r\n");
					richText.Bold = false;
				}
				if (application.ApplicationSelf.Clubs != null && application.ApplicationSelf.Clubs.Trim().Length > 0)
				{
					richText = richTextCollection.Add("Clubs - ");
					richText.Bold = true;
					richText = richTextCollection.Add(application.ApplicationSelf.Clubs + "\r\n");
					richText.Bold = false;
				}
				if (application.ApplicationSelf.Other != null && application.ApplicationSelf.Other.Trim().Length > 0)
				{
					richText = richTextCollection.Add("Other - ");
					richText.Bold = true;
					richText = richTextCollection.Add(application.ApplicationSelf.Other);
					richText.Bold = false;
				}
				#endregion
				#region Column 4
				range = _ws.Cells[rowIndex, 4];
				range.IsRichText = true;
				range.Style.WrapText = true;
				range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Top;
				richTextCollection = _ws.Cells[rowIndex, 4].RichText;
				richText = richTextCollection.Add(string.Format("$ {0:#,##0}\r\n", application.ApplicationParents.FatherAGI + application.ApplicationParents.MotherAGI));
				richText.Bold = true;
				richText.Size = 12;
				richText = richTextCollection.Add(string.Format("$ {0:#,##0} / $ {1:#,##0}\r\n", application.ApplicationParents.FatherAGI, application.ApplicationParents.MotherAGI));
				richText.Bold = false;
				richText.Size = 11;
				richText = richTextCollection.Add("F - " + application.ApplicationParents.FatherProfession + "\r\n");
				richText = richTextCollection.Add("M - " + application.ApplicationParents.MotherProfession + "\r\n");
				richText = richTextCollection.Add(string.Format("{0}, {1} Deps", application.ApplicationParents.ParentMaritalStatus, application.ApplicationDependents.Count));
				#endregion
				rowIndex++;
			}
			var allRange = _ws.Cells[2, 1, rowIndex - 1, 4];
			foreach (var cell in allRange)
				CreateBorder(cell);
			_ws.Column(1).Width = 6.0f;
			_ws.Column(2).Width = 35.0;
			_ws.Column(3).Width = 50.0f;
			_ws.Column(4).Width = 25.0f;
			Save();
		}
	}
}
