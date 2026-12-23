using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CXCSecurity.Source.Implementation;

namespace DecryptStdOut
{
    class Program
    {
        static void Main(string[] args)
        {
            Security cxcSecurity = new CXCSecurity.Source.Implementation.Security();
            string inputValue = Console.ReadLine();
            string decryptedValue = "";
            if (!String.IsNullOrEmpty(inputValue) && inputValue.Length>1)
            {
                inputValue = inputValue.Trim();
                if (inputValue[0].Equals('%') && inputValue[inputValue.Length - 1].Equals('%'))
                {
                    inputValue = "";
                }
                else
                {
                    if (inputValue[0].Equals('\"') && inputValue[inputValue.Length - 1].Equals('\"'))
                    {
                        inputValue = inputValue.Substring(1, inputValue.Length - 2);
                        inputValue = inputValue.Trim();
                    }
                }
                
                decryptedValue = cxcSecurity.Decrypt(inputValue);
            }
            Console.Write(decryptedValue);
        }



    }
}
