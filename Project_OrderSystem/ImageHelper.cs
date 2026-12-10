using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OrderSystem
{
    //商品圖片讀取工具
    public static class ImageHelper
    {
        //方法 >> 依圖檔名稱讀取商品圖片;找不到或無法讀取時回傳「無圖片」替代圖,不讓程式當掉
        public static Image LoadProductImage(string imageName)
        {
            string fullPath = imageName;
            try
            {
                fullPath = Path.Combine(GlobalVariable.imageDir, imageName ?? "");//檔名含非法字元時也會丟 ArgumentException
                using (FileStream fs = File.OpenRead(fullPath))
                using (Image img = Image.FromStream(fs))
                {
                    //複製一份到記憶體再回傳:
                    //Image.FromStream 讀出的圖片需要 stream 一直開著,複製後就能關閉檔案、也不會鎖住圖檔
                    return new Bitmap(img);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                //IOException:檔案不存在/被占用;UnauthorizedAccessException:沒有權限;ArgumentException:不是有效的圖片
                Console.WriteLine($"商品圖片讀取失敗:{fullPath} ({ex.Message})");
                return createPlaceholderImage();
            }
        }

        //方法 >> 產生灰底「無圖片」替代圖
        static Image createPlaceholderImage()
        {
            Bitmap bmp = new Bitmap(400, 300);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Font font = new Font("微軟正黑體", 28, FontStyle.Bold))
            using (StringFormat center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.Clear(Color.FromArgb(235, 235, 235));
                g.DrawString("無圖片", font, Brushes.Gray, new RectangleF(0, 0, bmp.Width, bmp.Height), center);
            }
            return bmp;
        }
    }
}
