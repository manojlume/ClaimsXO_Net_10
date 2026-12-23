using System;
using System.IO;
using System.Xml;
using CXCSecurity.Source.Implementation;

namespace CXCDataAccess.Config
{
    public static class DBConfig
    {
        public static readonly string configFile = "config\\DataAccess.xml";
        public static readonly string paramXPath = "DataAccess/DBParams/";

        static DBConfig()
        {
            configFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, configFile);
        }

        public static string GetDBParam(string paramName)
        {
            string paramValue = string.Empty;

            paramValue = GetParamValueFromConfigDefn(paramName);

            return paramValue;
        }

        private static string GetParamValueFromConfigDefn(string paramName)
        {
            string paramValue = string.Empty;

            XmlDocument configDoc = new XmlDocument();
            configDoc.Load(configFile);

            XmlNode paramNode = configDoc.SelectSingleNode(paramXPath + paramName);

            paramValue = GetNodeTextValue(paramNode);

            return paramValue;
        }

        private static string GetNodeTextValue(XmlNode node)
        {
            string textValue = string.Empty;

            if (node != null && node.FirstChild!=null && (node.FirstChild.GetType() == typeof(System.Xml.XmlText)))
            {                
                    XmlText nodeValue = (XmlText)node.FirstChild;
                    textValue = nodeValue.Value;
               
            }

            return textValue;
        }

        public static string Decrypt(string encryptedValue)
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
