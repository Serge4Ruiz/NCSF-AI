using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Data;
using OfficeOpenXml;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	public class ExcelWriter : BaseDocument
	{
		protected ExcelPackage _xlPkg;
		protected ExcelWorksheet _ws;
		protected FileInfo _template;
		public static int _year = DateTime.Today.Year;


		public ExcelWriter(params string[] folderNames)
			: base(folderNames)
		{
			_extension = ".xlsx";
		}

		public ExcelWriter(string template, int year, params string[] folderNames) : this(folderNames)
		{
			_template = new FileInfo(Path.Combine(_root + @"\Excel Templates\", template));
		}

		/// <summary>
		/// 
		/// </summary>
		public virtual void CreateDocument()
		{
			FileInfo info = new FileInfo(FileFullName);
			if (info.Exists)
				info.Delete();
			string fileFullName = info.FullName;
			if (info.Extension != _extension)
				fileFullName += _extension;
			_xlPkg = new ExcelPackage(new FileInfo(FileFullName));
			_xlPkg.Workbook.Worksheets.Add("Sheet1");
			_ws = _xlPkg.Workbook.Worksheets[0];
		}

		/// <summary>
		/// 
		/// </summary>
		public void Save()
		{
			_xlPkg.Save();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="row"></param>
		/// <param name="col"></param>
		/// <param name="content"></param>
		public void AddHeaderCell(int row, int col, string content)
		{
			var cell = _ws.Cells[row, col];
			cell.Value = content;
			cell.Style.Font.Bold = true;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="name"></param>
		protected void ActivateWorksheet(string name)
		{
			if (_xlPkg == null)
				return;
			_ws = _xlPkg.Workbook.Worksheets.FirstOrDefault(ws => ws.Name == name);
			if (_ws == null)
				_ws = _xlPkg.Workbook.Worksheets.Add(name);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public int EndRow()
		{
			return _ws.Dimension.End.Row;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public int EndColumn()
		{
			return _ws.Dimension.End.Column;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="appSetting"></param>
		public void CopyToPath(string appSetting)
		{
			string path = Config.Instance.GetAppSetting("appSetting");
			if (path.IsNullOrEmpty())
				return;
			FileInfo report = new FileInfo(FileFullName);
			FileInfo target = new FileInfo(Path.Combine(path, FileName));
			// Changes the FileFullName path
			_folder = target.Directory;
			report.CopyTo(target.FullName, true);
		}

		public string FileWebName
		{
			get
			{
				string path = FileFullName.SubstringFrom(@"\Documents", true);
				if (path.IsNullOrEmpty())
					return FileName;
				return path.Replace(@"\", "/");
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="range"></param>
		protected void CreateBorder(OfficeOpenXml.ExcelRangeBase range)
		{
			var border = range.Style.Border;
			border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
			border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
			border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
			border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
		}
	}
}
