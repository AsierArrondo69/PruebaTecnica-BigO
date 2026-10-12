using MaxOccupancy;

namespace TestProjectFuertafit
{
    // Test unitarios para la clase BookingAnalyzer
    public class BookingAnalyzerTests
    {
        // Caso del enunciado: tres intervalos solapados que generan un pico claro.
        [Fact]
        public void ExampleCase_ShouldReturnCorrectPeak()
        {
            var result = BookingAnalyzer.MaxOccupancy(new[]
            {
                (9, 12), (10, 13), (11, 14)
            });

            Assert.Equal(3, result.maxOccupancy);
            Assert.Equal(11, result.peakStart);
            Assert.Equal(12, result.peakEnd);
        }

        // Lista vacía: debe devolver ocupación 0 y sin pico.
        [Fact]
        public void EmptyList_ShouldReturnZeroAndNulls()
        {
            var result = BookingAnalyzer.MaxOccupancy(Array.Empty<(int, int)>());

            Assert.Equal(0, result.maxOccupancy);
            Assert.Null(result.peakStart);
            Assert.Null(result.peakEnd);
        }

        // Intervalos que solo se tocan: no deben considerarse solapados.
        [Fact]
        public void TouchingIntervals_ShouldNotOverlap()
        {
            var result = BookingAnalyzer.MaxOccupancy(new[]
            {
                (9,10), (10,11), (11,12)
            });

            Assert.Equal(1, result.maxOccupancy);
            Assert.Equal(9, result.peakStart);
            Assert.Equal(10, result.peakEnd);
        }

        // Muchos intervalos idénticos: comprueba que el algoritmo suma correctamente.
        [Fact]
        public void ManyIntervalsSameTime_ShouldPeakCorrectly()
        {
            var result = BookingAnalyzer.MaxOccupancy(new[]
            {
                (10,20), (10,20), (10,20), (10,20)
            });

            Assert.Equal(4, result.maxOccupancy);
            Assert.Equal(10, result.peakStart);
            Assert.Equal(20, result.peakEnd);
        }

        // Múltiples picos con el mismo máximo: debe devolver el primero.
        [Fact]
        public void MultiplePeaksSameMax_ShouldReturnFirstPeak()
        {
            var result = BookingAnalyzer.MaxOccupancy(new[]
            {
                (9,12), (10,11),
                (13,16), (14,15)
            });

            Assert.Equal(2, result.maxOccupancy);
            Assert.Equal(10, result.peakStart);
            Assert.Equal(11, result.peakEnd);
        }

        // Pico que nunca baja: el final del pico debe ser el último evento.
        [Fact]
        public void PeakNeverDrops_ShouldEndAtLastEvent()
        {
            var result = BookingAnalyzer.MaxOccupancy(new[]
            {
                (9,100), (10,99), (11,98)
            });

            Assert.Equal(3, result.maxOccupancy);
            Assert.Equal(11, result.peakStart);
            Assert.Equal(100, result.peakEnd);
        }
    }


}

