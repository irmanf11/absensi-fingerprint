using System.Text.Json.Serialization;

namespace SSBFingerprint
{
    // Mapping dari response GET /api/students
    public class StudentListItem
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("nis")]
        public string Nis { get; set; }

        [JsonPropertyName("full_name")]
        public string FullName { get; set; }

        [JsonPropertyName("team")] // "kelas" — nama field disamakan dgn kode referensi lama
        public string Team { get; set; }

        [JsonPropertyName("gender")]
        public string Gender { get; set; }

        [JsonPropertyName("has_fingerprint")]
        public bool HasFingerprint { get; set; }

        [JsonPropertyName("has_fingerprint_2")]
        public bool HasFingerprint2 { get; set; }
    }

    // Mapping dari response GET /api/students/with-fingerprints
    public class StudentWithFingerprint
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("full_name")]
        public string FullName { get; set; }

        [JsonPropertyName("team")]
        public string Team { get; set; }

        [JsonPropertyName("fingerprint_template")]
        public string FingerprintTemplate { get; set; }

        [JsonPropertyName("fingerprint_template_2")]
        public string FingerprintTemplate2 { get; set; }
    }

    public class AttendanceResponse
    {
        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("already_recorded")]
        public bool AlreadyRecorded { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("class")]
        public string Class { get; set; }

        [JsonPropertyName("date")]
        public string Date { get; set; }

        [JsonPropertyName("time")]
        public string Time { get; set; }
    }
}
