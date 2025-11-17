using Common;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shouldly;

namespace System.Security.VerificationException
{
    public class RandomNumberService2Tests
    {
        public enum RandomNumberTestEnum
        {
            ItemOne = 1,
            ItemTwo = 2,
            ItemThree = 3,

            Min = ItemOne,
            Max = ItemThree + 1
        }

        private readonly IRandomNumberService2 _sut;
        private readonly RandomNumberService2 _rand;

        public RandomNumberService2Tests()
        {
            _rand = A.Fake<RandomNumberService2>(_ => _.CallsBaseMethods());
            _sut = _rand;
        }

        [Fact]
        public void Ensure_BuildStimulusList_ReturnsArray_WhenEmptyList()
        {
            var result = _sut.BuildStimulusList(0, RandomNumberTestEnum.Min, RandomNumberTestEnum.Max);
            result.Length.ShouldBe(0);
        }
    }
}
