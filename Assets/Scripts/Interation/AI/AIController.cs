using UnityEngine;
using OpenAI;
using System.Collections.Generic;
using DesignPatterns.Singleton;
using System.Threading.Tasks;
using System;

namespace OPENAI.Practice
{
   
    public class AIController : PersistentSingleton<AIController>
    {
        private OpenAIApi openAI = new OpenAIApi();
        public List<ChatMessage> messages = new List<ChatMessage>();
        //public string answer;
        public async Task<string> AskChatGPT(string name, string personality, string restrictrions, string knowledge, string message)
        {
            try
            {
                messages.Add(AddMessage("system", $"name : {name}")); // 이름
                messages.Add(AddMessage("system", $"personality : {personality}")); // 성격
                messages.Add(AddMessage("system", $"restrictions : {restrictrions}")); // 제한사항
                messages.Add(AddMessage("system", $"knowledge : {knowledge}")); // 지식
                messages.Add(AddMessage("user", message)); // 사용자의 메세지

                CreateChatCompletionRequest request = new CreateChatCompletionRequest();
                request.Messages = messages;
                request.Model = "helpy-pro";
                var response = await openAI.CreateChatCompletion(request);

                if (response.Choices != null && response.Choices.Count > 0)
                {
                    var chatResponse = response.Choices[0].Message;

                    return chatResponse.Content;
                }
                return "응답을 받지 못했습니다.";
            }
            catch (Exception ex)
            {
                Debug.LogError($"ChatGPT API 오류: {ex.Message}");
                return $"오류가 발생했습니다: {ex.Message}";
            }
        }

        private ChatMessage AddMessage(string role, string content)
        {
            ChatMessage message = new ChatMessage();
            message.Role = role;
            message.Content = content;
            return message;
        }
    }
}