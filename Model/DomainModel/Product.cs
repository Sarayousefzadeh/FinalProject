using System;
using System.Collections.Generic;
using System.Text;

namespace Model.DomainModel
{
    public class Product
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public int UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
