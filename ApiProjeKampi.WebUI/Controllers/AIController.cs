using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.MSIdentity.Shared;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class AIController : Controller
    {

        public IActionResult CreateRecipeWithAIGenerate() {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateRecipeWithAIGenerate(string ingredients)
        {
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                PropertyNameCaseInsensitive = true,
            };

            var apiKey = "";
            string ollamaAddress = "http://localhost:11434/api/chat";
            string ollamaAddressGenerate = "http://localhost:11434/api/generate";
            string ollamaModel = "gemma3:latest";
            //string ollamaModel = "qwen3:1.7b";
            //string ollamaModel = "qwen3:1.7b";


            string aiPrompt = $"{ingredients} malzemeleri ile en fazla üç adet yemek tarifi örnekleri ver ama detay sorma ve isteme.";
            string aiPrompt2 = $"{ingredients} malzemeleri ile en fazla 2 yemek tarifini yapılışı ile birlikte ver. ";

            using var clientAIForGeminiOrOpenAI = new HttpClient();
            // Bu arkadaş JWT Token'i işliyor.
            clientAIForGeminiOrOpenAI.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);




            using var clientForOllamaAI = new HttpClient();
            clientForOllamaAI.Timeout = TimeSpan.FromSeconds(120);
            

            var requestDataGenerate = new
            {
                model = ollamaModel,
                prompt = aiPrompt2,
                // Bu arkadaş 0.0 olursa katı- deterministik --- 0.9 olursa yaratıcı konumda çalışıyor.
                options = new { temperature = 0.4 },
                think = false,
                stream = false
            };


            var responseGenerate = await clientForOllamaAI.PostAsJsonAsync(ollamaAddressGenerate, requestDataGenerate);
            if (responseGenerate.IsSuccessStatusCode)
            {
                var result = await responseGenerate.Content.ReadFromJsonAsync<OllamaResponseGenerate>(jsonOptions);
                if (result.response == null || result.response == string.Empty)
                {
                    ViewBag.recipe = "Hata! Tarif yanıtı gelmedi.";

                }
                else
                {
                    ViewBag.recipe = result.response;

                }
            }


            return View();
        }



        public IActionResult CreateRecipeWithAIChat() {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateRecipeWithAIChat(string ingredients)
        {
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                PropertyNameCaseInsensitive = true,
            };

            var apiKey = "";
            string ollamaAddress = "http://localhost:11434/api/chat";
            string ollamaAddressGenerate = "http://localhost:11434/api/generate";
            string ollamaModel = "gemma3:latest";
            //string ollamaModel = "qwen3:1.7b";
            //string ollamaModel = "qwen3:1.7b";

            using var clientAIForGeminiOrOpenAI = new HttpClient();
            // Bu arkadaş JWT Token'i işliyor.
            clientAIForGeminiOrOpenAI.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

            using var clientForOllamaAI = new HttpClient();

            clientForOllamaAI.Timeout = TimeSpan.FromSeconds(90);


            var requestData = new
            {
                model = ollamaModel,
                messages = new[]
                {
                    new {
                         role= "system",
                         content= "Bir restoran işletmecisi olarak kullanıcının sorduğu sorulara uygun yanıtlar veriyorsun."
                    },
                    new {
                         role= "user",
                         content= $"{ingredients} malzemeleri ile hangi yemekler yapılabilir?"
                    },
                },
                // Bu arkadaş 0.0 olursa katı- deterministik --- 0.9 olursa yaratıcı konumda çalışıyor.
                options = new { temperature = 0.2 },
                think = false,
                stream = false
            };


            var response = await clientForOllamaAI.PostAsJsonAsync(ollamaAddress, requestData);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<OllamaResponse>(jsonOptions);
                if (result.message == null)
                {
                    ViewBag.recipe = "Hata! Tarif yanıtı gelmedi.";

                }
                else
                {
                    ViewBag.recipe = result.message.content;

                }
            }




            return View();
        } 
    
        public IActionResult CheckStream() {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CheckStream(string ingredients)
        {
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                PropertyNameCaseInsensitive = true,
            };

            var apiKey = "";
            string ollamaAddress = "http://localhost:11434/api/chat";
            string ollamaAddressGenerate = "http://localhost:11434/api/generate";
            string ollamaModel = "gemma3:latest";
            //string ollamaModel = "qwen3:1.7b";
            //string ollamaModel = "qwen3:1.7b";

            using var clientAIForGeminiOrOpenAI = new HttpClient();
            // Bu arkadaş JWT Token'i işliyor.
            clientAIForGeminiOrOpenAI.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

            using var clientForOllamaAI = new HttpClient();

            clientForOllamaAI.Timeout = TimeSpan.FromSeconds(90);


            var requestData = new
            {
                model = ollamaModel,
                messages = new[]
                {
                    new {
                         role= "system",
                         content= "Bir restoran işletmecisi olarak kullanıcının sorduğu sorulara uygun yanıtlar veriyorsun."
                    },
                    new {
                         role= "user",
                         content= $"{ingredients} malzemeleri ile hangi yemekler yapılabilir?"
                    },
                },
                // Bu arkadaş 0.0 olursa katı- deterministik --- 0.9 olursa yaratıcı konumda çalışıyor.
                options = new { temperature = 0.2 },
                think = false,
                stream = true
            };


            // var response = await clientForOllamaAI.PostAsJsonAsync(ollamaAddress, requestData);
            //if (response.IsSuccessStatusCode)
            //{
            //    var result = await response.Content.ReadFromJsonAsync<OllamaResponse>(jsonOptions);
            //    if (result.message == null)
            //    {
            //        ViewBag.recipe = "Hata! Tarif yanıtı gelmedi.";

            //    }
            //    else
            //    {
            //        ViewBag.recipe = result.message.content;

            //    }
            //}

            using var client = new HttpClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost:11434/api/chat");
            request.Content = new StringContent(JsonSerializer.Serialize(requestData), Encoding.UTF8, MediaTypeNames.Application.Json);

            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync();
            using var reader = new StreamReader(stream);

            var stringBuilder = new StringBuilder();
            // reader.EndOfStream ile akış kontrolü. Yani akış son bulmadıysa ve
            // cancellation devreye girmediyse.
            while (!reader.EndOfStream)
            {

                var line = await reader.ReadLineAsync();

                //if (string.IsNullOrWhiteSpace(line)) continue;

                //if (!line.StartsWith("data:")) continue;

                OllamaResponseT responseT = JsonSerializer.Deserialize<OllamaResponseT>(line);
                stringBuilder.Append(responseT.Message.content);
                if (responseT.Done)
                {
                    break;
                }


                //if (data) break;
            }

            
            Console.WriteLine(stringBuilder.ToString());
            Debug.WriteLine(stringBuilder.ToString());





            return View();
        } 
    }


}

    // Bu sınıf ollamadan dönen mesaj içeriğini karşılayacak.
    // chat endpointi için yazılmıştır.
    // generate için message yerine response geliyor
    //public class OllamaResponse
    //{
    //    public string model { get; set; }
    //    public string created_at { get; set; }
    //    public Message message { get; set; }
    //}

    //public class Message
    //{
    //    public string role { get; set; }
    //    public string content { get; set; }
    //    public string done_reason { get; set; }
    //    public bool done { get; set; }
    //    public long total_duration { get; set; }
    //    public long load_duration { get; set; }
    //    public int prompt_eval_count { get; set; }
    //    public long prompt_eval_duration { get; set; }
    //    public int eval_count { get; set; }
    //    public long eval_duration { get; set; }

    //}
    public class OllamaResponse
    {       
        public Message message { get; set; }
    }

    public class Message
    {       
        public string content { get; set; }       

    }

    // Bu tek cevabı karşılamak için
    public class OllamaResponseGenerate
    {       
        public string response { get; set; }
    }

public class MessageT
{
    [JsonPropertyName("role")]
    public string Role { get; set; }

    [JsonPropertyName("content")]
    public string Content { get; set; }
}

public class OllamaResponseT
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




