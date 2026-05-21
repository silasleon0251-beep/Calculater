using System;
using System.Collections.Generic;
using System.Text;
using 计算器.计算器;

namespace 计算器.显示
{
    internal class BorderLine
    {
        public BorderLine()
        {
            for(int i = 0; i < Calculater.w - 2 ; i+=2)
            {
                Console.SetCursorPosition(i, 0);
                Console.Write("█");
                Console.SetCursorPosition(i, 4);
                Console.Write("█");
            }
            for (int i = 1; i < 4; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write("█");
                Console.SetCursorPosition(Calculater.w - 4, i);
                Console.Write("█");
            }
        }
    }
}
