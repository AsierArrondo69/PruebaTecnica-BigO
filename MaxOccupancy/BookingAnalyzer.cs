using System;
using System.Collections.Generic;
using System.Text;

namespace MaxOccupancy
{
    public static class BookingAnalyzer
    {
        public static (int maxOccupancy, int? peakStart, int? peakEnd) MaxOccupancy(
          IList<(int Start, int End)> bookings)
        {
            int max = 0;
            int? peakStart = null;
            int? peakEnd = null;

            return (max, peakStart, peakEnd);
        }
    }
}
