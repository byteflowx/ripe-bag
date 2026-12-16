using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace App.Scripts.Domain.Onboarding
{
    internal sealed class OnboardingModel
    {
        private const string TUTORIAL_DONE = "tutorialDone";
        private const string SHOWN_HINTS = "shownHints";

        public bool TutorialDone { get; }
        public IReadOnlyCollection<string> ShownHints { get; }

        public OnboardingModel(bool tutorialDone, IReadOnlyCollection<string> shownHints)
        {
            TutorialDone = tutorialDone;
            ShownHints = shownHints;
        }

        public static OnboardingModel Parse(string json)
        {
            JObject source = JObject.Parse(json);
            JArray hints = source[SHOWN_HINTS] as JArray;

            return new OnboardingModel((bool?)source[TUTORIAL_DONE] ?? false, hints != null ? hints.ToObject<List<string>>() : new List<string>());
        }

        public string ToJson()
        {
            return new JObject
            {
                [TUTORIAL_DONE] = TutorialDone,
                [SHOWN_HINTS] = new JArray(ShownHints)
            }.ToString(Formatting.None);
        }
    }
}
