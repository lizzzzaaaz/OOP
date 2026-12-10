using System;
using System.Collections.Generic;

namespace Lab2_OOP
{
    public class GradeSheetPool
    {
        private readonly Stack<GradeSheet> _pool = new Stack<GradeSheet>();

        public int AvailableCount => _pool.Count;

        public GradeSheetPool(int initialCapacity = 0)
        {
            if (initialCapacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialCapacity));
            }

            for (int i = 0; i < initialCapacity; i++)
            {
                _pool.Push(new GradeSheet());
            }
        }

        public GradeSheet Acquire()
        {
            return _pool.Count > 0 ? _pool.Pop() : new GradeSheet();
        }

        public void Release(GradeSheet sheet)
        {
            if (sheet == null)
            {
                throw new ArgumentNullException(nameof(sheet));
            }

            sheet.Reset();
            _pool.Push(sheet);
        }
    }
}