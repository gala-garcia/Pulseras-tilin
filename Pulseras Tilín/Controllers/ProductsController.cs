module ProductsController


    using Microsoft.AspNetCore.Mvc;
using PuslerasTilin.Models;

namespace PuslerasTilin.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new() { Id=1, Name="Zoro Amigurumi", Description="Hecho a mano", Price=350, ImageUrl="~/images/zoro.png", Category="Amigurumi" },
                new() { Id=2, Name="Pulsera Tilín Olivo", Description="Tejida a mano", Price=120, ImageUrl="~/images/pulsera-olivo.jpg", Category="Pulsera" },
                new() { Id=3, Name="Ajolote Rosa", Description="Ternura absoluta", Price=130, ImageUrl="~/images/ajolote.jpg", Category="Amigurumi" }
            };
            return View(products); // pasa la lista a la vista
        }
    }
}
