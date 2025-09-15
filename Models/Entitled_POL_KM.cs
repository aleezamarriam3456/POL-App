using System;
using System.ComponentModel.DataAnnotations;

namespace POL_App.Models
{
    public class Entitled_POL_KM
    {
        [Key]
        public int Id { get; set; }
        public string Designation { get; set; }
        public double? KM { get; set; }
        public DateTime Date { get; set; }
    }
}
