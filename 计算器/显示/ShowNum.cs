using System;
using System.Collections.Generic;
using System.Text;
using 计算器.计算器;

namespace 计算器.显示
{

    internal class ShowNum : IUpdate
    {
        public static StringBuilder numStr1;
        public static StringBuilder numStr2;
        public static StringBuilder res;

        public ShowNum()
        {
            numStr1 = new StringBuilder("0");
            numStr2 = new StringBuilder("0");
            res = new StringBuilder("0");

        }

        public void Update()
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.SetCursorPosition(2, 1);
            Console.WriteLine($"{float.Parse(numStr1.ToString()),26 :F}");
            Console.SetCursorPosition(2, 2);
            Console.WriteLine($"{float.Parse(numStr2.ToString()),26:F}");
            Console.SetCursorPosition(2, 3);
            Console.WriteLine($"{float.Parse(res.ToString()),26:F}");
        }
    }
}
