using System;
using System.Collections.Generic;
using System.Text;

namespace 计算器.操作
{
    internal struct Location
    {
        public int x; public int y;
        public Location(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        // 重载+运算符
        public static Location operator +(Location a, Location b)
        {
            return new Location(a.x + b.x, a.y + b.y);
        }
        // 重载-运算符
        public static Location operator -(Location a, Location b)
        {
            return new Location(a.x - b.x, a.y - b.y);
        }
    }
}
