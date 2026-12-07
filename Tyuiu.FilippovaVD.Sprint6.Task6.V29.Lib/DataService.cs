using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.FilippovaVD.Sprint6.Task6.V29.Lib
{
    public class DataService : ISprint6Task6V29
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);

            char[] delimiters = new char[] { ' ', '\n', '\r', '\n', '.', ',', '!', '?', ';', ':', '-', '"', '\'' };
            string[] words = text.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            string result = "";

            foreach (string word in words)
            {
                if (word.Contains("i")) 
                {
                    result += word + " ";
                }
            }

            return result.Trim();

        }
    }
}