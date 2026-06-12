using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.Win32Layer.Test
{
	class Program
	{
		static internal string Root;
		static internal Random Rnd;

		[STAThread]
		static void Main(string[] args)
		{
			Root = (new DirectoryInfo(Environment.CurrentDirectory)).Parent.Parent.CreateSubdirectory("Documents").FullName;
			Rnd = new Random(DateTime.Now.Second);

			// Non-interactive mode: run specific test via command line args
			if (args.Length >= 2)
			{
				RunNonInteractive(args[0], args[1]);
				return;
			}

			ConsoleKey ck;
			do
			{
				Console.Clear();
				DisplayMenu();
				DateTime start = DateTime.Now;
				ck = Console.ReadKey().Key;
				BaseTestSuite testClass = null;
				switch (ck)
				{
					//case ConsoleKey.A: testClass = new Authenticate(); break;
					case ConsoleKey.B: testClass = new Realms.Analytics.AccountLogin(); break;
					case ConsoleKey.C: testClass = new Realms.Analytics.AccountUsage(); break;
					case ConsoleKey.D: testClass = new Realms.Admin.User(); break;
					case ConsoleKey.E: testClass = new Realms.Admin.Task(); break;
					case ConsoleKey.F: testClass = new Realms.Admin.ReportDefinition(); break;
					case ConsoleKey.G: testClass = new Realms.Admin.Report(); break;
					case ConsoleKey.H: testClass = new Realms.Membership.Member(); break;
					case ConsoleKey.I: testClass = new Realms.Membership.MemberCache(); break;
					case ConsoleKey.J: testClass = new Realms.Membership.Check(); break;
					case ConsoleKey.K: testClass = new Realms.Membership.Note(); break;
					case ConsoleKey.L: testClass = new Realms.Membership.MemberChange(); break;
					case ConsoleKey.M: testClass = new Realms.Membership.University(); break;
					case ConsoleKey.N: testClass = new Realms.Membership.AlumniGroup(); break;
					case ConsoleKey.O: testClass = new Realms.Membership.MemberReport(); break;
					case ConsoleKey.P: testClass = new Realms.Nomination.School(); break;
					case ConsoleKey.Q: testClass = new Realms.Nomination.NominationProcess(); break;
					case ConsoleKey.R: testClass = new Realms.Nomination.Application(); break;
					case ConsoleKey.S: testClass = new Realms.Nomination.ApplicationField(); break;
					case ConsoleKey.T: testClass = new Realms.Nomination.Candidate(); break;
					case ConsoleKey.U: testClass = new Realms.Banquets.BanquetProcess(); break;
					case ConsoleKey.V: testClass = new Realms.Banquets.BanquetArea(); break;
					case ConsoleKey.W: testClass = new Realms.Communication.EmailSent(); break;
					case ConsoleKey.X: testClass = new Realms.Communication.BlogPost(); break;
					case ConsoleKey.Y: testClass = new Realms.Communication.DocumentType(); break;
					case ConsoleKey.Z: testClass = new Realms.Communication.EmailCommunication(); break;
					case ConsoleKey.D0: testClass = new Realms.Communication.AdvisorEvaluation(); break;
					case ConsoleKey.D1: testClass = new Realms.Communication.StudentEvaluation(); break;
					case ConsoleKey.D2: testClass = new Realms.Communication.GraduateForm(); break;
					case ConsoleKey.D3: testClass = new Realms.Communication.TranscriptForm(); break;
					case ConsoleKey.D4: testClass = new Realms.Communication.Note(); break;

				}
				Console.WriteLine();
				bool inSuite = false;
				if (testClass != null)
				{
					inSuite = true;
					testClass.DisplayOptions();
					ck = Console.ReadKey().Key;
					Console.WriteLine();
					Console.WriteLine();
					start = DateTime.Now;
					testClass.RunOption(ck);
				}
				if (inSuite) // this is here to avoid a ouble escape when the escape was clicked at the top level
				{
					Console.WriteLine();
					Console.WriteLine("Time elapsed : " + DateTime.Now.Subtract(start));
					Console.Write("Press any key to continue...");
					ck = Console.ReadKey().Key;
					if (ck == ConsoleKey.Escape)
						ck = ConsoleKey.Spacebar;
				}
			}
			while (ck != ConsoleKey.Escape);
		}

		static void RunNonInteractive(string suite, string option)
		{
			ConsoleKey suiteKey = Enum.Parse<ConsoleKey>(suite, true);
			ConsoleKey optionKey = Enum.Parse<ConsoleKey>(option, true);

			BaseTestSuite testClass = null;
			switch (suiteKey)
			{
				case ConsoleKey.T: testClass = new Realms.Nomination.Candidate(); break;
				// Add more as needed
			}

			if (testClass != null)
			{
				DateTime start = DateTime.Now;
				testClass.RunOption(optionKey);
				Console.WriteLine();
				Console.WriteLine("Time elapsed : " + DateTime.Now.Subtract(start));
			}
			else
			{
				Console.WriteLine($"Unknown suite: {suite}");
			}
		}

		static void DisplayMenu()
		{
			//Console.</div >WriteLine("A. Authentication");
			Console.WriteLine("B. Analytics > AccountLogin");
			Console.WriteLine("C. Analytics > AccountUsage");
			Console.WriteLine("D. Admin > User");
			Console.WriteLine("E. Admin > Task");
			Console.WriteLine("F. Admin > ReportDefinition");
			Console.WriteLine("G. Admin > Report");
			Console.WriteLine("H. Membership > Member");
			Console.WriteLine("I. Membership > MemberCache");
			Console.WriteLine("J. Membership > Check");
			Console.WriteLine("K. Membership > Note");
			Console.WriteLine("L. Membership > MemberChange");
			Console.WriteLine("M. Membership > University");
			Console.WriteLine("N. Membership > AlumniGroup");
			Console.WriteLine("O. Membership > MemberReport");
			Console.WriteLine("P. Nomination > School");
			Console.WriteLine("Q. Nomination > NominationProcess");
			Console.WriteLine("R. Nomination > Application");
			Console.WriteLine("S. Nomination > ApplicationField");
			Console.WriteLine("T. Nomination > Candidate");
			Console.WriteLine("U. Banquets > BanquetProcess");
			Console.WriteLine("V. Banquets > BanquetArea");
			Console.WriteLine("W. Communication > EmailSent");
			Console.WriteLine("X. Communication > BlogPost");
			Console.WriteLine("Y. Communication > DocumentType");
			Console.WriteLine("Z. Communication > EmailCommunication");
			Console.WriteLine("0. Communication > AdvisorEvaluation");
			Console.WriteLine("1. Communication > StudentEvaluation");
			Console.WriteLine("2. Communication > GraduateForm");
			Console.WriteLine("3. Communication > TranscriptForm");
			Console.WriteLine("4. Communication > Note");

			Console.WriteLine();
			Console.WriteLine("... select a Test Suite");
		}

		static int Index;
		internal static void ResetProgress()
		{
			Index = 0;
		}

		internal static void MarkProgress(char display = char.MinValue)
		{
			Index++;
			if (display == char.MinValue)
			{
				if (Index % 1000 == 0)
					Console.Write((Index / 1000) % 10);
				else if (Index % 100 == 0)
					Console.Write("|");
				else if (Index % 10 == 0)
					Console.Write("'");
				else
					Console.Write(".");
			}
			else
				Console.Write(display);
		}
	}
}
