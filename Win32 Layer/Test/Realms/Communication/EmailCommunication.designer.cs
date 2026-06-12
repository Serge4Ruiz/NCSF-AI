using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.Win32Layer.Test.Realms.Communication
{
    partial class EmailCommunication : BaseTestSuite
    {
 		public EmailCommunication() : base("Communication EmailCommunication")
		{
			_options.Add(ConsoleKey.A, "Insert One");
			_options.Add(ConsoleKey.B, "Get All");
			_options.Add(ConsoleKey.C, "Get One");
			_options.Add(ConsoleKey.D, "Update");
			_options.Add(ConsoleKey.E, "Delete");
			AddOptions();
		}

		partial void AddOptions();
		partial void AddRunOptions();

		public override void RunOption(ConsoleKey key)
		{
			base.RunOption(key);
			switch (key)
			{
				case ConsoleKey.A: Create(); break;
				case ConsoleKey.B: GetAll(); break;
				case ConsoleKey.C: GetOne(); break;
				case ConsoleKey.D: Update(); break;
				case ConsoleKey.E: Delete(); break;
			}
			AddRunOptions();
		}

		void Create()
		{
			var obj = new CommonLayer.Data.Model.Communication.EmailCommunication();
			var mgr = new BusinessLayer.Communication.EmailCommunicationManager();
			mgr.SaveEmailCommunication(obj);
		}

		void GetAll()
		{
			var mgr = new BusinessLayer.Communication.EmailCommunicationManager();
			foreach (var obj in mgr.GetEmailCommunicationList())
			{
				Console.WriteLine(obj.ToRowString());
			}
		}

		void GetOne()
		{
			var mgr = new BusinessLayer.Communication.EmailCommunicationManager();
			Console.Write("Soid: ");
			string soid = Console.ReadLine();
			var obj =  mgr.GetEmailCommunication(soid);
			Console.WriteLine(obj.ToCardString());
		}

		void Update()
		{
			var mgr = new BusinessLayer.Communication.EmailCommunicationManager();
			Console.Write("Soid: ");
			string soid = Console.ReadLine();
			var obj =  mgr.GetEmailCommunication(soid);
			Console.WriteLine(obj.ToCardString());
			Console.Write("Field Name: ");
			string fieldName = Console.ReadLine();
			Console.Write("Data: ");
			string data = Console.ReadLine();
			var changeRequest = new CommonLayer.Core.Utility.ChangeRequest();
			changeRequest.UserName = "Admin";
			changeRequest.UserSoid = null;
			changeRequest.ObjectSoid = soid;
			changeRequest.FieldName = fieldName;
			changeRequest.Data = data;
			//mgr.Update(changeRequest);
			obj =  mgr.GetEmailCommunication(soid);
			Console.WriteLine(obj.ToCardString());
		}

		void Delete()
		{
			var mgr = new BusinessLayer.Communication.EmailCommunicationManager();
			Console.Write("Soid: ");
			string soid = Console.ReadLine();
			mgr.DeleteEmailCommunication(soid);
		}
	}
}
