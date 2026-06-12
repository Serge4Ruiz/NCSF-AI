using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Data;
using OfficeOpenXml;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Importers
{
	public abstract class ExcelReader
	{
		protected string _root;
		protected string _folderPath;
		protected string _fileName;
		protected ExcelPackage _xlPkg;
		protected ExcelWorksheet _sheet;
		protected int _lastRow = 1;
		protected int _lastColumn = 1;
		protected Dictionary<string, bool> _properties = new Dictionary<string, bool>();

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		/// <param name="folders"></param>
		/// <exception cref="FileNotFoundException"></exception>
		protected ExcelReader(string fileName, params string[] folders)
		{
			_root = Config.Instance.GetAppSetting("DataRoot");
			DirectoryInfo dirInfo = new DirectoryInfo(_root);
			foreach (string folder in folders)
				dirInfo = dirInfo.CreateSubdirectory(folder);
			_folderPath = dirInfo.FullName;
			_fileName = fileName;
			FileInfo workbook = new FileInfo(FileFullName);
			if (!workbook.Exists)
				throw new FileNotFoundException("File Not Found : " + FileFullName, workbook.FullName);
			_xlPkg = new ExcelPackage(workbook);
			_sheet = _xlPkg.Workbook.Worksheets[0];
			FindBounds();
			Console.WriteLine(string.Format("{0} loaded. Sheets are: {1}", workbook.Name, string.Join(", ", GetSheetNames())));
		}
		protected string FileName
		{
			get
			{
				return _fileName;
			}
		}

		protected string FileFullName
		{
			get
			{
				return Path.Combine(_folderPath, _fileName);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		/// <exception cref="FileNotFoundException"></exception>
		protected IEnumerable<string> GetSheetNames()
		{
			if (_xlPkg == null)
				throw new FileNotFoundException("No file selected");
			foreach (var sheet in _xlPkg.Workbook.Worksheets)
			{
				yield return sheet.Name;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		/// <exception cref="FileNotFoundException"></exception>
		/// <exception cref="MissingMemberException"></exception>
		protected string ActivateSheet(string name)
		{
			if (_xlPkg == null)
				throw new FileNotFoundException("No file selected");
			if (_xlPkg.Workbook.Worksheets.Any(s => s.Name == name))
			{
				_sheet = _xlPkg.Workbook.Worksheets[name];
				FindBounds();
			}
			else
				throw new MissingMemberException("Worksheet not found: " + name);
			return _sheet.Name;
		}

		/// <summary>
		/// 
		/// </summary>
		protected void FindBounds()
		{
			if (_sheet.Dimension == null)
			{
				_lastRow = 1;
				_lastColumn = 1;
			}
			_lastRow = _sheet.Dimension.End.Row;
			_lastColumn = _sheet.Dimension.End.Column;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="headers"></param>
		/// <returns></returns>
		protected Dictionary<string, int> GetColumnIndexes(params string[] headers)
		{
			Dictionary<string, int> map = new Dictionary<string, int>();
			for (int col = 1; col <= _lastColumn; col++)
			{
				string header = _sheet.Cells[1, col].Value.ToString();
				if (headers.Contains(header))
				{
					if (map.ContainsKey(header))
						continue;
					map.Add(header, col);
				}
			}
			return map;
		}

		public abstract void ReadDocument();

		/// <summary>
		/// 
		/// </summary>
		/// <param name="count"></param>
		public void ArchiveFile(int count)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(FileFullName);
				DirectoryInfo dirInfo = fileInfo.Directory;
				DirectoryInfo archiveDirInfo = dirInfo.CreateSubdirectory("Archive");
				string archiveFileName = string.Format("{0}_{1:yyyy-MM-dd-HH-mm-ss}_{2}{3}", fileInfo.Name.Replace(fileInfo.Extension, ""), DateTime.UtcNow.ToPST(), count, fileInfo.Extension);
				FileInfo archiveFileInfo = new FileInfo(Path.Combine(archiveDirInfo.FullName, archiveFileName));
				fileInfo.MoveTo(archiveFileInfo.FullName);
			}
			catch { }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		protected string GetString(object obj)
		{
			if (obj == null)
				return string.Empty;
			return obj.ToString();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		protected int GetInt(object obj)
		{
			int i = 0;
			string s = GetString(obj);
			if (s == null)
				return 0;
			if (int.TryParse(s, out i))
				return i;
			return 0;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		protected int? GetIntNullable(object obj)
		{
			if (obj == null)
				return null;
			int i = 0;
			string s = GetString(obj);
			if (s == null)
				return 0;
			if (int.TryParse(s, out i))
				return i;
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		protected long GetLong(object obj)
		{
			long l = 0;
			string s = GetString(obj);
			if (s == null)
				return 0;
			if (long.TryParse(s, out l))
				return l;
			return 0;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		protected float GetFloat(object obj)
		{
			float f = .0f;
			string s = GetString(obj);
			if (s == null)
				return .0f;
			if (float.TryParse(s, out f))
				return f;
			return .0f;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		protected decimal GetDecimal(object obj)
		{
			decimal d = .0m;
			string s = GetString(obj);
			if (s == null)
				return .0m;
			if (decimal.TryParse(s, out d))
				return d;
			return .0m;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		protected decimal? GetDecimalNullable(object obj)
		{
			decimal d = .0m;
			string s = GetString(obj);
			if (s == null)
				return (decimal?)null;
			if (decimal.TryParse(s, out d))
				return d;
			return (decimal?)null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		protected bool GetBool(object obj)
		{
			bool b = false;
			string s = GetString(obj);
			if (s == null)
				return false;
			if (bool.TryParse(s, out b))
				return b;
			return false;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		protected DateTime GetDateTime(object obj)
		{
			DateTime d = new DateTime();
			string s = GetString(obj);
			if (s == null)
				return new DateTime();
			if (DateTime.TryParse(s, out d))
				return d;
			return new DateTime();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		protected DateTime? GetDateTimeNull(object obj)
		{
			DateTime d = new DateTime();
			string s = GetString(obj);
			if (s == null)
				return null;
			if (DateTime.TryParse(s, out d))
				return d;
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		public void Archive()
		{
			FileInfo info = new FileInfo(FileFullName);
			DirectoryInfo dirInfo = info.Directory;
			dirInfo = dirInfo.CreateSubdirectory("Archive");
			string archiveFileFullName = Path.Combine(dirInfo.FullName, info.Name);
			FileInfo archive = new FileInfo(archiveFileFullName);
			if (archive.Exists)
				archive.Delete();
			info.MoveTo(archiveFileFullName);
		}
	}
}
