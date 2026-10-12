using MaxOccupancy;

namespace TestProjectFuertafit
{
    public class UnitTest1
    {

        [Fact]
        public void EmptyList_ShouldReturnZeroAndNulls()
        {
            var result = BookingAnalyzer.MaxOccupancy(Array.Empty<(int, int)>());

            Assert.Equal(0, result.maxOccupancy);
            Assert.Null(result.peakStart);
            Assert.Null(result.peakEnd);
        }

    }


}

