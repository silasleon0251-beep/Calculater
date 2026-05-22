using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using 计算器.操作;
using 计算器.显示;

namespace 计算器.处理
{
    /// <summary>
    /// 处理输入计算的类
    /// </summary>
    internal  class Dispose
    {
        // 记录现在输入的数据是哪一个（左数 或 右数）
        // 是否为左数
        public static bool isRightNum = true;

        // 记录是否按下运算符，按下切换 左数 -> 右数，并且将运算符输入锁定（只能输入一次运算符）

        public static bool isOPerator = false;// 当isOperator 为 true 时，isRightNum 一定为 false

        public static Check inputCheck;

        // 记录是否按下操作符 （清空，删除，运算）
        public static bool isSymbol = false;

        public Dispose()
        {
            isRightNum = true;
            
            isOPerator = false;
            
            isSymbol = false;

            inputCheck = null;
        }

        // 更新运算符输入
        public static bool IsOPerator
        {
            set
            {
                if(value == true)
                {
                    isRightNum = false;
                }
                else
                {
                    isRightNum = false;
                }

                isOPerator = value;
            }
            get 
            { 
                return isOPerator; 
            }

        }

        // 输入数字
        public static void InputeNum(Check check)
        {
            if (isRightNum)
            {
                ShowNum.numStr1.Append(check.data);
            }
            else
            {
                ShowNum.numStr2.Append(check.data);
            }
        }

        // 操作符处理
        public static void HandleSymbol(Check check)
        {
            if (check == null)
            {

            }
            else if ((check as SymbolCheck).symbolType == E_SymbolType.Delete)
            {
                DeleteHandle();
            }
            else if ((check as SymbolCheck).symbolType == E_SymbolType.Empty)
            {
                ClaerHandle();
            }
            else if ((check as SymbolCheck).symbolType == E_SymbolType.Equal)
            {
                ShowNum.res.Clear();
                float temp = 0f;

                // 是否按下运算符来决定是否继续
                if (isOPerator)
                {
                    // 调用相应的运算符处理
                    temp = OperatorHandle(inputCheck);

                }

                
                ShowNum.res.Append(temp.ToString());
            }
           
        }

        public static void DeleteHandle()
        {
            if (isRightNum)
            {
                ShowNum.numStr1.Remove(ShowNum.numStr1.Length - 1, 1);
            }
            else
            {
                ShowNum.numStr2.Remove(ShowNum.numStr2.Length - 1, 1);
            }
        }

        public static void ClaerHandle(bool b = true)
        {
            isRightNum = b;
            ShowNum.numStr1.Clear();
            ShowNum.numStr1.Append("0");

            ShowNum.numStr2.Clear();
            ShowNum.numStr2.Append("0");

            ShowNum.res.Clear();
            ShowNum.res.Append("0");

            isOPerator = false;
        }


        // 运算符输入
        public static void InputOperator(Check check)
        {
            IsOPerator = true;
            inputCheck = check;
        }

        // 运算符处理
        public static float OperatorHandle(Check check)
        { 
            switch (check.data)
            {
                case '+':
                    return float.Parse(ShowNum.numStr1.ToString()) + float.Parse(ShowNum.numStr2.ToString());

                    break;
                case '-':
                    return float.Parse(ShowNum.numStr1.ToString()) - float.Parse(ShowNum.numStr2.ToString());

                    break;
                case '*':
                    return float.Parse(ShowNum.numStr1.ToString()) * float.Parse(ShowNum.numStr2.ToString());

                    break;
                case '/':
                    return float.Parse(ShowNum.numStr1.ToString()) / float.Parse(ShowNum.numStr2.ToString());

                    break;
                default:

                    return -1f;
            }
        }



    }
}
