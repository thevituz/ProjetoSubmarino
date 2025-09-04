using System;
using System.Windows.Forms;

namespace ProjetoSubmarino
{
    internal static class Program
    {
        
        
       
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicia pela tela de cadastro do submarino
            Application.Run(new Form1());
        }
    }
}
