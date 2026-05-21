using System;
using System.Collections.Generic;
using System.Text;

namespace 计算器.操作
{
    internal class NumCheck : Check
    {
        public NumCheck(char data, E_CheckType type, int x, int y) : base(data, type, x , y)
        {
        }

        // 添加数字
        public void AddNum(StringBuilder num )
        {
            num = num.Append( this.data);
        }

        
    }
}
