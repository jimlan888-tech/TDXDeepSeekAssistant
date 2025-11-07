
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace TDXDeepSeekAssistant
{
    public class DeepSeekMessage
    {
        [JsonProperty("role")]
        public string Role { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }
    }

    public class DeepSeekRequest
    {
        [JsonProperty("model")]
        public string Model { get; set; }

        [JsonProperty("messages")]
        public List<DeepSeekMessage> Messages { get; set; }

        [JsonProperty("max_tokens")]
        public int MaxTokens { get; set; }

        [JsonProperty("temperature")]
        public double Temperature { get; set; }

        [JsonProperty("stream")]
        public bool Stream { get; set; }
    }

    public class DeepSeekChoice
    {
        [JsonProperty("message")]
        public DeepSeekMessage Message { get; set; }

        [JsonProperty("finish_reason")]
        public string FinishReason { get; set; }
    }

    public class DeepSeekResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("choices")]
        public List<DeepSeekChoice> Choices { get; set; }

        [JsonProperty("usage")]
        public object Usage { get; set; }
    }

    public class DeepSeekClient
    {
        private readonly HttpClient _httpClient;
        private readonly AppConfig _config;
        private readonly List<DeepSeekMessage> _conversationHistory;

        public DeepSeekClient(AppConfig config)
        {
            _config = config;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.ApiKey}");
            _conversationHistory = new List<DeepSeekMessage>();
        }

        public async Task<string> SendMessageAsync(string userMessage, string stockCode = "", string stockName = "")
        {
            try
            {
                // 构建系统提示词
                string systemPrompt = BuildSystemPrompt(stockCode, stockName);

                // 构建请求
                var messages = new List<DeepSeekMessage>();

                // 添加系统消息
                messages.Add(new DeepSeekMessage
                {
                    Role = "system",
                    Content = systemPrompt
                });

                // 添加历史对话（保留最近5轮）
                int historyStart = Math.Max(0, _conversationHistory.Count - 10);
                for (int i = historyStart; i < _conversationHistory.Count; i++)
                {
                    messages.Add(_conversationHistory[i]);
                }

                // 添加当前用户消息
                messages.Add(new DeepSeekMessage
                {
                    Role = "user",
                    Content = userMessage
                });

                var request = new DeepSeekRequest
                {
                    Model = _config.Model,
                    Messages = messages,
                    MaxTokens = _config.MaxTokens,
                    Temperature = _config.Temperature,
                    Stream = false
                };

                string jsonRequest = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                // 发送请求
                var response = await _httpClient.PostAsync(_config.ApiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    return $"API错误 ({response.StatusCode}): {errorContent}";
                }

                string jsonResponse = await response.Content.ReadAsStringAsync();
                var deepseekResponse = JsonConvert.DeserializeObject<DeepSeekResponse>(jsonResponse);

                if (deepseekResponse?.Choices == null || deepseekResponse.Choices.Count == 0)
                {
                    return "错误：API未返回有效响应";
                }

                string assistantMessage = deepseekResponse.Choices[0].Message.Content;

                // 更新对话历史
                _conversationHistory.Add(new DeepSeekMessage
                {
                    Role = "user",
                    Content = userMessage
                });
                _conversationHistory.Add(new DeepSeekMessage
                {
                    Role = "assistant",
                    Content = assistantMessage
                });

                return assistantMessage;
            }
            catch (Exception ex)
            {
                return $"错误：{ex.Message}";
            }
        }

        private string BuildSystemPrompt(string stockCode, string stockName)
        {
            string basePrompt = @"你是一个专业的量化交易分析师助手，集成在通达信交易软件中。

你的职责：
1. 从技术面和基本面分析股票
2. 提供清晰、可操作的交易见解
3. 回答关于中国A股市场的问题
4. 使用专业但易懂的语言
5. 始终考虑风险管理

重要提示：
- 回答要简洁（除非要求详细分析，否则控制在500字以内）
- 使用要点形式增强可读性
- 尽可能提供具体数字和数据
- 始终提及风险和局限性
- 对中国股票用中文回答";

            if (!string.IsNullOrEmpty(stockCode))
            {
                basePrompt += $"\n\n当前分析股票：{stockCode} {stockName}";
                basePrompt += "\n当用户提问时如果没有指定股票，默认是在询问这只股票。";
            }

            return basePrompt;
        }

        public void ClearHistory()
        {
            _conversationHistory.Clear();
        }

        public string GetQuickAnalysisPrompt(string stockCode, string stockName)
        {
            return $"请对股票 {stockCode} {stockName} 进行快速分析，包括：\n" +
                   "1. 当前技术形态评估\n" +
                   "2. 短期趋势判断\n" +
                   "3. 关键支撑位和阻力位\n" +
                   "4. 操作建议（买入/观望/卖出）\n" +
                   "请简明扼要，控制在300字以内。";
        }

        public string GetDeepAnalysisPrompt(string stockCode, string stockName)
        {
            return $"请对股票 {stockCode} {stockName} 进行深度分析，包括：\n" +
                   "1. 技术面分析（趋势、形态、指标）\n" +
                   "2. 基本面概况（行业地位、财务状况）\n" +
                   "3. 资金面分析（成交量、主力动向）\n" +
                   "4. 风险评估\n" +
                   "5. 中长期投资建议\n" +
                   "6. 关键价格区间\n" +
                   "请详细分析，控制在800字以内。";
        }
    }
}
```

### 5. 添加 SettingsForm.cs

1.右键项目 → **添加 * * → **窗体(Windows 窗体) * *
2.名称：`SettingsForm.cs`
3.点击"添加"
4.打开 `SettingsForm.cs` 的代码视图
5. **完全替换**为之前提供的 SettingsForm 代码（见 artifact）

---

## 第二步：安装 Newtonsoft.Json

### 方法1：通过 NuGet 包管理器

1. 右键项目 → **管理 NuGet 程序包**
2. 点击"浏览"标签
3. 搜索：`Newtonsoft.Json`
4. 点击第一个结果（Newtonsoft.Json）
5. 点击右侧的"安装"按钮
6. 在弹出的对话框中点击"确定"

### 方法2：通过包管理器控制台

1. 菜单：**工具** → **NuGet 包管理器** → **包管理器控制台**
2. 在底部的控制台窗口输入：
```
Install-Package Newtonsoft.Json
