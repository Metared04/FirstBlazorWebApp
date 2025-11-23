using BlazorWebApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace BlazorWebApp.Services
{
    public class SchoolService : ISchoolService
    {
        private readonly HttpClient _http;
        public SchoolService(IHttpClientFactory factory) => _http = factory.CreateClient("heroapi");

        public Task<List<School>> GetAllAsync() => _http.GetFromJsonAsync<List<School>>("schools")!;

        public Task<School?> GetByIdAsync(int id) => _http.GetFromJsonAsync<School?>($"schools/{id}");
    }
}
