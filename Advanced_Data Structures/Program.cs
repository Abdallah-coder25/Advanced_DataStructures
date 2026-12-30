namespace Advanced_Data_Structures
{
    public class Program
    {
        static void PrintResultOfLinearShearch()
        {
            int[] arr = { 100, 90, 109, 56 };
            int index = clsLinearSearch.Search(arr, 109);
            if (index != -1)
            {
                Console.WriteLine($"\nLinear Search:\nElement found at index: {index}");
            }
            else
            {
                Console.WriteLine("\nLinear Search:\nElement not found in the array.");
            }
        }
        static void PrintResultOfBinarySearch()
        {
             int[] arr = { 90, 100, 110, 120 , 130 , 140 };
            int number = clsBinarySearch.Search(arr, 110);
            if(number != -1)
                Console.WriteLine($"\nBinary Search:\nElement found at index: {number}");
            else
                Console.WriteLine("\nBinary Search:\nElement not found in the array.");
        }
        static void PrintResultOfBubbleSort()
        {
            int[] arr = { 100, 90, 109, 56 };
            int[] sortedArr = (int[])clsBubbleSort.Sort(arr);
            Console.WriteLine("\nBubble sort:\nSorted array: " + string.Join(", ", sortedArr));
        }
        static void PrintResultOfSelectionSort()
        {
            int[] arr = { 10, 30, 1, 500 , 2 };
            int[] sortedArr = (int[])clsSelectionSort.Sort(arr);
            Console.WriteLine("\nSelection sort:\nSorted array: " + string.Join(", ", sortedArr));
        }
        static void PrintResultOfInsertionSort()
        {
            int[] arr = { 10, 3, 15, 1, 9, 2 };
            int[] sortedArr = (int[])clsInsertionSort.Sort(arr);
            Console.WriteLine("\nInsertion sort:\nSorrted arr: " + string.Join(", ", sortedArr));
        }
        static void LevelOrderTraversal(clsLevelOrderTraversal root)
        {
            if (root == null)
                return;
            Queue<clsLevelOrderTraversal> queue = new Queue<clsLevelOrderTraversal>();
            queue.Enqueue(root);
            while(queue.Count > 0)
            {
                clsLevelOrderTraversal currentNode = queue.Dequeue();
                Console.WriteLine(currentNode.Value + "");
                if (currentNode.Left != null)
                    queue.Enqueue(currentNode.Left);
                if (currentNode.Right != null)
                    queue.Enqueue(currentNode.Right);
            }
        }
        static void PrintResultOfLevelOrderTraversal()
        {
            clsLevelOrderTraversal root = new clsLevelOrderTraversal(1);
            root.Left = new clsLevelOrderTraversal(2);
            root.Right = new clsLevelOrderTraversal(3);
            root.Left.Left = new clsLevelOrderTraversal(4);
            root.Left.Right = new clsLevelOrderTraversal(5);
            root.Right.Left = new clsLevelOrderTraversal(6);
            root.Right.Right = new clsLevelOrderTraversal(7);
            Console.WriteLine("\nLevel Order Traversal:");
            LevelOrderTraversal(root);
        }
        static void PrintResultOfBinarySearchTree()
        {
            clsBinarySearchTree<int> bst = new clsBinarySearchTree<int>();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(70);
            bst.Insert(20);
            bst.Insert(40);
            bst.Insert(60);
            bst.Insert(80);
            Console.WriteLine("\nBinary Search Tree:");
            bst.PrintTree();

            Console.WriteLine("100 is excist? "+ bst.Search(100));

        }
        static void PrintResultOfAVLTree()
        {
            clsAVLNode avlTree = new clsAVLNode(10);
            int[] values = { 10, 20, 30, 40, 50, 25 };
            foreach (var value in values)
            {
                Console.WriteLine($"Inserting {value} into the AVL tree.");
                avlTree.Insert(value);
                avlTree.PrintTree();
                Console.WriteLine("\n-------------------------------------------------\n");
            }
            avlTree.Delete(30);
            Console.WriteLine("\nAfter Deletion.\n");

            avlTree.PrintTree();
        }
        static void PrintResultOfRedBlackTree()
        {
          clsRedBlackTree rbTree = new clsRedBlackTree();

          int[] values = { 10, 20, 30, 15, 25, 35, 5, 19 };
          foreach (var value in values)
          {
              Console.WriteLine($"Inserting {value} to the tree\n");
              rbTree.Insert(value);
              rbTree.PrintTree();
              Console.WriteLine("\n--------------------------------\n");
          }
        }
        static void Main(string[] args)
        {
            //  PrintResultOfLinearShearch();
            //  PrintResultOfBinarySearch();
            //  PrintResultOfBubbleSort();
            //  PrintResultOfSelectionSort();
            //  PrintResultOfInsertionSort();
            //  PrintResultOfLevelOrderTraversal();
            //  PrintResultOfBinarySearchTree();
            //  PrintResultOfAVLTree();
            //  PrintResultOfRedBlackTree();
            Console.ReadKey();
        }
    }
}
