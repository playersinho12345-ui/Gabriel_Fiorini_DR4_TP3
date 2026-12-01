using Microsoft.EntityFrameworkCore;
using Gabriel_Fiorini_DR4_TP3_.Models;


namespace Gabriel_Fiorini_DR4_TP3_.Models
{
    public class Country
    {
        public int Id { get; set; }
        public string CountryCode { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public List<City> Cities { get; set; } = new();
    }
}
