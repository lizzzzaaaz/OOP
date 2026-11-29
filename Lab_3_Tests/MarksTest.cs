using System;
using Xunit;
using Lab2_OOP;

namespace Lab_3_Tests
{
    public class MarksTests
    {
        [Theory]
        [InlineData(2)]
        [InlineData(4)]
        [InlineData(5)]
        public void valid_mark_in_range_2_to_5_is_accepted(int validMark)
        {
            var marks = new Marks(null);

            marks.AddMark(validMark);

            Assert.Equal((double)validMark, marks.GetAverage());
        }

        [Theory]
        [InlineData(1)]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(6)]
        public void mark_out_of_range_2_to_5_is_rejected(int invalidMark)
        {
            var marks = new Marks(null);

            Assert.Throws<ArgumentException>(() => marks.AddMark(invalidMark));
        }

        [Fact]
        public void average_of_multiple_marks_is_calculated_correctly()
        {
            var marks = new Marks(new[] { 3, 4, 5 });

            double average = marks.GetAverage();

            Assert.Equal(4.0, average);
        }

        [Fact]
        public void average_of_empty_marks_is_zero()
        {
            var marks = new Marks(Array.Empty<int>());

            double average = marks.GetAverage();

            Assert.Equal(0.0, average);
        }
    }
}