using BlazorWebApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorWebApp.Services
{
    public interface IHeroService
    {
        Task<List<Hero>> GetAllAsync();
        Task<Hero?> GetByIdAsync(int id);
    }
}
