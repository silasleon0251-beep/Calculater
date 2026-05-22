using System;
using System.Collections.Generic;
using System.Text;
using 计算器.处理;

namespace 计算器.操作
{
    internal class OperatorCheck : Check
    {
        public OperatorCheck(char data, E_CheckType type, int x, int y) : base(data, type, x , y)
        {
        }

        public override void Using()
        {
            Dispose.InputOperator(this);
        }

    }
}
