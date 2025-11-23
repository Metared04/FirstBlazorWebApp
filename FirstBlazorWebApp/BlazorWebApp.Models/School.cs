using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BlazorWebApp.Models
{
    public class School
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public ICollection<Hero>? Heroes { get; set; }
        public ICollection<Power>? Powers { get; set; }
    }
}
