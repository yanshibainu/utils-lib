using System;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace utils_lib
{
    public static class DistributedCacheUtils
    {
        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        public static string GetKey(HttpContext httpContext)
        {
            return new StringBuilder()
                .Append(httpContext.Request.Scheme)
                .Append("://")
                .Append(httpContext.Request.Host)
                .Append(httpContext.Request.PathBase)
                .Append(httpContext.Request.Path)
                .Append(httpContext.Request.QueryString)
                .ToString();
        }

        public static byte[] ObjectToByteArray(object obj)
        {
            var payload = new CachePayload
            {
                Type = obj?.GetType().AssemblyQualifiedName,
                Value = obj == null
                    ? JsonSerializer.SerializeToElement<object>(null, SerializerOptions)
                    : JsonSerializer.SerializeToElement(obj, obj.GetType(), SerializerOptions)
            };

            return JsonSerializer.SerializeToUtf8Bytes(payload, SerializerOptions);
        }

        public static T ByteArrayToObject<T>(byte[] bytes)
        {
            var payload = JsonSerializer.Deserialize<CachePayload>(bytes, SerializerOptions);
            if (payload == null || string.IsNullOrEmpty(payload.Type) || payload.Value.ValueKind == JsonValueKind.Undefined)
            {
                throw new JsonException("Cache payload is missing type metadata.");
            }

            if (typeof(T) == typeof(object))
            {
                var type = Type.GetType(payload.Type, throwOnError: false);
                if (type == null)
                {
                    throw new JsonException("Cache payload type could not be resolved.");
                }

                return (T)JsonSerializer.Deserialize(payload.Value.GetRawText(), type, SerializerOptions);
            }

            return JsonSerializer.Deserialize<T>(payload.Value.GetRawText(), SerializerOptions);
        }

        private sealed class CachePayload
        {
            public string Type { get; set; }

            public JsonElement Value { get; set; }
        }
    }
}
