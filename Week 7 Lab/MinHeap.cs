using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_7_Lab
{
    public class MinHeap
    {
        private List<int> heap = new List<int>();

        public void Insert(int val)
        {
            heap.Add(val);
            int i = heap.Count - 1;
            while (i > 0 && heap[(i - 1) / 2] > heap[i])
            {
                (heap[i], heap[(i - 1) / 2]) = (heap[(i - 1) / 2], heap[i]);
                i = (i - 1) / 2;
            }
        }
        public void PrintHeapAsTree()
        {
            int level = 0;
            int itemsOnLevel = 1;
            int count = 0;

            for (int i = 0; i < heap.Count; i++)
            {
                Console.Write(heap[i] + " ");
                count++;

                if (count == itemsOnLevel)
                {
                    Console.WriteLine();
                    level++;
                    itemsOnLevel = (int)Math.Pow(2, level);
                    count = 0;
                }
            }
        }

        public int ExtractMin()
        {
            if (heap.Count == 0) throw new InvalidOperationException("Empty heap");
            int root = heap[0];
            heap[0] = heap[^1];
            heap.RemoveAt(heap.Count - 1);
            Heapify(0);
            return root;
        }

        private void Heapify(int i)
        {
            int smallest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < heap.Count && heap[left] < heap[smallest]) smallest = left;
            if (right < heap.Count && heap[right] < heap[smallest]) smallest = right;

            if (smallest != i)
            {
                (heap[i], heap[smallest]) = (heap[smallest], heap[i]);
                Heapify(smallest);
            }
        }

        public void Heapify(int[] arr)
        {
            heap = arr.ToList();

            for (int i = heap.Count / 2 - 1; i >= 0; i--)
            {
                Heapify(i);
            }
        }
    }

}
