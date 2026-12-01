using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using ProjectSecurity.Security;

namespace ProjectSecurity.Engine
{
    public static class LocalAssetServer
    {
        private static HttpListener? _listener;
        private static CancellationTokenSource? _cts;
        public static int Port { get; private set; } = 8085;
        public static bool IsRunning => _listener != null && _listener.IsListening;

        public static void Start()
        {
            if (IsRunning) return;

            try
            {
                _listener = new HttpListener();
                
                _listener.Prefixes.Add($"http://127.0.0.1:{Port}/");
                _listener.Start();
                _cts = new CancellationTokenSource();

                _ = Task.Run(() => ListenLoopAsync(_cts.Token));
                AuditLogger.WriteLog("NET", $"Local Asset Server started on http://127.0.0.1:{Port}/ (Localhost Only)");
            }
            catch (Exception ex)
            {
                AuditLogger.WriteLog("ERR", $"Failed to start Local Asset Server: {ex.Message}");
            }
        }

        private static async Task ListenLoopAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested && _listener != null && _listener.IsListening)
            {
                try
                {
                    var context = await _listener.GetContextAsync();
                    _ = Task.Run(() => HandleRequest(context), token);
                }
                catch { break; }
            }
        }

        private static void HandleRequest(HttpListenerContext context)
        {
            var request = context.Request;
            var response = context.Response;

            try
            {
                
                string? type = request.QueryString["type"];
                string? file = request.QueryString["file"];

                if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(file))
                {
                    response.StatusCode = 400;
                    response.Close();
                    return;
                }

                
                if (type != "Hats" && type != "TShirts" && type != "Faces")
                {
                    response.StatusCode = 403;
                    response.Close();
                    return;
                }

                string safeFileName = Path.GetFileName(file);
                string fullPath = Path.Combine(EnvironmentManager.AssetsPath, type, safeFileName);

                if (!File.Exists(fullPath))
                {
                    response.StatusCode = 404;
                    response.Close();
                    return;
                }

                byte[] fileBytes = File.ReadAllBytes(fullPath);
                response.StatusCode = 200;
                response.ContentLength64 = fileBytes.Length;
                response.OutputStream.Write(fileBytes, 0, fileBytes.Length);
                response.Close();
            }
            catch
            {
                try { response.StatusCode = 500; response.Close(); } catch { }
            }
        }

        public static void Stop()
        {
            _cts?.Cancel();
            _listener?.Stop();
            _listener?.Close();
        }
    }
}
