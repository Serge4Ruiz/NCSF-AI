using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;

namespace NCSF.Portal.CommonLayer.Core.Serialization
{
	public class Backup
	{
		private static int _filesZipped = 0;
		private static string _fileZipping;

		/// <summary>
		/// Compresses the files in the nominated folder, and creates a zip file on disk named as outPathname.
		/// </summary>
		/// <param name="docRoot"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public string CreateSample(string docRoot)
		{
			DirectoryInfo folder = new DirectoryInfo(Path.Combine(docRoot, "Serialization"));
			if (!folder.Exists)
				throw new Exception("Serialization folder not found: " + folder.FullName);
			string folderName = folder.FullName;
			string fileName = string.Format("Serialization {0:yyyyMMdd-HHmm} {1:yyyMMdd-HHmm}.zip", folder.LastWriteTime, DateTime.UtcNow);
			string fileFullName = Path.Combine(folder.Parent.FullName, fileName);

			FileStream fsOut = File.Create(fileFullName);
			ZipOutputStream zipStream = new ZipOutputStream(fsOut);

			zipStream.SetLevel(9); //0-9, 9 being the highest level of compression
								   //zipStream.Password = password;  // optional. Null is the same as not setting. Required if using AES.

			// This setting will strip the leading part of the folder path in the entries, to
			// make the entries relative to the starting folder.
			// To include the full path for each entry up to the drive root, assign folderOffset = 0.
			int folderOffset = folderName.Length + (folderName.EndsWith("\\") ? 0 : 1);

			_filesZipped = 0;
			CompressFolder(folderName, zipStream, folderOffset);

			zipStream.IsStreamOwner = true; // Makes the Close also Close the underlying stream
			zipStream.Close();
			return fileName;
		}

		/// <summary>
		/// Recurses down the folder structure
		/// </summary>
		/// <param name="path"></param>
		/// <param name="zipStream"></param>
		/// <param name="folderOffset"></param>
		private void CompressFolder(string path, ZipOutputStream zipStream, int folderOffset)
		{
			string[] files = Directory.GetFiles(path);

			foreach (string filename in files)
			{
				_filesZipped++;
				_fileZipping = filename;
				FileInfo fi = new FileInfo(filename);
				string entryName = filename.Substring(folderOffset); // Makes the name in zip based on the folder
				entryName = ZipEntry.CleanName(entryName); // Removes drive from name and fixes slash direction
				ZipEntry newEntry = new ZipEntry(entryName);
				newEntry.DateTime = fi.LastWriteTime; // Note the zip format stores 2 second granularity

				// Specifying the AESKeySize triggers AES encryption. Allowable values are 0 (off), 128 or 256.
				// A password on the ZipOutputStream is required if using AES.
				//   newEntry.AESKeySize = 256;

				// To permit the zip to be unpacked by built-in extractor in WinXP and Server2003, WinZip 8, Java, and other older code,
				// you need to do one of the following: Specify UseZip64.Off, or set the Size.
				// If the file may be bigger than 4GB, or you do not need WinXP built-in compatibility, you do not need either,
				// but the zip will be in Zip64 format which not all utilities can understand.
				//   zipStream.UseZip64 = UseZip64.Off;
				newEntry.Size = fi.Length;

				zipStream.PutNextEntry(newEntry);

				// Zip the file in buffered chunks
				// the "using" will close the stream even if an exception occurs
				byte[] buffer = new byte[4096];
				using (FileStream streamReader = File.OpenRead(filename))
				{
					StreamUtils.Copy(streamReader, zipStream, buffer);
				}
				zipStream.CloseEntry();
			}
			string[] folders = Directory.GetDirectories(path);
			foreach (string folder in folders)
			{
				CompressFolder(folder, zipStream, folderOffset);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="docRoot"></param>
		/// <returns></returns>
		public IEnumerable<string> GetBackupArchives(string docRoot)
		{
			DirectoryInfo dirInfo = new DirectoryInfo(docRoot);
			foreach (var file in dirInfo.GetFiles("Serialization*.zip"))
			{
				yield return file.Name;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="docRoot"></param>
		/// <param name="fileName"></param>
		/// <returns></returns>
		public int ExtractFiles(string docRoot, string fileName)
		{
			ZipFile zf = null;
			string password = null;
			int count = 0;
			try
			{
				string fileFullName = Path.Combine(docRoot, fileName);
				FileStream fs = File.OpenRead(fileFullName);
				zf = new ZipFile(fs);
				if (!String.IsNullOrEmpty(password))
				{
					zf.Password = password; // AES encrypted entries are handled automatically
				}
				_filesZipped = 0;
				foreach (ZipEntry zipEntry in zf)
				{
					_filesZipped++;
					if (!zipEntry.IsFile)
					{
						continue; // Ignore directories
					}
					count++;
					string entryFileName = zipEntry.Name.Replace("/", @"\");
					_fileZipping = entryFileName;
					// to remove the folder from the entry:- entryFileName = Path.GetFileName(entryFileName);
					// Optionally match entrynames against a selection list here to skip as desired.
					// The unpacked length is available in the zipEntry.Size property.

					byte[] buffer = new byte[4096]; // 4K is optimum
					Stream zipStream = zf.GetInputStream(zipEntry);

					// Manipulate the output filename here as desired.
					string fullZipToPath = Path.Combine(docRoot, "Serialization", entryFileName);
					string directoryName = Path.GetDirectoryName(fullZipToPath);
					if (directoryName.Length > 0)
						Directory.CreateDirectory(directoryName);

					// Unzip file in buffered chunks. This is just as fast as unpacking to a buffer the full size
					// of the file, but does not waste memory.
					// The "using" will close the stream even if an exception occurs.
					using (FileStream streamWriter = File.Create(fullZipToPath))
					{
						StreamUtils.Copy(zipStream, streamWriter, buffer);
					}
				}
			}
			finally
			{
				if (zf != null)
				{
					zf.IsStreamOwner = true; // Makes close also shut the underlying stream
					zf.Close(); // Ensure we release resources
				}
			}
			return count;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public int GetBackupProgress()
		{
			return _filesZipped;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string GetFileZipping()
		{
			return _fileZipping;
		}
	}
}
