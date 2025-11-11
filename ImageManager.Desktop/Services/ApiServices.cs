using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.IO;
using ImageManager.Desktop.Models;

namespace ImageManager.Desktop.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5295/api";

        public ApiService()
        {
            _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        }

        public async Task<List<ImageDto>?> GetAllImagesAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<ImageDto>>($"{BaseUrl}/images/all");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения изображений: {ex.Message}");
            }
        }

        public async Task<ImageDto?> AddImageAsync(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    throw new Exception("Файл не существует");

                if (!IsImageFile(filePath))
                    throw new Exception("Выбранный файл не является изображением");

                using var formData = new MultipartFormDataContent();
                using var fileStream = File.OpenRead(filePath);
                using var fileContent = new StreamContent(fileStream);

                string contentType = GetContentType(filePath);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);

                formData.Add(fileContent, "file", Path.GetFileName(filePath));

                var response = await _httpClient.PostAsync($"{BaseUrl}/images/add", formData);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Ошибка API: {response.StatusCode} - {errorContent}");
                }

                return await response.Content.ReadFromJsonAsync<ImageDto>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка добавления изображения: {ex.Message}");
            }
        }

        public async Task<ImageDto?> UpdateImageAsync(Guid id, string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    throw new Exception("Файл не существует");

                if (!IsImageFile(filePath))
                    throw new Exception("Выбранный файл не является изображением");

                using var formData = new MultipartFormDataContent();
                using var fileStream = File.OpenRead(filePath);
                using var fileContent = new StreamContent(fileStream);

                string contentType = GetContentType(filePath);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);

                formData.Add(fileContent, "file", Path.GetFileName(filePath));

                var response = await _httpClient.PutAsync($"{BaseUrl}/images/update/{id}", formData);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Ошибка API: {response.StatusCode} - {errorContent}");
                }

                return await response.Content.ReadFromJsonAsync<ImageDto>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка обновления изображения: {ex.Message}");
            }
        }

        public async Task DeleteImageAsync(Guid id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{BaseUrl}/images/delete/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Ошибка API: {response.StatusCode} - {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка удаления изображения: {ex.Message}");
            }
        }

        private bool IsImageFile(string filePath)
        {
            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".webp" };
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return imageExtensions.Contains(extension);
        }

        private string GetContentType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".tiff" => "image/tiff",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
        }
    }
}