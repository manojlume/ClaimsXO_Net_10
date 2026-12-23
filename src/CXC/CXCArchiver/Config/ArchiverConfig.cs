using System;
using System.IO;
using System.Xml;
using CXCSecurity.Source.Implementation;

namespace CXCArchiver.Config
{
    public static class ArchiverConfig
    {
        public static readonly string configFile = "config\\Archiver.xml";
        public static readonly string paramXPath = "Archiver/";

        static ArchiverConfig()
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

            if (node != null && node.FirstChild.GetType() == typeof(System.Xml.XmlText))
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
