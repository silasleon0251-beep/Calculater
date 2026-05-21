using System;
using System.Collections.Generic;
using System.Text;
using 计算器.计算器;

namespace 计算器.操作
{
    internal class SymbolCheck : Check, IUpdate
    {
        public SymbolCheck(char data, E_CheckType type, int x, int y) : base(data, type, x, y)
        {
        }

        public void Update()
        {
            
        }
    }
}
