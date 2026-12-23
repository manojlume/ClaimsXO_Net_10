using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace XmlAdapter
{
    public static class ParamReader
    {
        private static readonly string paramConfigFile = "config\\Params.xml";
        private static readonly string paramRootTag = "Params";

    
       
        public static ISet<string> getCoreParamValues(string paramCategory, string paramName)
        {
            IDictionary<string, ISet<string>> paramNameValueMap = getCoreParams(paramCategory);

            return paramNameValueMap[paramName];
        }

        public static string getCoreParamValue(string paramCategory, string paramName)
        {
            string paramValue = string.Empty;

            paramValue = getCoreParamValues(paramCategory, paramName).First<string>();

            return paramValue;
        }

        public static IDictionary<string, ISet<string>> getCoreParams(string paramCategory)
        {
            XmlDocument paramDoc = new XmlDocument();
            paramDoc.Load(paramConfigFile);

            XmlNode paramNodesList = paramDoc.SelectSingleNode("/" + paramRootTag + "/" + paramCategory);

            return getParamValuesMap(paramNodesList);
        }

        private static IDictionary<string, ISet<string>> getParamValuesMap(XmlNode paramNodesList)
        {
            IDictionary<string, ISet<string>> stateParamsMap = new Dictionary<string, ISet<string>>();

            ISet<string> paramNames = new HashSet<string>();
            foreach (XmlNode paramNode in paramNodesList.ChildNodes)
            {
                paramNames.Add(paramNode.Name);
            }

            foreach (string paramName in paramNames)
            {
                ISet<string> paramValues = new HashSet<string>();

                XmlNodeList paramNodes = paramNodesList.SelectNodes(paramName);

                foreach (XmlNode paramNode in paramNodes)
                {
                    string paramValue = getNodeTextValue(paramNode);
                    if (!string.IsNullOrEmpty(paramValue))
                    {
                        paramValues.Add(paramValue);
                    }
                }

                stateParamsMap.Add(paramName, paramValues);
            }

            return stateParamsMap;
        }

        public static string getNodeTextValue(XmlNode node)
        {
            string textValue = string.Empty;

            if (node != null && node.FirstChild != null)
            {
                if (node.FirstChild.GetType() == typeof(System.Xml.XmlText))
                {
                    XmlText nodeValue = (XmlText)node.FirstChild;
                    textValue = nodeValue.Value;
                }
            }

            return textValue;
        }

    }
}
