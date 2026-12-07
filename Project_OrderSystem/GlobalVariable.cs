using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OrderSystem
{
    public class GlobalVariable
    {
        /*全域變數*/

        //資料庫連線字串
        public static string strDBConnectionString = "";

        //圖片儲存路徑
        public static string imageDir = "C:\\Users\\USER\\Desktop\\DevBootcamp\\Project\\期中個人專題\\productImages";

        //購物車List
        public static List<CartItem> cart = new List<CartItem>();
       

    }
}
