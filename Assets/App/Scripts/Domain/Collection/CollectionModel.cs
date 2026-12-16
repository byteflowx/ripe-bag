using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace App.Scripts.Domain.Collection
{
    internal sealed class CollectionModel
    {
        private const string DISCOVERED = "discovered";

        public IReadOnlyCollection<string> Discovered { get; }

        public CollectionModel(IReadOnlyCollection<string> discovered)
        {
            Discovered = discovered;
        }

        public static CollectionModel Parse(string json)
        {
            JArray discovered = JObject.Parse(json)[DISCOVERED] as JArray;

            return new CollectionModel(discovered != null ? discovered.ToObject<List<string>>() : new List<string>());
        }

        public string ToJson()
        {
            return new JObject { [DISCOVERED] = new JArray(Discovered) }.ToString(Formatting.None);
        }
    }
}
