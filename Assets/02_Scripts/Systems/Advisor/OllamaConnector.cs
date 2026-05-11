using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace AI.Systems.Advisor
{
    public class OllamaConnector
    {
        private const string API_URL = "http://127.0.0.1:11434/api/chat";
        private string modelName;

        public OllamaConnector(string modelName = "gemma2:2b")
        {
            this.modelName = modelName;
        }

        [Serializable]
        private class OllamaChatRequest
        {
            public string model;
            public Message[] messages;
            public bool stream = false;
            public Options options;
        }

        [Serializable]
        private class Message
        {
            public string role;
            public string content;
        }

        [Serializable]
        private class Options
        {
            public int num_predict = 50; // Limit response length at engine level
            public float temperature = 0.7f;
        }

        [Serializable]
        private class OllamaResponse
        {
            public Message message;
        }

        public async Task<string> SendChatRequestAsync(string systemPrompt, string userContext, CancellationToken ct = default)
        {
            var requestData = new OllamaChatRequest
            {
                model = modelName,
                messages = new Message[]
                {
                    new Message { role = "system", content = systemPrompt },
                    new Message { role = "user", content = userContext }
                },
                options = new Options()
            };

            string jsonPayload = JsonUtility.ToJson(requestData);
            using (UnityWebRequest request = new UnityWebRequest(API_URL, "POST"))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonPayload);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                var operation = request.SendWebRequest();

                while (!operation.isDone)
                {
                    if (ct.IsCancellationRequested)
                    {
                        request.Abort();
                        throw new TaskCanceledException();
                    }
                    await Task.Yield();
                }

                if (request.result == UnityWebRequest.Result.Success)
                {
                    var response = JsonUtility.FromJson<OllamaResponse>(request.downloadHandler.text);
                    return response?.message?.content?.Trim();
                }
                else
                {
                    Debug.LogError($"[Ollama] Request failed: {request.error}\n{request.downloadHandler.text}");
                    return null;
                }
            }
        }
    }
}
