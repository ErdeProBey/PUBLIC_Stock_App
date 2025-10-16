using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PokeTradeTrackerWeb.Models;
using PokeTradeTrackerWeb;
using System.Collections.Generic;
using System.Linq;

namespace PokeTradeTrackerWeb.Pages
{
    public class IndexModel : PageModel 
    {
        public List<VoorraadItem> Voorraad { get; set; } = new();

        public void OnGet()
        {
            using var db = new TradeContext();
            var inkopen = db.ProductInkopen.ToList();
            var verkopen = db.ProductVerkopen.ToList();
            var producten = db.Products.ToList();

            var voorraadDict = new Dictionary<int, VoorraadItem>();

            foreach (var pi in inkopen)
            {
                if (!voorraadDict.ContainsKey(pi.ProductId))
                {
                    var product = producten.FirstOrDefault(p => p.Id == pi.ProductId);
                    voorraadDict[pi.ProductId] = new VoorraadItem
                    {
                        Name = product?.Name ?? "Onbekend product",
                        Description = product?.Description ?? "",
                        Voorraad = 0
                    };
                }
                voorraadDict[pi.ProductId].Voorraad += pi.Quantity;
            }

            foreach (var pv in verkopen)
            {
                if (voorraadDict.ContainsKey(pv.ProductId))
                {
                    voorraadDict[pv.ProductId].Voorraad -= pv.AantalVerkocht;
                }
            }

            Voorraad = voorraadDict.Values.ToList();
        }

        public class VoorraadItem
        {
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public int Voorraad { get; set; }
        }
    }
}