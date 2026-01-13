using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace day_5_file_management
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = "day 5.txt";
            using (FileStream fs=File.Create(filePath))

            {
                if (File.Exists(filePath))
                {
                    Console.WriteLine("File created successfully:" + filePath);
                }

            }
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("Hello, this is a demo file created today.");
                sw.WriteLine("This file is created to demonstrate file handling in C#.");
            }
        }
    }
}
// creating a file using File.Create() method in default directory


//Writing to the file using StreamWriter class
