using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationService.DTOs.ProductDto
{
    public class PostProductDto
    {
        public int id { get; set; }
        public string Title { get; set; }
        public int Quantity { get; set; }
        public int UnitPrice { get; set; }
        public int Price { get; set; }
    }
}
