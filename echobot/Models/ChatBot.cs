using Microsoft.ML;

namespace echobot.Models
{
    public class ChatBot
    {
        private static readonly string modelPath = "chatbotModel.zip";
        private PredictionEngine<ChatData, ChatPrediction> predictionEngin;

        public ChatBot()
        {
            var mlContext= new MLContext(); 
            ITransformer model= mlContext.Model.Load(modelPath,out _);
            predictionEngin = mlContext.Model.CreatePredictionEngine<ChatData, ChatPrediction>(model);
        }
        public string getResponse(string input)
        {
            var prediction= predictionEngin.Predict(new ChatData { Question=input});
            return prediction.Answer ?? "I'm trained only on Kindlebit data and cannot assist with that.";
        }
    }
}
