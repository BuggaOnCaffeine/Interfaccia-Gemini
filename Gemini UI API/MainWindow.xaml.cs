using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Gemini_UI_API
{
    public partial class MainWindow : Window
    {
        private HttpClient client;
        public History chatHistory; // Resa pubblica per accedervi dall'altra finestra
        private string apiKey;

        public MainWindow()
        {
            InitializeComponent();

            apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY", EnvironmentVariableTarget.User);
            client = new HttpClient { BaseAddress = new Uri("https://generativelanguage.googleapis.com/v1beta/") };

            // Inizializziamo la cronologia a 20 messaggi (puoi cambiarlo o chiederlo all'avvio)
            chatHistory = new History(20);

            UpdateChatUI();
        }

        // USARE LINQ PER SCORRERE LA HISTORY E AGGIORNARE LA UI
        public void UpdateChatUI()
        {
            lstChat.ItemsSource = chatHistory.Contents
                .Select(c => $"[{c.Role.ToUpper()}]: {c.DisplayText}")
                .ToList();

            // Auto scroll all'ultimo messaggio
            if (lstChat.Items.Count > 0)
                lstChat.ScrollIntoView(lstChat.Items[lstChat.Items.Count - 1]);
        }

        private async void btnInvia_Click(object sender, RoutedEventArgs e)
        {
            string input = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;

            txtInput.Text = "";
            chatHistory.Add(new Content("user", input));
            UpdateChatUI();

            try
            {
                var requestObj = new ChatRequest(chatHistory.Contents);
                string json = JsonSerializer.Serialize(requestObj, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    IncludeFields = true
                });

                var request = new HttpRequestMessage(HttpMethod.Post, "models/gemini-2.5-flash-lite:generateContent");
                request.Headers.Add("x-goog-api-key", apiKey);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.SendAsync(request);
                string responseJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Errore API: {response.StatusCode}\nDettagli: {responseJson}", "Errore", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var doc = JsonDocument.Parse(responseJson);
                string reply = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();

                chatHistory.Add(new Content("model", reply));
                UpdateChatUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore imprevisto: {ex.Message}", "Errore", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnModificaHistory_Click(object sender, RoutedEventArgs e)
        {
            // Apriamo la finestra secondaria passando il riferimento a questa finestra
            HistoryWindow historyWindow = new HistoryWindow(this);
            historyWindow.ShowDialog();
        }

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) btnInvia_Click(this, null);
        }
    }
}