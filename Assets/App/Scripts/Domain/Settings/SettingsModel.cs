using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace App.Scripts.Domain.Settings
{
    internal sealed class SettingsModel
    {
        private const string IS_SOUND_ON = "isSoundOn";

        public bool IsSoundOn { get; }

        public SettingsModel(bool isSoundOn)
        {
            IsSoundOn = isSoundOn;
        }

        public static SettingsModel Parse(string json)
        {
            return new SettingsModel((bool?)JObject.Parse(json)[IS_SOUND_ON] ?? true);
        }

        public string ToJson()
        {
            return new JObject { [IS_SOUND_ON] = IsSoundOn }.ToString(Formatting.None);
        }
    }
}
