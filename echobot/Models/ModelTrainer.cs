using Microsoft.ML;

namespace echobot.Models
{
    public class ModelTrainer
    {
        private readonly string datapath = @"C:\inetpub\csvfile\mltraining.csv";
        private readonly string modelpath = "chatbotModel.zip";
        public string TrainModel()
        {
            try
            {
                var context = new MLContext();
                var data = context.Data.LoadFromTextFile<ChatData>(path: datapath, hasHeader: true, separatorChar: ',');
                var preview = data.Preview();
                var pipeline = context.Transforms.Conversion.MapValueToKey("Label", nameof(ChatData.Answer))
                .Append(context.Transforms.Text.FeaturizeText("Features", nameof(ChatData.Question)))
                .Append(context.MulticlassClassification.Trainers.NaiveBayes("Label", "Features"))
                .Append(context.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

                var model = pipeline.Fit(data);
                context.Model.Save(model, data.Schema, modelpath);
                return "Model trained and saved successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }
    }


}
