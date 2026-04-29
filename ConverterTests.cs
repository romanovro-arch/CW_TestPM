using System;
using Xunit;
using LabWork;

namespace LabWork.Tests
{
    public class ConverterTests
    {
        [Theory]
        [InlineData(150.5f, 1000)]
        public void Do_Condition1_Returns1000(float x, int expected)
        {
            Assert.Equal(expected, Converter.Do(x));
        }

        [Theory]
        [InlineData(50.5f, 50)]
        [InlineData(99.9f, 99)]
        public void Do_Condition2_ReturnsTruncated(float x, int expected)
        {
            Assert.Equal(expected, Converter.Do(x));
        }

        [Theory]
        [InlineData(-25.5f)]
        public void Do_Condition3_ThrowsArgumentException(float x)
        {
            Assert.Throws<ArgumentException>(() => Converter.Do(x));
        }

        [Theory]
        [InlineData(-75.5f, -80)]
        [InlineData(-99.1f, -104)]
        public void Do_Condition4_ReturnsTruncatedMinus5(float x, int expected)
        {
            Assert.Equal(expected, Converter.Do(x));
        }

        [Theory]
        [InlineData(-150.5f, -2000)]
        public void Do_Condition5_ReturnsMinus2000(float x, int expected)
        {
            Assert.Equal(expected, Converter.Do(x));
        }
    }
}