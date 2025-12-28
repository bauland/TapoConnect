using System;
using System.Collections;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading;

namespace TapoConnect.Dto
{
    public class DeviceGetLedInfoReponse : TapoResponse<DeviceGetLedInfoResult>
    {
    }

    public class DeviceGetLedInfoResult
    {
        [JsonPropertyName("led_status")]
        public bool LedStatus { get; set; } = true;

        [JsonPropertyName("led_rule")]
        public string LedRule { get; set; } = "";

        [JsonPropertyName("error_code")]
        public int ErrorCode { get; set; }

        [JsonPropertyName("night_mode")]
        public DeviceGetLedInfoNightMode NightMode { get; set; } = null!;

    }

    public class DeviceGetLedInfoNightMode
    {
        [JsonPropertyName("night_mode_type")]
        public string NightModeType { get; set; } = "";

        [JsonPropertyName("start_time")]
        public int StartTime { get; set; }

        [JsonPropertyName("end_time")]
        public int EndTime { get; set; }

        [JsonPropertyName("sunrise_offset")]
        public int SunriseOffset { get; set; }

        [JsonPropertyName("sunset_offset")]
        public int SunsetOffset { get; set; }

    }
}
