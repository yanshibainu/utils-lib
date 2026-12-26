using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace utils_lib
{
    public static class DistributedCacheUtils
    {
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
            return JsonSerializer.SerializeToUtf8Bytes(obj);
        }

        public static T ByteArrayToObject<T>(byte[] bytes)
        {
            return JsonSerializer.Deserialize<T>(bytes);
        }
    }
}
