
using System.ComponentModel.DataAnnotations;

public class POL_FuelRate
{
    [Key]
    public int Id { get; set; }

    public string? Designation { get; set; } = "";

    public double? Rate { get; set; }   


    public DateTime Date { get; set; }
}

