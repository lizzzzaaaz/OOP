using System;
using Xunit;
using Lab2_OOP;

namespace Lab_3_Tests
{
    public class MarksTests
    {
        [Theory]
        [InlineData(2)] // допустимая нижняя граница
        [InlineData(5)] // допустимая верхняя граница
        public void Допустимые_оценки_добавляются(int validMark)
        {
            var marks = new Marks(null);

            marks.AddMark(validMark);

            Assert.Equal(validMark, marks.GetAverage());
        }

        [Theory]
        [InlineData(1)] // недопустимая нижняя граница
        [InlineData(6)] // недопустимая верхняя граница
        public void Оценки_вне_диапазона_отклоняются(int invalidMark)
        {
            var marks = new Marks(new[] { 4 });

            Assert.Throws<ArgumentException>(() => marks.AddMark(invalidMark));
        }

        [Fact]
        public void Средний_балл_без_оценок_равен_нулю()
        {
            var marks = new Marks(null);

            Assert.Equal(0.0, marks.GetAverage());
        }

        [Fact]
        public void Средний_балл_считается_корректно()
        {
            var marks = new Marks(new[] { 5, 4, 3 });

            Assert.Equal(4.0, marks.GetAverage());
        }
    }
}