using System;
using System.ComponentModel.DataAnnotations;

namespace POL_App.Models
{
    public class Entitled_POL_PNO
    {
        [Key]
        public int Id { get; set; }

       
        public string Pno { get; set; } = "";

       
        public string Designation { get; set; } = "";

      
        public DateTime Date { get; set; }
    }
}
