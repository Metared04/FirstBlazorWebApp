using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BlazorWebApp.Models
{
    public class Power
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? SchoolId { get; set; }
        public School? School { get; set; }
        public ICollection<Hero>? Heroes { get; set; }
    }
}
