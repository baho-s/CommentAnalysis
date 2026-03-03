using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLayer.Concrete
{
    public class Store
    {
        public int StoreId { get; set; }
        public string StoreName { get; set; }

        public virtual List<Product> Products { get; set; }

    }
}
