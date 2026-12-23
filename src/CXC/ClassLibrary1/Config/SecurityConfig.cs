using System;
using System.IO;
using System.Xml;

namespace CXCSecurity.Config
{
    public static class SecurityConfig
    {
        public static readonly string configFile = "config\\Security.xml";
        public static readonly string paramXPath = "Security/RijndaelManaged/";

        static SecurityConfig()
        {
            configFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, configFile);
        }

        public static string GetParam(string paramName)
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
    }
}
