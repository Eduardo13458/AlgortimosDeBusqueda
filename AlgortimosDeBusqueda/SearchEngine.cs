using System;
using System.Collections.Generic;

namespace SearchExercises
{
    public static class SearchEngine
    {
        // TOOL 1: Linear Search (For unsorted lists)
        public static T FindItemLinear<T>(T[] items, T target) where T : IComparable
        {
            foreach (var item in items)
            {
                if (item.CompareTo(target) == 0) return item;
            }
            throw new KeyNotFoundException("Item not found.");
        }

        // TOOL 2: Binary Search (For sorted IDs/Numbers)
        public static int FindIndexBinary(int[] sortedIds, int targetId)
        {
            int left = 0;
            int right = sortedIds.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (sortedIds[mid] == targetId) return mid;

                if (sortedIds[mid] < targetId) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }

        // TOOL 3: Interpolation Search (For uniform sensor data)
        public static int FindPositionInterpolation(int[] sortedData, int targetValue)
        {
            int low = 0;
            int high = sortedData.Length - 1;

            while (low <= high && targetValue >= sortedData[low] && targetValue <= sortedData[high])
            {
                if (low == high) return sortedData[low] == targetValue ? low : -1;

                int position = low + (((high - low) * (targetValue - sortedData[low])) /
                               (sortedData[high] - sortedData[low]));

                if (sortedData[position] == targetValue) return position;

                if (sortedData[position] < targetValue) low = position + 1;
                else high = position - 1;
            }
            return -1;
        }
    }
}