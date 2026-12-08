using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SoEx.Abstractions;

namespace SoEx.Hosting.Serializers.NewtonsoftJson
{
    public class OpenJsonMessageSerializer : IMessageSerializer
    {
        private static readonly JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings()
        {
            TypeNameHandling = TypeNameHandling.All,
            MetadataPropertyHandling = MetadataPropertyHandling.ReadAhead,
            DateParseHandling =  DateParseHandling.None,
            FloatParseHandling = FloatParseHandling.Decimal,
            ContractResolver = new DefaultContractResolver { NamingStrategy = new CamelCaseNamingStrategy() },
        };

        public T? Deserialize<T>(byte[] payload)
        {
            string utf8String = Encoding.UTF8.GetString(payload);
            return JsonConvert.DeserializeObject<T>(utf8String, jsonSerializerSettings);
        }

        public T? Deserialize<T>(byte[] payload, Type contractType, string? methodName)
        {
            return Deserialize<T>(payload);
        }

        public byte[] Serialize<T>(T? @object)
        {
            string utf8String = JsonConvert.SerializeObject(@object, jsonSerializerSettings);
            return Encoding.UTF8.GetBytes(utf8String);
        }

        public byte[] Serialize<T>(T? @object, Type contractType, string methodName)
        {
            return Serialize(@object);
        }
    }
}
