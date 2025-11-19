using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Formatters;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;
using System.Text;
using UDiskApi.Model.Entity;
using UDiskApi.SharedService.Interface;
using UDiskApi.Util;

namespace UDiskApi.Middlewares
{
    /// <summary>
    /// Middleware that handles exceptions during HTTP request processing and logs request and response details.
    /// </summary>
    /// <remarks>This middleware captures exceptions thrown during the processing of HTTP requests, logs the
    /// details of the request and response, and sets the appropriate HTTP status code in the response. It also logs the
    /// request and response data to a system log service.</remarks>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        /// <summary>
        /// Middleware that handles exceptions thrown during the request processing pipeline.
        /// </summary>
        /// <param name="next">The next middleware component in the pipeline.</param>
        /// <param name="logger">The logger used to log exception details.</param>
        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task Invoke(HttpContext context, ISystemLogService systemLogService)
        {
            var requestDateTime = DateTime.Now;
            string traceId = Guid.NewGuid().ToString("N");
            //context.TraceIdentifier = traceId;
            context.Response.Headers["TraceId"] = traceId;
            string APIKey = context.Request.Headers["X-API-Key"].ToString();

            var log = new SystemLog();
            log.TraceId = traceId;
            log.Action = context.Request.Path.ToString();
            log.LogDate = DateTime.Now;
            log.RequestDateTime = requestDateTime;
            log.Status = context.Response.StatusCode.ToString();
            log.Badge = APIKey;
            var method = context.Request.Method.ToString().ToUpper();
            log.Method = method;
            switch (method)
            {
                case "GET":
                case "DELETE":
                    log.RequestParam = context.Request.QueryString.ToString();
                    break;
                case "POST":
                    {
                        var encoding = GetRequestEncoding(context.Request);
                        log.RequestParam = await ReadStreamAsync(context.Request.Body, encoding).ConfigureAwait(false);
                    }
                    break;
            }

            var stopwatch = Stopwatch.StartNew();
            var originalResponseBody = context.Response.Body;
            try
            {
                using (var memoryStream = new MemoryStream())
                {
                    context.Response.Body = memoryStream;
                    await _next(context);
                    memoryStream.Position = 0;
                    log.ResponseText = new StreamReader(memoryStream).ReadToEnd();
                    memoryStream.Position = 0;
                    await memoryStream.CopyToAsync(originalResponseBody);
                }
            }
            catch (Exception e)
            {
                log.Message = e.Message;
                log.StackTrace = e.StackTrace;
                _logger.LogError("An error occurred while processing request {0}", context.Request.Path.ToString());
                _logger.LogError(e.Message);
                _logger.LogError(e.StackTrace);
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = e.Message == "403" ? (int)HttpStatusCode.Forbidden : (int)HttpStatusCode.InternalServerError;
                var responseText = JsonConvert.SerializeObject(new { status = Result.STATUS_INTERNAL_ERROR, message = "System Error" });
                log.ResponseText = responseText;
                using (var memoryStream = new MemoryStream())
                {
                    context.Response.Body = memoryStream;
                    using var writer = new StreamWriter(memoryStream);
                    writer.Write(responseText);
                    writer.Flush();
                    memoryStream.Position = 0;
                    await memoryStream.CopyToAsync(originalResponseBody);
                }
            }
            finally
            {
                stopwatch.Stop();
                var elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
                log.ElapsedMilliseconds = elapsedMilliseconds;
                systemLogService.Create(log);
            }
        }

        private async Task<string> ReadStreamAsync(Stream stream, Encoding encoding, bool forceSeekBeginZero = true)
        {
            using (StreamReader sr = new StreamReader(stream, encoding, true, 1024, true))
            {
                var str = await sr.ReadToEndAsync();
                if (forceSeekBeginZero)
                {
                    stream.Seek(0, SeekOrigin.Begin);
                }
                return str;
            }
        }

        private Encoding GetRequestEncoding(HttpRequest request)
        {
            var requestContentType = request.ContentType;
            var requestMediaType = requestContentType == null ? default(MediaType) : new MediaType(requestContentType);
            var requestEncoding = requestMediaType.Encoding;
            if (requestEncoding == null)
            {
                requestEncoding = Encoding.UTF8;
            }
            return requestEncoding;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static Endpoint? GetEndpoint(HttpContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            return context.Features.Get<IEndpointFeature>()?.Endpoint;
        }
    }
}
