using System;
using System.Collections.Generic;
using System.Text;

namespace MaxOccupancy
{
    /// <summary>
    /// Analiza una colección de intervalos y determina:
    /// - La ocupación máxima simultánea.
    /// - El instante en el que comienza ese pico.
    /// - El instante en el que termina ese pico.
    /// 
    /// Los intervalos se interpretan como semiabiertos: [Start, End)
    /// Esto significa que incluyen Start pero excluyen End.
    /// </summary>
    public static class BookingAnalyzer
    {
        public static (int maxOccupancy, int? peakStart, int? peakEnd) MaxOccupancy(
    IList<(int Start, int End)> bookings)
        {
            if (bookings == null || bookings.Count == 0)
            {
                return (0, null, null);
            }

            List<(int Time, int Delta)> events =
                new List<(int Time, int Delta)>(bookings.Count * 2);

            foreach ((int Start, int End) booking in bookings)
            {
                events.Add((booking.Start, +1));
                events.Add((booking.End, -1));
            }

            events.Sort((a, b) =>
            {
                int compareTime = a.Time.CompareTo(b.Time);
                if (compareTime != 0)
                {
                    return compareTime;
                }

                return a.Delta.CompareTo(b.Delta);
            });

            int currentOccupancy = 0;
            int maxOccupancy = 0;

            int? peakStart = null;
            int? peakEnd = null;

            bool inPeak = false;

            foreach ((int Time, int Delta) evt in events)
            {
                currentOccupancy += evt.Delta;

                if (currentOccupancy > maxOccupancy)
                {
                    maxOccupancy = currentOccupancy;
                    peakStart = evt.Time;
                    peakEnd = null;
                    inPeak = true;
                }
                else if (inPeak && currentOccupancy < maxOccupancy)
                {
                    peakEnd = evt.Time;
                    inPeak = false;
                }
            }

            return (maxOccupancy, peakStart, peakEnd);
        }

    }
}
