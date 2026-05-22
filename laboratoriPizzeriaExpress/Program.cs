/*
 * Created by SharpDevelop.
 * User: jdcad
 * Date: 22/5/2026
 * Time: 3:17 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Windows.Forms;
// 1. Importamos el espacio de nombres donde está tu MainForm
using laboratoriPizzeriaCampusExpress; 

namespace laboratoriPizzeriaExpress
{
	/// <summary>
	/// Class with program entry point.
	/// </summary>
	internal sealed class Program
	{
		/// <summary>
		/// Program entry point.
		/// </summary>
		[STAThread]
		private static void Main(string[] args)
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			
			// 2. Ahora el compilador ya sabe exactamente qué es MainForm
			Application.Run(new MainForm());
		}
	}
}