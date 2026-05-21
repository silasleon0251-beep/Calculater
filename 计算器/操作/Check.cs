using System;
using System.Collections.Generic;
using System.Text;

namespace 计算器.操作
{
    enum E_CheckType
    {
        Num,
        Symbol,
        Operator,

    }
    internal class Check
    {
        public E_CheckType type;

        public char data;

        public bool isSelected;

        public Location loc;

        public Check(char data, E_CheckType type, int x, int y)
        {
            this.data = data;
            this.type = type;
            isSelected = false;
            loc = new Location(x, y);
        }

        // 选中变红
        public void Select()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(loc.x, loc.y);
            Console.Write(data);
            isSelected = true;
        }
        // 取消选中变黑
        public void UnSelect()
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.SetCursorPosition(loc.x, loc.y);
            Console.Write(data);
            isSelected = false;

        }

        // 功能虚函数
        public virtual void Using()
        {

        }
    }

}
