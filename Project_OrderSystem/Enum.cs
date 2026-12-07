using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OrderSystem
{
    public class Enum
    {


    }

    //飯量列舉
    public enum RiceAmount
    {
        正常 = 1,
        少飯 = 2,
        無飯 = 3
    }

    //處理狀態列舉
    public enum OrderStatus 
    {
        審核中 = 0,
        製作中 = 1,
        待取餐 = 2,
        已取餐 = 3,
        已取消= 10
    }
}
