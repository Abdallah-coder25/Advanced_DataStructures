using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_Data_Structures
{
    public class clsNode<T> where T : IComparable<T>
    {
        public T Value { get; set; }
        public clsNode<T> Left { get; set; }
        public clsNode<T> Right { get; set; }
        public clsNode(T value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }
}
