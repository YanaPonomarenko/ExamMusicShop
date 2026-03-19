using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicShop.Entities;

public class Record
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Artist { get; set; }
    public string Publisher { get; set; }
    public int TrackCount { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }
    public decimal SalePrice { get; set; }

    public string? ReservedForCustomer { get; set; }
}
