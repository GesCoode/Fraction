using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Input first line
        long IncomingLines;
        string InputLine = Console.ReadLine();
        List<string> TempInputLine = InputLine.Split().ToList(); 
        IncomingLines = long.Parse(TempInputLine[0]);
        
        // Input fractions
        List<(long Teller, long Noemer)> Fractions = new List<(long Teller, long Noemer)>();

        for (int i = 0; i < IncomingLines; i++)
        {
            string SecondInput = Console.ReadLine();
            string[] Parts = SecondInput.Split('/');
            long Teller = long.Parse(Parts[0]);
            long Noemer = long.Parse(Parts[1].Split()[0]);
            Fractions.Add((Teller, Noemer));
        }

        // Calculate the correct rows
        List<(long Teller, long Noemer)> SortedByTeller = MergeSort(Fractions, 1);
        List<(long Teller, long Noemer)> SortedByNoemer = MergeSort(Fractions, 2);
        List<(long Teller, long Noemer)> SortedByValue = MergeSort(Fractions, 3);

        // Reverse the Noemer list
        List<(long Teller, long Noemer)> SortedByNoemerMirrored = SortedByNoemer.AsEnumerable().Reverse().ToList();
        
        // Transform the list to columns and write the result
        WriteResult(SortedByTeller, SortedByNoemerMirrored, SortedByValue, IncomingLines);
    }
    
    static List<(long Teller, long Noemer)> MergeSort(List<(long Teller, long Noemer)> Input, int Mode)
    {
        if (Input.Count <= 1)
        {
            return Input;
        }

        int Center = Input.Count / 2;
        List<(long Teller, long Noemer)> Left = Input.GetRange(0, Center);
        List<(long Teller, long Noemer)> Right = Input.GetRange(Center, Input.Count - Center);

        Left = MergeSort(Left, Mode);
        Right = MergeSort(Right, Mode);

        return Merge(Left, Right, Mode);
    }

    static List<(long Teller, long Noemer)> Merge(List<(long Teller, long Noemer)> Left, List<(long Teller, long Noemer)> Right, int Mode)
    {
        List<(long Teller, long Noemer)> Result = new List<(long Teller, long Noemer)>();
        int i = 0, j = 0;

        while (i < Left.Count && j < Right.Count)
        {
            bool Cond;
            switch (Mode)
            {
                case 1: // Sort by Teller
                    Cond = Left[i].Teller <= Right[j].Teller;
                    break;
                case 2: // Sort by Noemer
                    Cond = Left[i].Noemer < Right[j].Noemer;
                    break;
                case 3: // Sort by fraction value
                    Cond = (Left[i].Teller * Right[j].Noemer) <= (Right[j].Teller * Left[i].Noemer);
                    break;
                default:
                    Cond = false;
                    break;
            }

            if (Cond)
            {
                Result.Add(Left[i]);
                i++;
            }
            else
            {
                Result.Add(Right[j]);
                j++;
            }
        }

        while (i < Left.Count)
        {
            Result.Add(Left[i]);
            i++;
        }

        while (j < Right.Count)
        {
            Result.Add(Right[j]);
            j++;
        }

        return Result;
    }

    public static void WriteResult(List<(long Teller, long Noemer)> One, List<(long Teller, long Noemer)> Two, List<(long Teller, long Noemer)> Three, long ColumnLength)
    {
        Console.WriteLine(ColumnLength);
        for (int i = 0; i < ColumnLength; i++)
        {
            string Column = $"{One[i].Teller}/{One[i].Noemer} {Two[i].Teller}/{Two[i].Noemer} {Three[i].Teller}/{Three[i].Noemer}";
            Console.WriteLine(Column);
        }
    }
}
