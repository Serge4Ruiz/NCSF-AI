using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace NCSF.Portal.Web.MvcPortal.Controllers
{
	public class CredentialsController : Controller
	{
		public ActionResult Login()
		{
			return View();
		}

		public ActionResult PasswordRecovery()
		{
			return View();
		}

		public ActionResult PasswordReset()
		{
			return View();
		}
		public ActionResult Membership()
		{
			return View();
		}
	}
}
