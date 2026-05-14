using System.Collections.Generic;
using System.Globalization;

namespace LAB19
{
    public class VowelAnalysisResult
    {
        public int TotalCount { get; set; }

        public Dictionary<char, int> Counts { get; set; }

        public VowelAnalysisResult()
        {
            Counts = new Dictionary<char, int>();
        }
    }

    public static class VowelAnalyzer
    {
        private static readonly char[] Vowels =
        {
            'а', 'е', 'є', 'и', 'і', 'ї', 'о', 'у', 'ю', 'я',
            'a', 'e', 'i', 'o', 'u', 'y'
        };

        private static readonly HashSet<char> VowelSet = new HashSet<char>(Vowels);

        public static char[] GetVowels()
        {
            return Vowels;
        }

        public static VowelAnalysisResult Analyze(string input)
        {
            if (input == null)
            {
                input = string.Empty;
            }

            VowelAnalysisResult result = new VowelAnalysisResult();

            foreach (char vowel in Vowels)
            {
                result.Counts[vowel] = 0;
            }

            string lowerInput = input.ToLowerInvariant();

            TextElementEnumerator enumerator = StringInfo.GetTextElementEnumerator(lowerInput);

            while (enumerator.MoveNext())
            {
                string textElement = enumerator.GetTextElement();

                if (textElement.Length == 1)
                {
                    char currentChar = textElement[0];

                    if (VowelSet.Contains(currentChar))
                    {
                        result.TotalCount++;
                        result.Counts[currentChar]++;
                    }
                }
            }

            return result;
        }
    }
}