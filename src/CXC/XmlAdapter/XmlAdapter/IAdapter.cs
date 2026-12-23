using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XmlAdapter
{
    public  interface IAdapter
    {
         void ConvertToXml(string inputFileNameWithPath, string outputFolder);
    }
}
