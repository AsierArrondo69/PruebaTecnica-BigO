# Analysis

## Summary
This project computes the **maximum simultaneous occupancy** and the **time window** where that maximum is reached from a list of bookings represented as `(Start, End)` intervals. Intervals are treated as **semi-open** `[Start, End)` meaning they include `Start` and exclude `End`. The solution is implemented in C# and tested with xUnit.

## Algorithm
1. **Event transformation**  
   Convert each booking `(Start, End)` into two events: entry `(Time = Start, Delta = +1)` and exit `(Time = End, Delta = -1)`.

2. **Sort events**  
   Sort events by `Time` ascending. For equal `Time`, process exits (`Delta = -1`) before entries (`Delta = +1`) to enforce semi-open semantics and avoid counting touching intervals as overlapping.

3. **Sweep line**  
   Iterate events in order and maintain `currentOccupancy += Delta`.  
   - When `currentOccupancy > maxOccupancy` record a new peak with `peakStart = Time` and update `maxOccupancy`.  
   - When currently in a peak and `currentOccupancy < maxOccupancy` record `peakEnd = Time`.  
   The reported peak window is `[peakStart, peakEnd)`.

## Complexity
- **Time complexity:** \(O(n \log n)\) where \(n\) is the number of bookings because we create \(2n\) events and sort them, then sweep in linear time.  
- **Space complexity:** \(O(n)\) for the events list.

## Worst cases and Edge cases
- **Many overlapping intervals**: sorting dominates; memory holds \(2n\) events.  
- **All intervals identical**: occupancy counters can grow to \(n\) but complexity remains \(O(n \log n)\).  
- **Highly fragmented timestamps**: many distinct times increase sorting work but remain within \(O(n \log n)\).  
- **Invalid intervals**: current implementation assumes `Start < End`; if inputs may be malformed add validation to ignore or reject them.  
- **Large inputs**: for extremely large \(n\) memory for \(2n\) events may be a bottleneck; consider external sorting or streaming.  
- **Integer overflow**: if timestamps can exceed `int` range switch to `long`.  
The test suite covers the most relevant edge cases: empty input, touching intervals, identical intervals, multiple peaks, unordered input, and peak drop scenarios.

## Design decisions
- **Semi-open intervals `[Start, End)`** chosen to match scheduling conventions and the requirement that touching intervals do not overlap.  
- **Event ordering exits before entries at same time** enforces semi-open semantics and avoids off-by-one overlap errors.  
- **Definition of peakEnd** is the first instant when occupancy drops below the maximum so the peak window is `[peakStart, peakEnd)`. This definition is consistent and testable.  
- **Return shape** is `(maxOccupancy, peakStart, peakEnd)` with nullable `peakStart` and `peakEnd` to represent empty input.  
- **Multiple peaks with same maximum**: return the first peak where the maximum is reached to keep behavior deterministic and simple.

## Reproduction and Use of AI
- **How to reproduce**  
  1. Place files in the structure `src/MaxOccupancy/BookingAnalyzer.cs` and `tests/MaxOccupancy.Tests/BookingAnalyzerTests.cs`.  
  2. Run tests with:
  ```bash
  dotnet restore
  dotnet test
  ```

- **Use of AI**  
  - **What I used AI for:** drafting and iterating test cases, refining edge case reasoning, and producing initial README and ANALYSIS drafts.  
  - **What I did myself:** implemented and reviewed all production code, adjusted tests, validated behavior, and prepared the final explanations.  
  - **Honesty note:** every line of submitted code and every test can be explained and justified without AI assistance.