using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Bloco_de_Notas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string _saveFilePath;

        public MainWindow()
        {
            InitializeComponent();
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = System.IO.Path.Combine(appData, "BlocoNotasSimples");
            Directory.CreateDirectory(appFolder);
            _saveFilePath = System.IO.Path.Combine(appFolder, "nota.txt");
            LoadNote();

        }

        private void LoadNote()
        {
            try
            {
                if (File.Exists(_saveFilePath))
                {
                    string text = File.ReadAllText(_saveFilePath);
                    NoteTextBox.Text = text;
                    StatusText.Text = "Carregado do disco.";
                } else
                {
                    StatusText.Text = "Nenhuma nota salva ainda.";
                }
            } catch (Exception ex)
            {
                StatusText.Text = "Erro ao carregar.";
                Console.WriteLine(ex);
            }
        }


        public void SaveButtonClick(object sender, RoutedEventArgs e)
        {
            try
            {
                string text = NoteTextBox.Text;
                File.WriteAllText(_saveFilePath, text);
                StatusText.Text = "Salvo!";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Erro ao salvar.";
                Console.WriteLine(ex.ToString());
            }
        }
    }
}