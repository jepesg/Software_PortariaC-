using System; // Importa System base
using System.Windows.Forms; // Importa Windows Forms

namespace SoftwarePortaria // Namespace Global
{
    // Classe interna estática principal (Ponto de entrada)
    internal static class Program
    {
        /// <summary>
        ///  Ponto de entrada principal para a aplicação.
        /// </summary>
        [STAThread] // Atributo necessário para comunicação com componentes COM (Clipboard, Dialogs, etc.)
        static void Main()
        {
            try
            {
                // Inicializa configurações da aplicação (DPI, Fontes, etc.)
                ApplicationConfiguration.Initialize();
                
                // Garante que o banco de dados e as tabelas existam antes de abrir a janela
                DatabaseHelper.InitializeDatabase();

                // Inicia a aplicação rodando o Formulário Principal (MainForm)
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "crash_v2.log");
                try { File.WriteAllText(logPath, $"FATAL ERROR: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}"); } catch { }
                
                MessageBox.Show($"FATAL ERROR: {ex.Message}\n\nVerifique 'crash_v2.log'", "Erro Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
