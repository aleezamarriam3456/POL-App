using System;
using System.ComponentModel.DataAnnotations;

namespace POL_App.Models
{
    public class POLRecord
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; }
        public string? Pno { get; set; } = string.Empty;

        public string? Designation { get; set; }

        public double KM { get; set; }
        public double Rate { get; set; }
    }
}
