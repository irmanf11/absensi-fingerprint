using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SSBFingerprint
{
    /// <summary>
    /// Exception khusus untuk error yang berasal dari response API
    /// (bukan error koneksi/jaringan).
    /// </summary>
    public class ApiException : Exception
    {
        public int? StatusCode { get; }

        public ApiException(string message, int? statusCode = null) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    /// <summary>
    /// Semua panggilan ke backend Laravel (Sanctum). Base URL & token
    /// diambil dari App.config, TIDAK di-hardcode, supaya gampang dipindah
    /// antar mesin/sekolah tanpa recompile.
    ///
    /// App.config:
    ///   <appSettings>
    ///     <add key="ApiBaseUrl" value="https://absensi.sekolah.sch.id/api/" />
    ///     <add key="ApiToken" value="1|xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx" />
    ///   </appSettings>
    /// </summary>
    public static class ApiService
    {
        private static readonly Lazy<HttpClient> _client = new Lazy<HttpClient>(CreateClient);
        private static HttpClient Client => _client.Value;

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        private static HttpClient CreateClient()
        {
            string baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
            string token = ConfigurationManager.AppSettings["ApiToken"];

            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new ApiException("ApiBaseUrl belum diisi di App.config.");
            if (string.IsNullOrWhiteSpace(token))
                throw new ApiException("ApiToken belum diisi di App.config. Generate token dari menu Perangkat Absensi di web admin.");

            if (!baseUrl.EndsWith("/"))
                baseUrl += "/";

            var client = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(20)
            };
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return client;
        }

        // ────────────────────────────────────────────────────────────
        // Helper umum: eksekusi request & handle error response
        // ────────────────────────────────────────────────────────────
        private static async Task<string> SendAsync(HttpRequestMessage request)
        {
            HttpResponseMessage response;
            try
            {
                response = await Client.SendAsync(request);
            }
            catch (TaskCanceledException)
            {
                throw new ApiException("Koneksi ke server timeout. Periksa jaringan atau ApiBaseUrl di App.config.");
            }
            catch (HttpRequestException ex)
            {
                throw new ApiException("Tidak bisa terhubung ke server: " + ex.Message);
            }

            string body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                string message = ExtractErrorMessage(body) ?? $"HTTP {(int)response.StatusCode}";
                throw new ApiException(message, (int)response.StatusCode);
            }

            return body;
        }

        private static string ExtractErrorMessage(string body)
        {
            try
            {
                using (var doc = JsonDocument.Parse(body))
                {
                    if (doc.RootElement.TryGetProperty("message", out var msgEl))
                        return msgEl.GetString();
                }
            }
            catch { /* body bukan JSON valid, abaikan */ }
            return null;
        }

        // ────────────────────────────────────────────────────────────
        // GET /api/students
        // ────────────────────────────────────────────────────────────
        public static async Task<List<StudentListItem>> GetStudentsAsync()
        {
            var req = new HttpRequestMessage(HttpMethod.Get, "students");
            string body = await SendAsync(req);
            return JsonSerializer.Deserialize<List<StudentListItem>>(body, _jsonOptions)
                   ?? new List<StudentListItem>();
        }

        // ────────────────────────────────────────────────────────────
        // GET /api/students/with-fingerprints
        // ────────────────────────────────────────────────────────────
        public static async Task<List<StudentWithFingerprint>> GetStudentsWithFingerprintsAsync()
        {
            var req = new HttpRequestMessage(HttpMethod.Get, "students/with-fingerprints");
            string body = await SendAsync(req);
            return JsonSerializer.Deserialize<List<StudentWithFingerprint>>(body, _jsonOptions)
                   ?? new List<StudentWithFingerprint>();
        }

        // ────────────────────────────────────────────────────────────
        // POST /api/students/{id}/fingerprint
        // ────────────────────────────────────────────────────────────
        public static async Task UpdateFingerprintAsync(long studentId, string template, int slot)
        {
            var payload = new { slot, template };
            var json = JsonSerializer.Serialize(payload);

            var req = new HttpRequestMessage(HttpMethod.Post, $"students/{studentId}/fingerprint")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            await SendAsync(req);
        }

        // ────────────────────────────────────────────────────────────
        // POST /api/attendance
        // Mengembalikan AttendanceResponse walaupun status 409 (sudah absen),
        // supaya UI bisa menampilkan pesan yang sesuai tanpa dianggap error fatal.
        // ────────────────────────────────────────────────────────────
        public static async Task<AttendanceResponse> RecordAttendanceAsync(long studentId)
        {
            var payload = new { student_id = studentId };
            var json = JsonSerializer.Serialize(payload);

            var req = new HttpRequestMessage(HttpMethod.Post, "attendance")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            HttpResponseMessage response;
            try
            {
                response = await Client.SendAsync(req);
            }
            catch (TaskCanceledException)
            {
                throw new ApiException("Koneksi ke server timeout saat mencatat absensi.");
            }
            catch (HttpRequestException ex)
            {
                throw new ApiException("Tidak bisa terhubung ke server: " + ex.Message);
            }

            string body = await response.Content.ReadAsStringAsync();

            // 201 (berhasil) & 409 (sudah absen hari ini) sama-sama dianggap
            // "hasil valid" untuk ditampilkan ke operator, bukan error fatal.
            if (response.IsSuccessStatusCode || (int)response.StatusCode == 409)
            {
                return JsonSerializer.Deserialize<AttendanceResponse>(body, _jsonOptions);
            }

            string message = ExtractErrorMessage(body) ?? $"HTTP {(int)response.StatusCode}";
            throw new ApiException(message, (int)response.StatusCode);
        }
    }
}
