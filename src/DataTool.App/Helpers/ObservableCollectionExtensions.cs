using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace DataTool.App.Helpers
{
    internal static class ObservableCollectionExtensions
    {
        /// <summary>
        /// Đưa danh sách về đúng các phần tử và thứ tự của <paramref name="target"/> bằng cách chỉ xoá, thêm, di chuyển
        /// phần tử khác biệt. Dòng không đổi thì giao diện không vẽ lại, nên không nháy.
        /// </summary>
        public static void SyncTo<T>(this ObservableCollection<T> items, IReadOnlyList<T> target)
        {
            var keep = new HashSet<T>(target);
            for (int i = items.Count - 1; i >= 0; i--)
                if (!keep.Contains(items[i])) items.RemoveAt(i);

            for (int i = 0; i < target.Count; i++)
            {
                int current = items.IndexOf(target[i]);
                if (current == i) continue;

                if (current < 0) items.Insert(i, target[i]);
                else if (current == i + 1) items.Move(i, Math.Min(IndexOf(target, items[i]), items.Count - 1)); // dòng tụt xuống: chỉ di chuyển dòng đó
                else items.Move(current, i);
            }
        }

        private static int IndexOf<T>(IReadOnlyList<T> list, T item)
        {
            for (int i = 0; i < list.Count; i++)
                if (EqualityComparer<T>.Default.Equals(list[i], item)) return i;
            return -1;
        }
    }
}
