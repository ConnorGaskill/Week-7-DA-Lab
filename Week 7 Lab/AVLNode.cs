using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_7_Lab
{
    public class AVLNode
    {
        public int Key;
        public AVLNode? Left;
        public AVLNode? Right;
        public int Height;
        public AVLNode(int key)
        {
            Key = key;
            Height = 1;
        }
    }

    public class AVLTree
    {
        public AVLNode? Root;

        private int Height(AVLNode? node)
        {
            if (node == null)
                return 0;
            return 1 + Math.Max(Height(node.Left), Height(node.Right));
        }
        public int BalanceFactor(AVLNode? node) => node == null ? 0 : Height(node.Left) - Height(node.Right);

        // Utility method for printing tree with balance factors
        public void PrintTree(AVLNode? node, string indent = "", bool isLeft = true)
        {
            if (node == null) return;
            Console.WriteLine(indent + (isLeft ? "L-- " : "R-- ")
                              + node.Key + $" (BF={BalanceFactor(node)})");
            PrintTree(node.Left, indent + "   ", true);
            PrintTree(node.Right, indent + "   ", false);
        }
        public void PrintBalanceFactors(AVLNode? node)
        {
            if (node == null) return;

            // Print balance factor for current node
            Console.WriteLine($"Node {node.Key}: Balance Factor = {BalanceFactor(node)}");

            // Recursively print for left and right subtrees
            PrintBalanceFactors(node.Left);
            PrintBalanceFactors(node.Right);
        }
        private AVLNode RotateRight(AVLNode y)
        {
            AVLNode x = y.Left!;
            AVLNode T2 = x.Right;
            x.Right = y;
            y.Left = T2;
            y.Height = Math.Max(Height(y.Left), Height(y.Right)) + 1;
            x.Height = Math.Max(Height(x.Left), Height(x.Right)) + 1;
            return x;
        }

        private AVLNode RotateLeft(AVLNode x)
        {
            AVLNode y = x.Right!;
            AVLNode T2 = y.Left;
            y.Left = x;
            x.Right = T2;
            x.Height = Math.Max(Height(x.Left), Height(x.Right)) + 1;
            y.Height = Math.Max(Height(y.Left), Height(y.Right)) + 1;
            return y;
        }
        public AVLNode InsertBalanced(AVLNode? node, int key)
        {
            if (node == null) return new AVLNode(key);

            if (key < node.Key)
                node.Left = InsertBalanced(node.Left, key);
            else if (key > node.Key)
                node.Right = InsertBalanced(node.Right, key);

            node.Height = 1 + Math.Max(Height(node.Left), Height(node.Right));
            int balance = BalanceFactor(node);

            // LL
            if (balance > 1 && key < node.Left!.Key)
                return RotateRight(node);

            // RR
            if (balance < -1 && key > node.Right!.Key)
                return RotateLeft(node);

            // LR
            if (balance > 1 && key > node.Left!.Key)
            {
                node.Left = RotateLeft(node.Left!);
                return RotateRight(node);
            }

            // RL
            if (balance < -1 && key < node.Right!.Key)
            {
                node.Right = RotateRight(node.Right!);
                return RotateLeft(node);
            }

            return node;
        }
        public AVLNode? Rebalance(AVLNode? node)
        {
            if (node == null) return null;

            // Recurse to bottom
            node.Left = Rebalance(node.Left);
            node.Right = Rebalance(node.Right);

            // Recalculate height properly
            node.Height = 1 + Math.Max(Height(node.Left), Height(node.Right));

            int balance = BalanceFactor(node);

            // Left heavy (LL or LR)
            if (balance > 1)
            {
                if (BalanceFactor(node.Left) < 0)
                    node.Left = RotateLeft(node.Left!);
                return RotateRight(node);
            }

            // Right heavy (RR or RL)
            if (balance < -1)
            {
                if (BalanceFactor(node.Right) > 0)
                    node.Right = RotateRight(node.Right!);
                return RotateLeft(node);
            }

            return node;
        }


        public static AVLTree BuildSkewedTree()
        {
            AVLTree tree = new AVLTree();

            // Build right-skewed tree manually
            tree.Root = new AVLNode(10);
            tree.Root.Right = new AVLNode(20);
            tree.Root.Right.Right = new AVLNode(30);

            // Update heights manually (bottom-up)
            tree.Root.Right.Right.Height = 1;
            tree.Root.Right.Height = 1 + Math.Max(tree.Height(tree.Root.Right.Left), tree.Height(tree.Root.Right.Right));
            tree.Root.Height = 1 + Math.Max(tree.Height(tree.Root.Left), tree.Height(tree.Root.Right));

            return tree;
        }
    }
}
