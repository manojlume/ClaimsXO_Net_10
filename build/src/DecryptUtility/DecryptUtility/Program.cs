using CXCSecurity.Source.Implementation;
using System;
using System.IO;

namespace DecryptUtility
{
    internal class Program
    {
        public Program()
        {
        }

        private static void Main(string[] args)
        {
            if (args == null)
            {
                Console.WriteLine("args is null"); // Check for null array
            }
            else
            {
                
                Security security = new Security();

                var outputFolderLocation = AppDomain.CurrentDomain.BaseDirectory + "Output.txt";
                //Assembly.GetEntryAssembly().Location;


                TextWriter streamWriter = new StreamWriter(outputFolderLocation);

                try
                {
                    streamWriter.WriteLine(security.Decrypt(args[0]));
                }
                finally
                {
                    streamWriter.Close();
                }
            }
           
        }
    }
}
