using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Core.Console
{
	public class IO
	{
		/// <summary>
		/// Returns a qualified directory
		/// </summary>
		/// <param name="path">Path to the folder or name of the config file's appSetting key</param>
		/// <param name="fileOrigin">Mechanism by which the folder will be found</param>
		/// <param name="searchPattern">DOS-like search pattern</param>
		/// <param name="searchOption">Depth of the Search</param>
		/// <returns></returns>
		public static IEnumerable<FileInfo> GetFiles(string path = null, FilesOrigins fileOrigin = FilesOrigins.FromInput, string searchPattern = "*.*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
		{
			DirectoryInfo dirInfo = null;
			switch (fileOrigin)
			{
				case FilesOrigins.FromPath:
					dirInfo = new DirectoryInfo(path);
					break;
				case FilesOrigins.FromConfig:
					string docRoot = Config.Instance.GetAppSetting(path);
					if (docRoot.IsNullOrEmpty())
						throw new Exception("The app config key [" + path + "] does not exist.");
					path = docRoot;
					break;
				case FilesOrigins.FromInput:
					if (path.IsNullOrEmpty())
					{
						System.Console.Write("Enter a valid path: ");
						path = System.Console.ReadLine();
					}
					break;
			}
			if (!dirInfo.Exists)
			{
				System.Console.Write("The path does not exist. Do you want to create it? (y/n) ");
				System.ConsoleKey key = System.Console.ReadKey().Key;
				if (key == ConsoleKey.Y)
					dirInfo.Create();
			}
			foreach (FileInfo file in dirInfo.GetFiles(searchPattern, searchOption))
				yield return file;
		}

		/// <summary>
		/// Returns a qualified file
		/// </summary>
		/// <param name="path">Path to the folder where the file is located or name of the config file's appSetting key</param>
		/// <param name="fileName">Name of the file</param>
		/// <param name="fileOrigin">Mechanism by which the containing folder will be found</param>
		/// <param name="forOutput">Indicates whether the file will be used for output or input</param>
		/// <returns>FileInfo of the qualified file full name</returns>
		public static FileInfo GetFile(string path, string fileName, FilesOrigins fileOrigin = FilesOrigins.FromInput, bool forOutput = true)
		{
			FileInfo fileInfo = null;
			switch (fileOrigin)
			{
				case FilesOrigins.FromConfig:
					string docRoot = Config.Instance.GetAppSetting(path);
					if (docRoot.IsNullOrEmpty())
						throw new Exception("The app config key [" + path + "] does not exist.");
					path = docRoot;
					break;
				case FilesOrigins.FromInput:
					if (path.IsNullOrEmpty())
					{
						System.Console.Write("Enter a valid path: ");
						path = System.Console.ReadLine();
					}
					if (fileName.IsNullOrEmpty())
					{
						System.Console.Write("Enter a valid file name: ");
						fileName = System.Console.ReadLine();
					}
					break;
			}
			fileInfo = new FileInfo(Path.Combine(path, fileName));
			if (!fileInfo.Directory.Exists)
			{
				System.Console.Write("The path does not exist. Do you want to create it? (y/n) ");
				System.ConsoleKey key = System.Console.ReadKey().Key;
				if (key == ConsoleKey.Y)
					fileInfo.Directory.Create();
			}
			fileInfo.Refresh();
			if (!forOutput && !fileInfo.Exists)
				throw new Exception("The file [" + fileInfo.FullName + " does not exist.");
			return fileInfo;
		}

		public enum FilesOrigins
		{
			FromPath, // the full path is required
			FromConfig, // there has to be a config file with the provided appSetting key
			FromInput // the user will provide the full path
		}
	}
}
