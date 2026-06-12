using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.CommonLayer.Data.Model.Admin
{
	public partial class User
	{
		public string CreateToken()
		{
			string token = $"{Soid}|{ScreenName}|{Reference}|{DateTime.UtcNow}";
			return token.Base64Encode();
		}

		public void ValidateToken(string token)
		{
			string[] bits = token.Base64Decode().Split('|');
			if (bits.Length != 4)
				throw new Exception("Invalid Token");
			if (bits[0] != Soid)
				throw new Exception("Invalid Token");
			if (bits[1] != ScreenName)
				throw new Exception("Invalid Token");
			if (bits[2] != Reference.ToString())
				throw new Exception("Invalid Token");
			if (Convert.ToDateTime(bits[3]) < DateTime.UtcNow.AddHours(1))
				throw new Exception("Token Expired");
		}
	}
}
