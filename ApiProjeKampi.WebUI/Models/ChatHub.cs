using Microsoft.AspNetCore.SignalR;
using Microsoft.Net.Http.Headers;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiProjeKampi.WebUI.Models
{
    public class ChatHub : Hub
    {
        private const string modelOllama = "gemma3:latest";

        public readonly IHttpClientFactory _httpClientFactory;

        public ChatHub(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }


        // Connection bazlı hafıza
        private static readonly Dictionary<string, List<Dictionary<string, string>>> _history = new();


        // bağlantı gerçekleştiğinde yapılacak işlemleri belirleyen method
        public override Task OnConnectedAsync()
        {
            // This version of new dotnet 9 and over
            //_history[Context.ConnectionId] = [             
            //    new() {
            //        ["role"] = "system",
            //        ["content"] = "You are a helpful assistant. Keep answers concise"
            //    }
            //];

            // This version of dotnet 8 and below
            _history[Context.ConnectionId] = [
                new Dictionary<string,string>() {
                    ["role"] = "system",
                    ["content"] = "You are a helpful assistant. Keep answers concise"
                   }
                ];

            return base.OnConnectedAsync();
        }

        // bağlantı kapandığında yapılacak işlemleri belirten method
        public override Task OnDisconnectedAsync(Exception? exception)
        {
            _history.Remove(Context.ConnectionId);
            return base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(string userMessage)
        {

            await Clients.Caller.SendAsync("ReceiveUserEcho", userMessage);
            var history = _history[Context.ConnectionId];
            history.Add(new() { ["role"] = "user", ["content"] = userMessage });
            await StreamGemmaAI(history, Context.ConnectionAborted);
        }


        // Burada CancellationToken işlemin devam edip etmemesini bildiren yapı.
        // Eğer sitede yükleme geciktiyse ve siteden çıkıldığı halde işlemin devam etmesi isteniyorsa
        // bu değere dokunulmaz diğer türlü sitenin kapatılması ile bu değer işleme konur.
        public async Task StreamGemmaAI(List<Dictionary<string, string>> history, CancellationToken cancellationToken)
        {

            //cancellationToken.ThrowIfCancellationRequested();
            var client = _httpClientFactory.CreateClient("ollama");
            var payload = new
            {
                model = modelOllama,
                messages = history,
                options = new { temperature = 0.4 },
                think = false,
                stream = true
            };

            //using var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost:11434/api/chat");
            using var request = new HttpRequestMessage(HttpMethod.Post, "api/chat");
            request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, MediaTypeNames.Application.Json);

            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var reader = new StreamReader(stream);

            var stringBuilder = new StringBuilder();
            // reader.EndOfStream ile akış kontrolü. Yani akış son bulmadıysa ve
            // cancellation devreye girmediyse.
            // BURASI İNTERNET MODELİ İÇİN
            /*
            while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested) { 
              
                var line = await reader.ReadLineAsync();
                
                if (string.IsNullOrWhiteSpace(line)) continue;

                if (!line.StartsWith("data:")) continue;

                var data = line["data:".Length..].Trim();

                if (data == "DONE") break;

                try {
                    var chunk = JsonSerializer.Deserialize<ChatStreamChunk>(data);
                    var delta = chunk?.Choices?.FirstOrDefault()?.Delta?.Content;
                    if (!string.IsNullOrEmpty(delta)) {
                        stringBuilder.Append(delta);
                        await Clients.Caller.SendAsync("ReceiveToken",delta,cancellationToken);
                    }
                }
                catch { 
                // hata mesajları
                }

            }
            */

            // LOCAL MODEL İÇİN
            while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
            {

                var line = await reader.ReadLineAsync();

                if (string.IsNullOrWhiteSpace(line)) continue;

                OllamaResponseH responseH = JsonSerializer.Deserialize<OllamaResponseH>(line);
                var messageTemp = responseH.Message.content;
                if (!string.IsNullOrEmpty(messageTemp))
                {
                    try
                    {
                    stringBuilder.Append(messageTemp);
                    await Clients.Caller.SendAsync("ReceiveToken", messageTemp, cancellationToken);
                    }
                    catch
                    {
                        // hata mesajları
                    }
                }
                if (responseH.Done)
                {
                    break;
                }

                

            }

            var fullMessage = stringBuilder.ToString();
            history.Add(new() { ["role"] = "Asistant", ["content"] = fullMessage });
            await Clients.Caller.SendAsync("CompleteMessage", fullMessage, cancellationToken);

        }


    }
}


public sealed class ChatStreamChunk
{
    [JsonPropertyName("choices")]
    public List<Choices> Choices { get; set; }
}

public sealed class Choices
{
    [JsonPropertyName("delta")]
    public Delta Delta { get; set; }
}

public sealed class Delta
{
    [JsonPropertyName("content")]
    public string Content { get; set; }
}




public class MessageH
{
    [JsonPropertyName("role")]
    public string Role { get; set; }

    [JsonPropertyName("content")]
    public string Content { get; set; }
}

public class OllamaResponseH
{
    [JsonPropertyName("model")]
    public string Model { get; set; }

    [JsonPropertyName("created_at")]
    public string CreatedAt { get; set; }

    [JsonPropertyName("message")]
    public Message Message { get; set; }

    [JsonPropertyName("done")]
    public bool Done { get; set; }
}