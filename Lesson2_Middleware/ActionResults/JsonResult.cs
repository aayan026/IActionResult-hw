using System.Net;
using System.Text;
using System.Text.Json;

namespace Lesson3_MiddlewareAndMvc.ActionResults
{
    public class JsonResult : IActionResult
    {
        private object _data;

        public JsonResult(object data)
        {
            _data = data;
        }

        public void ExecuteResult(HttpListenerContext context)
        {
            string json = JsonSerializer.Serialize(_data);
            byte[] bytes = Encoding.UTF8.GetBytes(json);

            context.Response.ContentType = "application/json";
            context.Response.ContentLength64 = bytes.Length;
            context.Response.OutputStream.Write(bytes, 0, bytes.Length);
            context.Response.OutputStream.Flush(); 
        }
    }
}
