using System;
using System.Collections.Generic;
using System.Text;
using 计算器.处理;
using 计算器.计算器;

namespace 计算器.操作
{
    enum E_SymbolType
    {
        Delete,
        Empty,
        Equal
    }

    internal class SymbolCheck : Check, IUpdate
    {
        public E_SymbolType symbolType;

        public SymbolCheck(E_SymbolType stype, char data, E_CheckType type, int x, int y) : base(data, type, x, y)
        {
            symbolType = stype;
        }

        public void Update()
        {
            
        }

        public override void Using()
        {
            Dispose.HandleSymbol(this);
        }
    }
}
