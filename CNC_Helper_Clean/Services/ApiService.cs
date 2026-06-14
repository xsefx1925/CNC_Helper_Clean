using CNC_Helper_Clean.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using System.Net.Http.Headers;


namespace CNC_Helper_Clean.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        private readonly string BaseUrl;

        public ApiService()
        {
            _httpClient = new HttpClient();

            string settingsJson =
                File.ReadAllText("ClientSettings.json");

            string serverIp =
                JsonDocument.Parse(settingsJson)
                .RootElement
                .GetProperty("ServerIp")
                .GetString();

            BaseUrl =
                $"http://{serverIp}:5197/api/details";
        }

        public async Task<string> UploadFileAsync(
    string filePath)
        {
            using var form =
                new MultipartFormDataContent();

            using var stream =
                File.OpenRead(filePath);

            form.Add(
                new StreamContent(stream),
                "file",
                Path.GetFileName(filePath));

            var response =
                await _httpClient.PostAsync(
                    $"{BaseUrl}/upload",
                    form);

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadAsStringAsync();
        }
        public async Task<List<Detail>> GetDetailsAsync()
        {
            return await _httpClient
                .GetFromJsonAsync<List<Detail>>(BaseUrl)
                ?? new List<Detail>();
        }

        public async Task<bool> AddDetailAsync(
    Detail detail)
        {
            var response =
                await _httpClient.PostAsJsonAsync(
                    BaseUrl,
                    detail);

            return response.IsSuccessStatusCode;
        }
        public async Task<bool> UpdateDetailAsync(
     int id,
     Detail detail)
        {
            var response =
                await _httpClient.PutAsJsonAsync(
                    $"{BaseUrl}/{id}",
                    detail);

            return response.IsSuccessStatusCode;
        }
        public async Task DeleteDetailAsync(int id)
        {
            await _httpClient.DeleteAsync(
                $"{BaseUrl}/{id}");
        }
    }
}