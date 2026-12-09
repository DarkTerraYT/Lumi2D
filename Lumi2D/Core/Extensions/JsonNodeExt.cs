using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Nodes;

namespace Lumi2D.Core.Extensions;

public static class JsonNodeExt
{
    extension(JsonNode node)
    {
        public bool TryGetValue<T>(string key, [NotNullWhen(true)] out T? value)
        {
            JsonNode? child = node[key];
            if (child == null)
            {
                value = default;
                return false;
            }

            try
            {
                value = child.GetValue<T>();
            }
            catch(Exception e)
            {
                Console.WriteLine(e);
                value = default;
            }
            return value != null;
        }
        public bool TryGetValue(string key, [NotNullWhen(true)] out JsonNode? value)
        {
            value = node[key];
            return value != null;
        }
    }
}