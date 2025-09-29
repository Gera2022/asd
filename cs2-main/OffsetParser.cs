using System;
using System.Collections.Generic;
using System.Text.Json;

namespace cs2
{
    public static class OffsetParser
    {
        public static Dictionary<string, int> ParseJsonOffsets(string json)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                var offsets = new Dictionary<string, int>();
                FlattenJson(doc.RootElement, offsets);
                return offsets;
            }
        }

        private static void FlattenJson(JsonElement element, Dictionary<string, int> result, string currentKey = "")
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var property in element.EnumerateObject())
                    {
                        var newKey = string.IsNullOrEmpty(currentKey) ? property.Name : property.Name;
                        FlattenJson(property.Value, result, newKey);
                    }
                    break;

                case JsonValueKind.Array:
                    for (int i = 0; i < element.GetArrayLength(); i++)
                    {
                        FlattenJson(element[i], result, $"{currentKey}[{i}]");
                    }
                    break;

                case JsonValueKind.Number:
                    if (element.TryGetInt32(out int intValue))
                    {
                        result[currentKey] = intValue;
                    }
                    break;

                case JsonValueKind.String:
                    // Handle string values if needed (e.g., logging or ignoring)
                    break;

                case JsonValueKind.True:
                case JsonValueKind.False:
                case JsonValueKind.Null:
                    // Handle other value kinds if needed
                    break;
            }
        }
    }
}