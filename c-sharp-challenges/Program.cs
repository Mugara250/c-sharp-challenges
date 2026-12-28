
using c_sharp_challenges._16_12_2026;

Console.WriteLine("Hello, world");

var uniqueNumbers = new UniqueNumbers().GetUniqueNumbers(new List<int>([ 5, 3, 5, 2, 3, 1 ]));
foreach (var uniqueNumber in uniqueNumbers)
{
    Console.WriteLine(uniqueNumber);
}
