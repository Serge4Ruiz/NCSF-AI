using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using System.Data;

namespace NCSF.Portal.CommonLayer.Core.IO
{
	public class FileEncryption
	{
		#region Methods
		/// <summary>
		/// 
		/// </summary>
		/// <param name="inStream"></param>
		/// <param name="outputFileName"></param>
		public static void Encrypt(Stream inStream, string outputFileName)
		{
			string[] dirs = outputFileName.Split('\\');
			string key = dirs[dirs.Length - 1].Substring(0, 8);
			FileStream fsEncrypted = new FileStream(outputFileName, FileMode.OpenOrCreate, FileAccess.Write);
			inStream.Seek(0, SeekOrigin.Begin);
			DESCryptoServiceProvider DES = new DESCryptoServiceProvider();
			DES.Key = ASCIIEncoding.ASCII.GetBytes(key);
			DES.IV = ASCIIEncoding.ASCII.GetBytes(key);
			ICryptoTransform desencrypt = DES.CreateEncryptor();
			CryptoStream cryptostream = new CryptoStream(fsEncrypted,
			   desencrypt,
			   CryptoStreamMode.Write);
			byte[] bytearrayinput = new byte[inStream.Length];
			inStream.Read(bytearrayinput, 0, bytearrayinput.Length);
			cryptostream.Write(bytearrayinput, 0, bytearrayinput.Length);
			cryptostream.Close();
			fsEncrypted.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="inputFileName"></param>
		/// <returns></returns>
		public static Stream Decrypt(string inputFileName)
		{
			string[] dirs = inputFileName.Split('\\');
			string key = dirs[dirs.Length - 1].Substring(0, 8);
			DESCryptoServiceProvider DES = new DESCryptoServiceProvider();
			//A 64 bit key and IV is required for this provider.
			//Set secret key For DES algorithm.
			DES.Key = ASCIIEncoding.ASCII.GetBytes(key);
			//Set initialization vector.
			DES.IV = ASCIIEncoding.ASCII.GetBytes(key);
			//Create a file stream to read the encrypted file back.
			FileStream fsread = new FileStream(inputFileName,
			   FileMode.Open,
			   FileAccess.Read);

			//Create a DES decryptor from the DES instance.
			ICryptoTransform desDecrypt = DES.CreateDecryptor();
			//Create crypto stream set to read and do a 
			//DES decryption transform on incoming bytes.
			CryptoStream cryptoStream = new CryptoStream(fsread,
			   desDecrypt,
			   CryptoStreamMode.Read);

			//Print the contents of the decrypted file.


			return cryptoStream;


		}
		#endregion
	}
}
