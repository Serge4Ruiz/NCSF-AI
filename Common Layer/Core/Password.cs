using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.CommonLayer.Core
{
	public class Password : IModel
	{
		private string _password;

		public Password(string password)
		{
			_password = password.Base64Encode();
		}

		public Password()
		{
		}

		public Password(Password password)
		{
			_password = password.Value;
		}

		public string Value
		{
			get { return _password; }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="password"></param>
		/// <returns></returns>
		public bool Match(string password)
		{
			if (password.Base64Encode() == _password)
				return true;
			return false;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fieldName"></param>
		/// <returns></returns>
		public object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Password": return _password;
			}
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ToCardString()
		{
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ToRowString()
		{
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public Password ToModel()
		{
			var password = new Password(this);
			return password;
		}
	}
}
