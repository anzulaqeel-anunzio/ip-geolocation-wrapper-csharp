/*
 * Developed for Anunzio International by Anzul Aqeel
 * Contact +971545822608 or +971585515742
 */

using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Anunzio.IpGeolocation
{
    public class GeoClient
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://ip-api.com/json/";

        public GeoClient()
        {
            _httpClient = new HttpClient();
        }

        public async Task<IpInfo> GetIpInfoAsync(string ipAddress)
        {
            try
            {
                var response = await _httpClient.GetStringAsync($"{BaseUrl}{ipAddress}");
                var info = JsonConvert.DeserializeObject<IpInfo>(response);

                if (info.Status == "fail")
                {
                    throw new Exception($"API Error: {info.Message}");
                }

                return info;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to fetch IP info: {ex.Message}", ex);
            }
        }
    }

    public class IpInfo
    {
        [JsonProperty("query")]
        public string Query { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }

        [JsonProperty("regionName")]
        public string RegionName { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("lat")]
        public double Lat { get; set; }

        [JsonProperty("lon")]
        public double Lon { get; set; }

        [JsonProperty("timezone")]
        public string Timezone { get; set; }

        [JsonProperty("isp")]
        public string Isp { get; set; }

        [JsonProperty("org")]
        public string Org { get; set; }

        [JsonProperty("as")]
        public string As { get; set; }
    }
}
