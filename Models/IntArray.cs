using System;
using System.Linq;

namespace Sem3Pract5.Models
{
    public class IntArray
    {
        private short count;
        private int[] items;

        public short Count
        {
            get { return count; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException("Некорректное значение размера массива");
                count = value;
            }
        }

        public int[] Items
        {
            get { return items; }
            private set { items = value; }
        }

        public int Sum => Items.Sum();

        public bool AllEven => Items.All(x => x % 2 == 0);

        public IntArray(int[] _array)
        {
            if (_array == null)
                throw new ArgumentNullException(nameof(_array));
            if (_array.Length > short.MaxValue)
                throw new ArgumentException("Размер массива превышает максимально допустимый");

            Items = _array;
            Count = (short)_array.Length;
        }

        public override string ToString()
        {
            return $"[{string.Join(", ", Items)}] (Элементов: {Count}, Сумма: {Sum})";
        }

        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new IndexOutOfRangeException($"Индекс {index} вне диапазона [0, {Count - 1}]");
                return Items[index];
            }
            set
            {
                if (index < 0 || index >= Count)
                    throw new IndexOutOfRangeException($"Индекс {index} вне диапазона [0, {Count - 1}]");
                Items[index] = value;
            }
        }

        public bool Contains(int value)
        {
            return Items.Contains(value);
        }
    }
}
