using BlazorWebApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using System.Net.Http;

namespace BlazorWebApp.Services
{
    public class HeroService : IHeroService
    {
        private readonly HttpClient _http;
        public HeroService(IHttpClientFactory factory) => _http = factory.CreateClient("heroapi");
        public Task<List<Hero>> GetAllAsync() => _http.GetFromJsonAsync<List<Hero>>("heroes")!;
        public Task<Hero?> GetByIdAsync(int id) => _http.GetFromJsonAsync<Hero?>($"heroes/{id}");
    }
}
