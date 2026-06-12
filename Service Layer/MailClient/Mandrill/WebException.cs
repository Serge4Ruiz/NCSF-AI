using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.MailService.Mandrill
{
	public class WebException : EmailTemplate
	{
		public WebException() : base()
		{
			template_name = "Exception";
		}
	}
}
