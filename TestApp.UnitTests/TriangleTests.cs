using System;
using System.Text;

namespace TestApp
{
    public class Triangle
    {
        public string PrintTriangle(int size)
        {
            StringBuilder sb = new StringBuilder();

            for (int row = 1; row <= size; row++)
            {
                for (int col = 1; col <= row; col++)
                {
                    sb.Append(col);
                    if (col < row)
                        sb.Append(" ");
                }
                sb.Append(Environment.NewLine);
            }

            for (int row = size - 1; row >= 1; row--)
            {
                for (int col = 1; col <= row; col++)
                {
                    sb.Append(col);
                    if (col < row)
                        sb.Append(" ");
                }
                sb.Append(Environment.NewLine);
            }

            return sb.ToString().TrimEnd();
        }
    }
}