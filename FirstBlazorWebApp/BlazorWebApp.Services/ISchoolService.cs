using BlazorWebApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorWebApp.Services
{
    public interface ISchoolService
    {
        Task<List<School>> GetAllAsync();
        Task<School?> GetByIdAsync(int id);
    }
}
