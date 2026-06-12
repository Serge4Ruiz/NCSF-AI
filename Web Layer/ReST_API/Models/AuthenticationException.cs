using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NCSF.Portal.WebLayer.ReST_API.Models
{
	public class AuthenticationException : Exception
	{
		public AuthenticationException(string message) : base(message)
		{
		}
	}
}
