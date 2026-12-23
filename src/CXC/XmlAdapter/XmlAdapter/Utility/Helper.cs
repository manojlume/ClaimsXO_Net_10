using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CXCSecurity.Source.Implementation;

namespace XmlAdapter.Utility
{
    public static class Helper
    {
        public static string Decrypt(string value)
        {
            Security cxcSecurity = new Security();

            if (!String.IsNullOrEmpty(value))
            {
                value = cxcSecurity.Decrypt(value);
            }
            return value;

        }
    }
}
