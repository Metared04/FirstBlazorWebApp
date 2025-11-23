using BlazorWebApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorWebApp.Services
{
    public interface IPowerService
    {
        Task<List<Power>> GetAllAsync();
        Task<Power?> GetByIdAsync(int id);
    }
}
