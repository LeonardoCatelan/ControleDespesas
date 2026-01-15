using ControleDespesas.Infra;

namespace ControleDespesas
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            DbInitializer.EnsureCreated();

            Application.Run(new Form1());
            //Application.Run(new MainForm1()); <-pra depois
        }
    }
}