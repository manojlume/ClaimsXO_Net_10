using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using CXCSecurity.Source.Implementation;
using System.IO;

namespace CXCNotifier.Config
{
    public static class EmailConfig
    {
        public static readonly string configFile = "config\\Notifier.xml";
        public static readonly string paramXPath = "Notifier/Email/";

        static EmailConfig()
        {
            configFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, configFile);
        }


        public static string getDBParam(string paramName)
        {
            string paramValue = string.Empty;

            paramValue = getParamValueFromConfigDefn(paramName);

            return paramValue;
        }

        private static string getParamValueFromConfigDefn(string paramName)
        {
            string paramValue = string.Empty;

            XmlDocument configDoc = new XmlDocument();
            configDoc.Load(configFile);

            XmlNode paramNode = configDoc.SelectSingleNode(paramXPath + paramName);
            if (paramNode != null)
            {
                paramValue = getNodeTextValue(paramNode);
            }

            return paramValue;
        }

        private static string getNodeTextValue(XmlNode node)
        {
            string textValue = string.Empty;
           
            if (node != null && node.FirstChild != null && (node.FirstChild.GetType() == typeof(System.Xml.XmlText)))
            {
                    XmlText nodeValue = (XmlText)node.FirstChild;
                    textValue = nodeValue.Value;
                 
            }

            return textValue;
        }


        public static string decrypt(string encryptedValue)
        {
            Security cxcSecurity = new Security();
            string decryptedValue = null;

            if (!String.IsNullOrEmpty(encryptedValue))
            {
                decryptedValue = cxcSecurity.Decrypt(encryptedValue);
            }
            return decryptedValue;      

        }

    }
}
