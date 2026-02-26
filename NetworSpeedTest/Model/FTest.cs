using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace NetworSpeedTest.Model
{
    public class FTest
    {
        public static int DownloadThreadCount = 4;
        public static int DownloadDuration = 15;
        public static int DownloadThreadSum = DownloadThreadCount + 1;

        public static int UploadDuration = 15;

        public static readonly Color[] ThreadColors =
        {
            Color.Blue,
            Color.Green,
            Color.Orange,
        };

        private HttpClient _http { set; get; }

        private long DownloadTotalBytes;

        /// <summary>
        /// 下載結果
        /// </summary>
        public event Action<QMS>? OnDownloadProgress;

        /// <summary>
        /// 上傳結果
        /// </summary>
        public event Action<QMS>? OnUploadProgress;

        /// <summary>
        /// INIT
        /// </summary>
        public FTest()
        {
            this._http = this.CreateHttp();
        }

        private HttpClient CreateHttp()
        {
            var handler = new HttpClientHandler
            {
                Proxy = WebRequest.DefaultWebProxy,
                UseProxy = true,
                ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator,
                AllowAutoRedirect = true,
                MaxAutomaticRedirections = DownloadDuration
            };

            var client = new HttpClient(handler)
            {
                //Timeout = TimeSpan.FromSeconds(10)
                Timeout = Timeout.InfiniteTimeSpan
            };

            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

            return client;
        }

        public async Task<double> TestPing()
        {
            var ping = new Ping();
            var reply = await ping.SendPingAsync("8.8.8.8");
            return reply.Status == IPStatus.Success ? reply.RoundtripTime : 0;
        }
        public static double GetMbps(long bytes, double seconds)
        {
            return (bytes * 8d) / seconds / 1_000_000d;
        }

        public async Task<bool> TestDownloadRealtime()
        {
            try
            {
        //        var _cts = new CancellationTokenSource();
        //        await this.TestDownloadAsync(
        //"https://fsn1-speed.hetzner.com/1GB.bin",
        //parallel: DownloadThreadCount,
        //durationSec: DownloadDuration);

                //await this.TestDownload();

                await this.DownloadSpeedMbps(@"https://nbg1-speed.hetzner.com/1GB.bin", DownloadDuration);
                return true;
            }
            catch (OperationCanceledException)
            {
                //MessageBox.Show("測試已取消");
                return false;
            }
        }

        //public async Task<bool> __TestDownloadRealtime()
        //{
        //    string url = "http://ipv4.download.thinkbroadband.com/100MB.zip";
        //    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(DownloadDuration));

        //    this.DownloadTotalBytes = 0;
        //    var tasks = Enumerable.Range(0, DownloadThreadCount)
        //        .Select(i => this._DownloadWorker(url, cts.Token,i))
        //        .ToArray();

        //    var sw = Stopwatch.StartNew();
        //    await Task.WhenAll(tasks);
        //    sw.Stop();

        //    return true;
        //}

        //
        //public async Task<bool> _TestDownloadRealtime()
        //{
        //    string url = "http://ipv4.download.thinkbroadband.com/100MB.zip";
        //    using var cts = new CancellationTokenSource(
        //        TimeSpan.FromSeconds(DownloadDuration));

        //    this.DownloadTotalBytes = 0;

        //    // 🔽 分段設定
        //    long fileSize = 100L * 1024 * 1024; // 100MB
        //    long part = fileSize / DownloadThreadCount;

        //    // 🔽 建立分段下載任務
        //    var tasks = Enumerable.Range(0, DownloadThreadCount)
        //        .Select(i =>
        //        {
        //            long start = i * part;
        //            long end = (i == DownloadThreadCount - 1)
        //                ? fileSize - 1
        //                : start + part - 1;

        //            return DownloadWorker(url, cts.Token, i, start, end);
        //        })
        //        .ToArray();

        //    var sw = Stopwatch.StartNew();
        //    await Task.WhenAll(tasks);
        //    sw.Stop();

        //    return true;
        //}
        //
        private async Task<long> DownloadWorker(
    string url,
    CancellationToken token,
    int threadIndex,
    long start,
    long end)
        {
            byte[] buffer = new byte[256 * 1024];
            long bytes = 0;
            var sw = Stopwatch.StartNew();

            var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Range =
                new System.Net.Http.Headers.RangeHeaderValue(start, end);

            using var resp = await _http.SendAsync(
                req,
                HttpCompletionOption.ResponseHeadersRead,
                token);

            using var stream = await resp.Content.ReadAsStreamAsync(token);

            while (true)
            {
                int read;

                try
                {
                    read = await stream.ReadAsync(buffer, 0, buffer.Length, token);
                }
                catch (TaskCanceledException)
                {
                    // ✔ 測速時間到 → 正常結束
                    break;
                }

                if (read == 0)
                    break;

                bytes += read;

                long total = Interlocked.Add(ref this.DownloadTotalBytes, read);

                OnDownloadProgress?.Invoke(
                    new QMS("Download", total, sw.Elapsed.TotalSeconds, DownloadThreadSum));
            }

            return bytes;
        }

        //private async Task<long> _DownloadWorker(string url, CancellationToken token, int threadIndex)
        //{
        //    byte[] buffer = new byte[256 * 1024]; // 256KB
        //    long bytes = 0;
        //    var sw = Stopwatch.StartNew();

        //    try
        //    {
        //        using var resp = await this._http.GetAsync(
        //            url,
        //            HttpCompletionOption.ResponseHeadersRead,
        //            token);

        //        using var stream = await resp.Content.ReadAsStreamAsync(token);

        //        while (true)
        //        {
        //            int read = await stream.ReadAsync(buffer, 0, buffer.Length, token);
        //            if (read == 0) break;

        //            bytes += read;
        //            this.DownloadTotalBytes += read;

        //            //this.OnDownloadProgress?.Invoke(new QMS($@"DownloadWorker Thread:[{threadIndex}]", bytes, sw.Elapsed.TotalSeconds, threadIndex));
        //            this.OnDownloadProgress?.Invoke(new QMS($@"DownloadWorker Sum:[{DownloadThreadSum}]", this.DownloadTotalBytes, sw.Elapsed.TotalSeconds, DownloadThreadSum));

        //        }
        //    }
        //    catch (TaskCanceledException tce)
        //    {
        //        // ✔ 正常：測速時間到
        //        //{"The operation was canceled."}
        //    }
        //    sw.Stop();
        //    return bytes;
        //}

        public async Task<bool> TestUpload()
        {
            CancellationToken token = new CancellationTokenSource().Token;

            string url = "https://speed.cloudflare.com/__up";

            byte[] data = new byte[2 * 1024 * 1024]; // 2MB較穩
            new Random().NextBytes(data);

            long totalBytes = 0;
            var sw = Stopwatch.StartNew();

            try
            {
                while (!token.IsCancellationRequested && sw.Elapsed.TotalSeconds < UploadDuration)
                {
                    using var content = new ByteArrayContent(data);

                    var resp = await this._http.PostAsync(url, content, token);
                    resp.EnsureSuccessStatusCode();

                    totalBytes += data.Length;
                    this.OnUploadProgress?.Invoke(new QMS(@"TestUpload", totalBytes, sw.Elapsed.TotalSeconds));
                }
            }
            catch (TaskCanceledException tce)
            {
                // 正常：測速時間到
            }
            catch (Exception ex)
            {
                return false;
            }

            sw.Stop();
            return true;
        }

        public async Task<bool> TestDownloadAsync(
        string url,
        int parallel,
        int durationSec,
        CancellationToken token = default)
        {
            long totalBytes = 0;
            var sw = Stopwatch.StartNew();

            var tasks = Enumerable.Range(0, parallel)
                .Select(_ => Task.Run(async () =>
                {
                    byte[] buffer = new byte[64 * 1024];

                    while (sw.Elapsed.TotalSeconds < durationSec &&
                           !token.IsCancellationRequested)
                    {
                        using var resp = await _http.GetAsync(
                            url,
                            HttpCompletionOption.ResponseHeadersRead,
                            token);

                        resp.EnsureSuccessStatusCode();

                        using var stream = await resp.Content
                            .ReadAsStreamAsync(token);

                        int read;
                        while ((read = await stream.ReadAsync(
                                    buffer, 0, buffer.Length, token)) > 0)
                        {
                            Interlocked.Add(ref totalBytes, read);

                            this.OnDownloadProgress?.Invoke(new QMS($@"DownloadWorker Sum:[{DownloadThreadSum}]", totalBytes, sw.Elapsed.TotalSeconds, DownloadThreadSum));

                            if (sw.Elapsed.TotalSeconds >= durationSec)
                                break;
                        }
                    }
                }, token));

            await Task.WhenAll(tasks);

            sw.Stop();           
            return true;
        }
        //
        public async Task<bool> TestDownload()
        {
            using var cts = new CancellationTokenSource();
            var token = cts.Token;

            string url = "https://nbg1-speed.hetzner.com/1GB.bin";
            //https://speed.cloudflare.com/__down?bytes=10000000
            //https://nbg1-speed.hetzner.com/1GB.bin

            byte[] buffer = new byte[128 * 1024];
            long totalBytes = 0;

            var sw = Stopwatch.StartNew();

            try
            {
                while (!token.IsCancellationRequested &&
                       sw.Elapsed.TotalSeconds < DownloadDuration)
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, url);

                    request.Headers.UserAgent.ParseAdd(
                        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) "
                      + "AppleWebKit/537.36 (KHTML, like Gecko) "
                      + "Chrome/120.0.0.0 Safari/537.36");

                    request.Headers.Accept.ParseAdd("*/*");

                    using var resp = await this._http.SendAsync(
                        request,
                        HttpCompletionOption.ResponseHeadersRead,
                        token);

                    resp.EnsureSuccessStatusCode();

                    using var stream = await resp.Content.ReadAsStreamAsync(token);

                    while (!token.IsCancellationRequested &&
                           sw.Elapsed.TotalSeconds < DownloadDuration)
                    {
                        int read = await stream.ReadAsync(buffer, 0, buffer.Length, token);

                        if (read == 0)
                            break; // 這裡只是換下一個下載

                        totalBytes += read;

                        this.OnDownloadProgress?.Invoke(
                            new QMS(
                                $@"DownloadWorker Sum:[{DownloadThreadSum}]",
                                totalBytes,
                                sw.Elapsed.TotalSeconds,
                                DownloadThreadSum));
                    }
                }
            }
            catch (TaskCanceledException)
            {
                // 正常
            }
            catch(Exception ex)
            {
                return false;
            }

            sw.Stop();
            return true;
        }
        //
        public async Task<bool> DownloadSpeedMbps(string url, int seconds)
        {
            using HttpClient client = new HttpClient();
            byte[] buffer = new byte[8192];

            var sw = Stopwatch.StartNew();

            try
            {
                long totalBytes = 0;

                using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                using var stream = await response.Content.ReadAsStreamAsync();

                while (sw.Elapsed < TimeSpan.FromSeconds(seconds))
                {
                    int read = await stream.ReadAsync(buffer);
                    if (read == 0) break;
                    totalBytes += read;
                    this.OnDownloadProgress?.Invoke(new QMS($@"DownloadWorker Sum:[{DownloadThreadSum}]", totalBytes, sw.Elapsed.TotalSeconds, DownloadThreadSum));
                }
            }
            catch (TaskCanceledException)
            {
                // 正常
            }
            catch (Exception ex)
            {
                return false;
            }

            
            sw.Stop();

            //double bits = totalBytes * 8;
            //double mbps = bits / sw.Elapsed.TotalSeconds / 1_000_000;
            return true;
        }

    }
}
