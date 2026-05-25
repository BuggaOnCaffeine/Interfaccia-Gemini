using System;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;

namespace Interfaccia_Gemini
{
    internal class Program
    {
        static readonly string apiKey = Environment.GetEnvironmentVariable(
                                        "GEMINI_API_KEY",
                                        EnvironmentVariableTarget.User);

        static void Main(string[] args)
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/v1beta/");
            int contentSize = 0;
            bool inserito = false;
            bool exit = false;
            Console.WriteLine("Inserisci il numero di messaggi che Gemini ricorderà: ");
            do
            {
                try
                {
                    contentSize = int.Parse(Console.ReadLine());
                    inserito = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Errore! " + ex.Message);
                }
            } while (!inserito);
            inserito = false;
            History history = new History(contentSize);

            Console.WriteLine("Ciao! Come posso aiutarti?? //Inserisci un prompt :), per uscire scrivere 'Innocenzo III' ");
            do
            {
                string input = Console.ReadLine();

                if (input == "Innocenzo III")
                {
                    exit = true;
                }
                else
                {
                    history.Add(new Content("user", input));
                    var requestObj = new ChatRequest(history.Contents);
                    string json = JsonSerializer.Serialize(
                                                            requestObj,
                                                            new JsonSerializerOptions
                                                            {
                                                                WriteIndented = true,
                                                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase, //lo so, non sono una brava persona, ma è più comodo così, non mi odi prossima volta metto apposto i campi di classe e parametri 
                                                                IncludeFields = true 
                                                            });

                    var request = new HttpRequestMessage(HttpMethod.Post, "models/gemini-2.5-flash-lite:generateContent");
                    request.Headers.Add("x-goog-api-key", apiKey);
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = client.SendAsync(request).Result;
                    string responseJson = response
                        .Content
                        .ReadAsStringAsync()
                        .Result;

                    if (!response.IsSuccessStatusCode) //comodità per debug, in caso di errore mostra il messaggio di errore restituito dall'api, se presente, altrimenti mostra solo lo status code
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"\n[ERRORE API] Status: {response.StatusCode}");
                        Console.WriteLine($"Dettagli server: {responseJson}\n");
                        Console.ResetColor();

                        continue;
                    }

                    try
                    {
                        var doc = JsonDocument.Parse(responseJson);
                        string reply = doc.RootElement
                            .GetProperty("candidates")[0]
                            .GetProperty("content")
                            .GetProperty("parts")[0]
                            .GetProperty("text")
                            .GetString();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"\nIA: {reply}\n");
                        Console.ResetColor();

                        history.Add(new Content("model", reply));
                    }
                    catch (Exception ex) //dato che parsiamo
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"\n[ERRORE IMPREVISTO]: {ex.Message}\n");
                        Console.ResetColor();
                    }
                }
            }
            while (!exit);

            Console.WriteLine("Premere Esc per chiudere il programma.");
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey();
            } while (key.Key != ConsoleKey.Escape);
            return;
        }
    }
}
