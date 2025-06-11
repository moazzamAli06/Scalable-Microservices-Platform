using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Cvr;

namespace UserManagement.Infrastructure.Services
{
    public class CvrService : ICvrService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CvrService> _logger;

        public CvrService(HttpClient httpClient, IConfiguration configuration, ILogger<CvrService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ApiResult?> GetCompanyByCvrAsync(string cvrNumber)
        {
            try
            {
                var url = $"https://cvrapi.dk/api?search={cvrNumber}&country=dk"; // Use HTTPS

                var request = new HttpRequestMessage(HttpMethod.Get, url);

                // Set the required User-Agent header
                //[Promentum] - [CVR API] - [Amer Ramzan] - [+45 40282012]
                request.Headers.UserAgent.ParseAdd("Promentum - CVR API - AmirRamzan");

                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("CVR API returned non-success status: {StatusCode}", response.StatusCode);
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                //return JsonSerializer.Deserialize<ApiResult>(content, new JsonSerializerOptions
                //{
                //    PropertyNameCaseInsensitive = false
                //});

                return JsonSerializer.Deserialize<ApiResult>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); ;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while calling CVR API");
                return null;
            }
        }
    }


}
