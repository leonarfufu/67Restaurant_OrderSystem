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

        //圖片儲存路徑 >> 執行檔所在資料夾下的 productImages
        ///(專案內的 productImages 會在建置時自動複製到 bin\Debug 或 bin\Release,換電腦也找得到)
        public static string imageDir = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "productImages");

        //購物車List
        public static List<CartItem> cart = new List<CartItem>();
       

    }
}
