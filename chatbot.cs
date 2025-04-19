/*using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Net.Http;
namespace DocumentChatbot
{
    public class DocumentChatbotForm : Form
    {
        private TextBox txtQuestion;
        private Button btnAsk;
        private TextBox txtResponse;
        private Button btnLoadDocument;
        private Label lblStatus;
        private HuggingFaceChatbot chatbot;
        private string documentContent = "";

        public DocumentChatbotForm()
        {
            InitializeComponents();
            // The free API token is already embedded
            chatbot = new HuggingFaceChatbot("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");
        }

        private void InitializeComponents()
        {
            this.Text = "Document AI Assistant";
            this.Width = 700;
            this.Height = 500;

            btnLoadDocument = new Button
            {
                Text = "Load Document",
                Location = new System.Drawing.Point(20, 20),
                Width = 120
            };
            btnLoadDocument.Click += BtnLoadDocument_Click;

            lblStatus = new Label
            {
                Text = "No document loaded",
                Location = new System.Drawing.Point(150, 25),
                Width = 500
            };

            Label lblPrompt = new Label
            {
                Text = "Ask a question about the document:",
                Location = new System.Drawing.Point(20, 60),
                Width = 300
            };

            txtQuestion = new TextBox
            {
                Location = new System.Drawing.Point(20, 90),
                Width = 540
            };

            btnAsk = new Button
            {
                Text = "Ask",
                Location = new System.Drawing.Point(580, 90),
                Width = 80
            };
            btnAsk.Click += BtnAsk_Click;

            txtResponse = new TextBox
            {
                Location = new System.Drawing.Point(20, 130),
                Width = 640,
                Height = 300,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical
            };

            this.Controls.Add(btnLoadDocument);
            this.Controls.Add(lblStatus);
            this.Controls.Add(lblPrompt);
            this.Controls.Add(txtQuestion);
            this.Controls.Add(btnAsk);
            this.Controls.Add(txtResponse);
        }

        private void BtnLoadDocument_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Text Files|*.txt|All Files|*.*",
                Title = "Select a Document"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    documentContent = File.ReadAllText(openFileDialog.FileName);
                    lblStatus.Text = "Document loaded: " + Path.GetFileName(openFileDialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error reading the file: " + ex.Message);
                }
            }
        }

        private async void BtnAsk_Click(object sender, EventArgs e)
        {
            string question = txtQuestion.Text.Trim();

            if (string.IsNullOrEmpty(question))
            {
                MessageBox.Show("Please enter a question.");
                return;
            }

            if (string.IsNullOrEmpty(documentContent))
            {
                MessageBox.Show("Please load a document first.");
                return;
            }

            // Disable UI elements while processing
            btnAsk.Enabled = false;
            txtResponse.Text = "Thinking...";

            try
            {
                string response = await chatbot.AskQuestion(question, documentContent);
                txtResponse.Text = response;
            }
            catch (Exception ex)
            {
                txtResponse.Text = $"Error: {ex.Message}\r\n\r\nPlease check your internet connection and try again.";
            }

            // Re-enable the button
            btnAsk.Enabled = true;
        }

        // Entry point for the application
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new DocumentChatbotForm());
        }
    }

    // Hugging Face API implementation
    public class HuggingFaceChatbot
    {
        private readonly HttpClient _client;
        private readonly string _apiToken;

        // Free model from Hugging Face that's available on the inference API
        private readonly string _modelEndpoint = "https://api-inference.huggingface.co/models/google/flan-t5-large";

        public HuggingFaceChatbot(string apiToken)
        {
            _apiToken = apiToken;
            _client = new HttpClient();
            _client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiToken}");
        }

        public async Task<string> AskQuestion(string question, string documentContext)
        {
            try
            {
                // Limit document context to avoid token limits
                string limitedContext = LimitContextSize(documentContext, 4000);

                // Create the prompt
                string prompt = $"Document: \"{limitedContext}\"\n\nQuestion: {question}\n\nAnswer:";

                var requestData = new
                {
                    inputs = prompt,
                    parameters = new
                    {
                        max_length = 500,
                        temperature = 0.7
                    }
                };

                var content = new StringContent(
                    JsonConvert.SerializeObject(requestData),
                    Encoding.UTF8,
                    "application/json");

                var response = await _client.PostAsync(_modelEndpoint, content);

                if (!response.IsSuccessStatusCode)
                {
                    

                        if ((int)response.StatusCode == 429)
                    if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        return "The AI service is currently busy. Please try again in a few moments.";
                    }
                    else
                    {
                        return $"Error from AI service: {response.StatusCode}";
                    }
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();

                try
                {
                    // Response format may vary based on the model
                    var responseArray = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(jsonResponse);
                    if (responseArray != null && responseArray.Count > 0 && responseArray[0].ContainsKey("generated_text"))
                    {
                        return responseArray[0]["generated_text"].Trim();
                    }

                    // Alternative response format
                    var responseSingle = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonResponse);
                    if (responseSingle != null && responseSingle.ContainsKey("generated_text"))
                    {
                        return responseSingle["generated_text"].Trim();
                    }

                    // If we can't parse the response
                    return "I processed your question but encountered difficulty formatting the response.";
                }
                catch
                {
                    // Fallback for different response formats
                    return jsonResponse.Replace("\"", "").Trim();
                }
            }
            catch (Exception ex)
            {
                // Provide fallback response if API fails
                return "I couldn't reach the AI service. Here's what I can tell you based on simple analysis:\n\n" +
                       FallbackResponse(question, documentContext);
            }
        }

        // Limit the context size to avoid token limits
        private string LimitContextSize(string text, int maxChars)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxChars)
                return text;

            return text.Substring(0, maxChars) + "...";
        }

        // Provide a fallback response if the API is unavailable
        private string FallbackResponse(string question, string document)
        {
            // Convert to lowercase for easier matching
            string q = question.ToLower();
            string doc = document.ToLower();

            // Extract a relevant sentence that might contain the answer
            string[] sentences = document.Split(new[] { '. ', '! ', '? ', '.\n', '!\n', '?\n' }, StringSplitOptions.RemoveEmptyEntries);

            // Extract keywords from question (simple approach)
            var keywords = q.Split(' ')
                .Where(w => w.Length > 3 && !StopWords.Contains(w))
                .ToList();

            // Find most relevant sentence
            var relevantSentences = sentences
                .Select(sentence => new
                {
                    Sentence = sentence,
                    Relevance = keywords.Count(kw => sentence.ToLower().Contains(kw))
                })
                .Where(item => item.Relevance > 0)
                .OrderByDescending(item => item.Relevance)
                .Take(2)
                .Select(item => item.Sentence + ".")
                .ToList();

            if (relevantSentences.Any())
            {
                return string.Join(" ", relevantSentences);
            }

            return "I couldn't find a specific answer to your question in the document.";
        }

        // Common English stop words to ignore when matching
        private static readonly HashSet<string> StopWords = new HashSet<string>
        {
            "the", "and", "are", "for", "was", "what", "where", "when", "how", "why",
            "who", "that", "this", "with", "from", "about", "does", "have", "can"
        };
    }
}*/