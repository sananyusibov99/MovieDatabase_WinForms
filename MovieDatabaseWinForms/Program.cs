using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieDatabaseWinForms
{
    static class Program
    {
        /// <summary>
        /// OMDb API key, read from the OMDB_API_KEY environment variable.
        /// </summary>
        internal static string OmdbApiKey => Environment.GetEnvironmentVariable("OMDB_API_KEY");

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
