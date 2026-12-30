using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_Data_Structures
{
    public class clsBinarySearchTree<T> where T : IComparable<T>
    {
        public clsNode<T> Root { get; private set; }
        public clsBinarySearchTree()
        {
            Root = null;
        }
        public void Insert(T value)
        {
            Root = Insert(Root, value);
        }
        private clsNode<T> Insert(clsNode<T> node, T value)
        {
            if (node == null)
            {
                return new clsNode<T>(value);
            }

            if (value.CompareTo(node.Value) < 0)
            {
                node.Left = Insert(node.Left, value);
            }
            else if (value.CompareTo(node.Value) > 0)
            {
                node.Right = Insert(node.Right, value);
            }

            return node;
        }
        public void PrintTree()
        {
            PrintTree(Root, 0);
        }
        private void PrintTree(clsNode<T> node, int space)
        {
            if (node == null)
                return;

            space += 5;

            // Print Right subtree first
            PrintTree(node.Right, space);

            Console.WriteLine();

            for (int i = 5; i < space; i++)
                Console.Write(" ");

            Console.WriteLine(node.Value);

            // Print Left subtree
            PrintTree(node.Left, space);
        }
        //private int CountNodes(clsNode<T> node)
        //{
        //    if (node == null)
        //        return 0;

        //    return 1 + CountNodes(node.Left) + CountNodes(node.Right);
        //}
        public bool Search(T value)
        {
            return Search(Root, value) != null;
        }
        private clsNode<T> Search(clsNode<T> node , T value)
        {
            if (node == null)
                return null;

            if (node.Value.Equals(value))
                return node;

            if (value.CompareTo(node.Value) < 0)
                return Search(node.Left, value);
            else
                return Search(node.Right, value);
        }

    }
}
