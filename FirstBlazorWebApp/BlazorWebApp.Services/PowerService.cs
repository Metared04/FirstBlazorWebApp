using BlazorWebApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace BlazorWebApp.Services
{
    public class PowerService : IPowerService
    {
        private readonly HttpClient _http;
        public PowerService(IHttpClientFactory factory) => _http = factory.CreateClient("heroapi");

        public Task<List<Power>> GetAllAsync() => _http.GetFromJsonAsync<List<Power>>("powers")!;

        public Task<Power?> GetByIdAsync(int id) => _http.GetFromJsonAsync<Power?>($"powers/{id}");
    }
}
