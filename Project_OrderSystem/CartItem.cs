using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OrderSystem
{
    public class CartItem
    {
        //定義各屬性
        public int productID { get; set; }
        public string productName { get; set; }
        public int unitPrice { get; set; }
        public int classID { get; set; }
        public int quantity { get; set; }
        public int subTotal { get; set; }
        public RiceAmount? riceAmount { get; set; }


    }
}
