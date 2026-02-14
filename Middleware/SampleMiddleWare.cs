using Microsoft.AspNetCore.Http.HttpResults;
using MIDTERM_A1_BasicAuth.Data;
using System.Text;

namespace MIDTERM_A1_BasicAuth.Middlewear
{
    public class SampleMiddleWare
    {
        public Task Invoke(HttpContext context, BasicAuthDBContext dBContext)
        {
            var str = context.Request.Path.Value;
    
            var authorizationHeader = context.Request.Headers["Authorization"];
            var header = authorizationHeader.FirstOrDefault().Replace("Basic ", "");
            var base64EncodedBytes = Convert.FromBase64String(header); 
            var decodedString = Encoding.UTF8.GetString(base64EncodedBytes);
            var username = decodedString.Split(':')[0];
            var password = decodedString.Split(':')[1];

            var user = dBContext.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user == null)
            {
                context.Response.StatusCode = 401; 
                return context.Response.WriteAsync("Unauthorized");
            };

            return context.Response.WriteAsync("Hello from SampleWear Middleware!");
        }

        public SampleMiddleWare(RequestDelegate next)
        {
            return;
        }
    }
}
