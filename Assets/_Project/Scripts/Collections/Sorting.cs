using System;
using System.Collections.Generic;

namespace IronCaravan.Collections
{
    /// <summary>
    /// Three ways to sort a list. The comparison gives a number below zero when the first item comes first.
    /// Insertion: O(n) when nearly sorted, else O(n squared). Stable, no extra memory.
    /// Merge: always O(n log n). Stable, needs O(n) extra memory.
    /// Quick: O(n log n) on average, O(n squared) at worst. Not stable, no extra memory.
    /// Stable means that items that are equal keep the order they had.
    /// </summary>
    public static class Sorting
    {
        private const int SmallPart = 16; // For so few items insertion sort is faster.

        public static void InsertionSort<T>(List<T> items, Comparison<T> compare) => InsertionSort(items, 0, items.Count - 1, compare);

        public static void MergeSort<T>(List<T> items, Comparison<T> compare) => MergeSort(items, new T[items.Count], 0, items.Count, compare);

        public static void QuickSort<T>(List<T> items, Comparison<T> compare) => QuickSort(items, 0, items.Count - 1, compare);

        private static void InsertionSort<T>(List<T> items, int first, int last, Comparison<T> compare)
        {
            for (int i = first + 1; i <= last; i++)
            {
                T item = items[i];
                int place = i;
                while (place > first && compare(items[place - 1], item) > 0)
                {
                    items[place] = items[place - 1];
                    place--;
                }

                items[place] = item;
            }
        }

        /// <summary>Sorts both halves and then joins them. The end is not included.</summary>
        private static void MergeSort<T>(List<T> items, T[] copy, int start, int end, Comparison<T> compare)
        {
            if (end - start < 2) return;
            int middle = (start + end) / 2;
            MergeSort(items, copy, start, middle, compare);
            MergeSort(items, copy, middle, end, compare);

            for (int i = start; i < end; i++) copy[i] = items[i];
            int left = start, right = middle;
            for (int i = start; i < end; i++)
            {
                // When both are equal the left one goes first. That makes it stable.
                bool takeLeft = right >= end || left < middle && compare(copy[left], copy[right]) <= 0;
                items[i] = takeLeft ? copy[left++] : copy[right++];
            }
        }

        /// <summary>Puts small items left and big items right of a middle value, then does the same with both parts.</summary>
        private static void QuickSort<T>(List<T> items, int first, int last, Comparison<T> compare)
        {
            while (last - first >= SmallPart)
            {
                T pivot = MiddleOfThree(items[first], items[(first + last) / 2], items[last], compare);
                int left = first, right = last;
                while (left <= right)
                {
                    while (compare(items[left], pivot) < 0) left++;
                    while (compare(items[right], pivot) > 0) right--;
                    if (left > right) break;
                    (items[left], items[right]) = (items[right], items[left]);
                    left++;
                    right--;
                }

                // Only the smaller part calls itself again, so the calls never get deep.
                if (right - first < last - left)
                {
                    QuickSort(items, first, right, compare);
                    first = left;
                }
                else
                {
                    QuickSort(items, left, last, compare);
                    last = right;
                }
            }

            InsertionSort(items, first, last, compare);
        }

        private static T MiddleOfThree<T>(T a, T b, T c, Comparison<T> compare)
        {
            if (compare(a, b) > 0) (a, b) = (b, a);
            if (compare(b, c) <= 0) return b;
            return compare(a, c) > 0 ? a : c;
        }
    }
}
