using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_Data_Structures
{
    // This class is used to perform level order traversal on a binary tree.
    // Level order traversal is a breadth-first traversal technique that visits all the nodes at each level of the tree before moving to the next level.
    public class clsLevelOrderTraversal
    {
        public int Value;
        public clsLevelOrderTraversal Left;
        public clsLevelOrderTraversal Right;

        public clsLevelOrderTraversal(int value)
        {
            Value = value;
        }
    }
}
