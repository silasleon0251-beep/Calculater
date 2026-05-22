using System;
using System.Collections.Generic;
using System.Text;
using 计算器.计算器;

namespace 计算器.操作
{
    internal class ConsoleInput : IUpdate
    {
        public Check[,] check;

        int startW = 8;
        int startH = 9;

        // 数组位置
        int col;
        readonly int maxCol;
        int row;
        readonly int maxRow;

        // 选中光标位置
        public Location cursorLocation;

        public ConsoleInput()
        {
            check = new Check[11,9]
                {
                    {null, null, null, null, null, null,null, null, null,},
                    {null, new Check('#', E_CheckType.Symbol, startW + 2, startH + 1), null, new Check('#', E_CheckType.Symbol, startW + 6, startH + 1), null, new SymbolCheck(E_SymbolType.Empty,'C', E_CheckType.Operator, startW + 10, startH + 1),null, new SymbolCheck(E_SymbolType.Delete,'E', E_CheckType.Operator, startW + 14, startH + 1),null },
                    {null, null, null, null, null, null,null, null, null,},
                    {null, new NumCheck('1', E_CheckType.Num, startW + 2, startH + 3), null, new NumCheck('2', E_CheckType.Num, startW + 6, startH + 3), null, new NumCheck('3', E_CheckType.Num, startW + 10, startH + 3),null, new OperatorCheck('+', E_CheckType.Operator, startW + 14, startH + 3),null },
                    {null, null, null, null, null, null,null, null, null,},
                    {null, new NumCheck('4', E_CheckType.Num, startW + 2, startH + 5), null, new NumCheck('5', E_CheckType.Num, startW + 6, startH + 5), null, new NumCheck('6', E_CheckType.Num, startW + 10, startH + 5),null, new OperatorCheck('-', E_CheckType.Operator, startW + 14, startH + 5),null },
                    {null, null, null, null, null, null,null, null, null,},
                    {null, new NumCheck('7', E_CheckType.Num, startW + 2, startH + 7), null, new NumCheck('8', E_CheckType.Num, startW + 6, startH + 7), null, new NumCheck('9', E_CheckType.Num, startW + 10, startH + 7),null, new OperatorCheck('*', E_CheckType.Operator, startW + 14, startH + 7),null },
                    {null, null, null, null, null, null,null, null, null,},
                    {null, new NumCheck('.', E_CheckType.Num, startW + 2, startH + 9), null, new NumCheck('0', E_CheckType.Num, startW + 6, startH + 9), null, new SymbolCheck(E_SymbolType.Equal,'=', E_CheckType.Operator, startW + 10, startH + 9),null, new OperatorCheck('/', E_CheckType.Operator, startW + 14, startH + 9),null },
                    {null, null, null, null, null, null,null, null, null,},
                };

            cursorLocation = new Location(startW + 2 , startH + 1);
            col = 1;
            maxCol = 7;
            row = 1;
            maxRow = 9;

        }

        public void Display()
        {
            // 绘制输入界面
            Console.ForegroundColor = ConsoleColor.Black;
            for (int i = 0; i < check.GetLength(0); i++)
            {
                for (int j = 0; j < check.GetLength(1); j++)
                {
                    if (check[i, j] != null)
                    {
                        Console.SetCursorPosition(startW + j * 2, startH + i);
                        Console.Write(check[i, j].data);
                    }
                    else if(check[i, j] == null && i%2 == 0 && j%2 == 0 && i != 0 && i != 10 && j != 0 && j != 8)
                    {
                        Console.SetCursorPosition(startW + j * 2, startH + i);
                        Console.Write("╋");
                    }
                    else if (check[i, j] == null && i % 2 == 0 && j % 2 != 0 )
                    {
                        Console.SetCursorPosition(startW + j * 2, startH + i);
                        Console.Write("━");
                    }
                    else if (check[i, j] == null && i % 2 != 0 && j % 2 == 0 )
                    {
                        Console.SetCursorPosition(startW + j * 2, startH + i);
                        Console.Write("┃");
                    }
                    else if (check[i, j] == null && i % 2 == 0 && j == 0)
                    {
                        Console.SetCursorPosition(startW + j * 2, startH + i);
                        if(i == 0 && j == 0)
                            Console.Write("┏");
                        else if (i == check.GetLength(0) - 1 && j == 0)
                            Console.Write("┗");
                        else
                            Console.Write("┣");
                    }
                    else if (check[i, j] == null && i % 2 == 0 && j == 8)
                    {
                        Console.SetCursorPosition(startW + j * 2, startH + i);
                        if (i == 0 && j == 8)
                            Console.Write("┓");
                        else if (i == check.GetLength(0) - 1 && j == 8)
                            Console.Write("┛");
                        else
                            Console.Write("┫");
                    }

                    else if (check[i, j] == null && j % 2 == 0 && j != 0 && j != 8)
                    {
                        Console.SetCursorPosition(startW + j * 2, startH + i);
                        if(i == 0)
                            Console.Write("┳");
                        else if(i == check.GetLength(0) - 1)
                            Console.Write("┻");

                    }
                }
            }
        }

        public void Update()
        {

            check[row, col].Select();
            // 监听键盘输入
            switch(Console.ReadKey(true).Key)
            {
                case ConsoleKey.UpArrow:
                    if (row >= 1 )
                    {
                        check[row, col].UnSelect();
                        row -= 2;
                        if(row < 0)
                        {
                            row = maxRow;
                        }
                        
                    }
                    
                    break;
                case ConsoleKey.DownArrow:
                    if (row <= maxRow + 2)
                    {
                        check[row, col].UnSelect();
                        row += 2;
                        if(row ==  maxRow + 2)
                        {
                            row = 1;
                        }
                    }
                    
                    break;
                case ConsoleKey.LeftArrow:
                    if (col >= 1)
                    {
                        check[row, col].UnSelect();
                        col -= 2;
                        if(col < 0)
                        {
                            col = maxCol;
                        }
                    }
                    break;
                case ConsoleKey.RightArrow:
                    if (col <= maxCol + 2)
                    {
                        check[row, col].UnSelect();
                        col += 2;
                        if(col == maxCol + 2)
                        {
                            col = 1;
                        }
                    }
                    break;
                case ConsoleKey.Enter:
                    check[row, col].Using();
                    break;
            }

        }
    }
}
