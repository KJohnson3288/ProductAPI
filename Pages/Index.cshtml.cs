using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductAPI.Data;
using ProductAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductAPI.Pages
{
    public class IndexModel : PageModel
    {
        public List<Products> ProductList { get; set; }

        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            ProductList = _context.Products.ToList();
        }
    }
}
