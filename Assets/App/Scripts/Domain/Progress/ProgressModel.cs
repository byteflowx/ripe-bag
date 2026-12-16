using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace App.Scripts.Domain.Progress
{
    internal sealed class ProgressModel
    {
        private const string HAS_FINISHED_RUN = "hasFinishedRun";

        public bool HasFinishedRun { get; }

        public ProgressModel(bool hasFinishedRun)
        {
            HasFinishedRun = hasFinishedRun;
        }

        public static ProgressModel Parse(string json)
        {
            return new ProgressModel((bool?)JObject.Parse(json)[HAS_FINISHED_RUN] ?? false);
        }

        public string ToJson()
        {
            return new JObject { [HAS_FINISHED_RUN] = HasFinishedRun }.ToString(Formatting.None);
        }
    }
}
