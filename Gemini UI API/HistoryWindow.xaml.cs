using System.Windows;

namespace Gemini_UI_API
{
    public partial class HistoryWindow : Window
    {
        private MainWindow _mainWindow;
        private List<Content> _listaEditabile;

        public HistoryWindow(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;

            // USARE LINQ per clonare i messaggi attuali in una lista locale modificabile
            _listaEditabile = _mainWindow.chatHistory.Contents
                .Select(c => new Content(c.Role, c.DisplayText))
                .ToList();

            // Agganciamo la lista alla griglia del codice XAML
            dgHistory.ItemsSource = _listaEditabile;
        }

        private void btnEliminaSelezionato_Click(object sender, RoutedEventArgs e)
        {
            if (dgHistory.SelectedItem is Content selezionato)
            {
                _listaEditabile.Remove(selezionato);
                dgHistory.Items.Refresh(); // Forza il refresh grafico della tabella
            }
            else
            {
                MessageBox.Show("Seleziona una riga da eliminare.", "Avviso");
            }
        }

        private void btnSalva_Click(object sender, RoutedEventArgs e)
        {
            // Sovrascriviamo la cronologia principale con la nostra lista modificata tramite LINQ/DataGrid
            _mainWindow.chatHistory.ResetHistory(_listaEditabile);

            // Diciamo alla finestra principale di rinfrescare la grafica della chat
            _mainWindow.UpdateChatUI();

            MessageBox.Show("Cronologia aggiornata con successo!", "Salvato", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }
    }
}