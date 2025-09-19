using System;
class Program
{
    static void Main()
    {
        Console.Write("Skriv en text: ");
        string inputText = Console.ReadLine();

        long sumTotal = 0;

        int pos = 0;
        while (pos < inputText.Length)
        {

            if (!char.IsDigit(inputText[pos])) { pos++; continue; }

            // Segment 
            int delsträng = pos;
            while (delsträng < inputText.Length && char.IsDigit(inputText[delsträng]))
                delsträng++;

            // tal som börjar och slutar på samma siffra
            for (int leftIdx = pos; leftIdx < delsträng; leftIdx++)
            {
                char edgeDigit = inputText[leftIdx];

                for (int rightIdx = leftIdx + 1; rightIdx < delsträng; rightIdx++)
                {
                    if (inputText[rightIdx] != edgeDigit) continue;

                    bool edgeFoundInside = false;
                    for (int insidePtr = leftIdx + 1; insidePtr <= rightIdx - 1; insidePtr++)
                    {
                        if (inputText[insidePtr] == edgeDigit) { edgeFoundInside = true; break; }
                    }
                    if (edgeFoundInside) continue;
                    // farg
                    Console.ResetColor();
                    Console.Write(inputText.Substring(0, leftIdx));
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write(inputText.Substring(leftIdx, rightIdx - leftIdx + 1));
                    Console.ResetColor();
                    if (rightIdx + 1 < inputText.Length) Console.Write(inputText.Substring(rightIdx + 1));
                    Console.WriteLine();

                    // Addera ihop
                    string chunk = inputText.Substring(leftIdx, rightIdx - leftIdx + 1);
                    if (long.TryParse(chunk, out long value)) sumTotal += value;
                }
            }


            pos = delsträng;
        }

        Console.WriteLine();
        Console.WriteLine("Total : " + sumTotal);
        Console.ResetColor();
    }
}
