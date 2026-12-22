#nullable enable
using System;
using System.Windows.Forms;

namespace GalacticShrine.Apparence.Demo {

	internal static class Program {

		[STAThread]
		private static void Main() {
			try {
				Console.WriteLine("GalacticShrine.Apparence.Demo");
				Console.WriteLine("Ouverture de la fenetre de demonstration...");

				ApplicationConfiguration.Initialize();
				Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

				Application.ThreadException += (_, E) => {
					Console.Error.WriteLine(E.Exception);
					MessageBox.Show(
						E.Exception.ToString(),
						"Erreur non geree - Apparence Demo",
						MessageBoxButtons.OK,
						MessageBoxIcon.Error
					);
				};

				AppDomain.CurrentDomain.UnhandledException += (_, E) => {
					if(E.ExceptionObject is Exception Exception) {
						Console.Error.WriteLine(Exception);
						MessageBox.Show(
							Exception.ToString(),
							"Erreur fatale - Apparence Demo",
							MessageBoxButtons.OK,
							MessageBoxIcon.Error
						);
					}
				};

				Application.Run(new FormulaireDemoApparence());

				Console.WriteLine("Fenetre de demonstration fermee.");
			}
			catch(Exception Exception) {
				Console.Error.WriteLine(Exception);

				MessageBox.Show(
					Exception.ToString(),
					"Erreur au demarrage - Apparence Demo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error
				);

				Environment.ExitCode = 1;
			}
		}
	}
}
