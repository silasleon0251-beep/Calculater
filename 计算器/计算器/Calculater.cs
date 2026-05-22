using System;
using System.Collections.Generic;
using System.Text;
using 计算器.操作;
using 计算器.显示;

namespace 计算器.计算器
{
    internal class Calculater
    {
        public static readonly int h;
        public static readonly int w;
        public ConsoleInput consoleInput;
        public ShowNum show;
        public BorderLine borderLine;


        static Calculater() 
        {
            // 初始化窗口大小
            h = 30;
            w = 60;
            Console.CursorVisible = false;
            Console.SetWindowSize(w, h);
            Console.SetBufferSize(w+10, h+10);
            // 设置背景颜色和前景颜色
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

        }

        public Calculater()
        {
            // 初始化显示组件
            borderLine = new BorderLine();
            show = new ShowNum();

            // 初始化输入组件
            consoleInput = new ConsoleInput();
            consoleInput.Display();
        }

        /// <summary>
        /// 程序循环
        /// </summary>
        public void Run()
        {
            
            while (true)
            {
                show.Update();
                consoleInput.Update();
                
            }

        }

    }
}
