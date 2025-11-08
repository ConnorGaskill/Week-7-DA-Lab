namespace Week_7_Lab

// In an AVL Tree:
// Rotation balances subtrees when one becomes taller than the other.
// It rearranges nodes without breaking the BST structure,
// keeping the tree height logarithmic so that search, insert, and delete
// all stay O(log n) instead of degrading to O(n).

// In a Heap (array-based):
// Heapify enforces the heap property (each parent is less than or equal to its children in a min-heap).
// It reorganizes the array so the smallest element is always at the root,
// allowing O(1) access to the min element and O(log n) insert/delete.

// In the larger structures:
// Rotations keep AVL trees balanced for efficient searching and updates.
// Heapify keeps priority queues ordered for efficient retrieval and insertion.
// Both operations maintain the data structure’s efficiency guarantees (O(log n)).
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AVLTree tree = AVLTree.BuildSkewedTree();

            tree.PrintTree(tree.Root);

            tree.PrintBalanceFactors(tree.Root);

            tree.Root = tree.Rebalance(tree.Root);

            tree.PrintTree(tree.Root);

            tree.PrintBalanceFactors(tree.Root);

            int[] arr = { 4, 10, 3, 5, 1 };

            Console.WriteLine("Before Heapify:");
            Console.WriteLine(string.Join(", ", arr));

            MinHeap heap = new MinHeap();
            heap.Heapify(arr);

            Console.WriteLine("\nAfter Heapify (Min-Heap order):");
            heap.PrintHeapAsTree();
        }
    }
}
