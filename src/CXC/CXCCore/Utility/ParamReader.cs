using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace CXCCore.Utility
{
    public static class ParamReader
    {
        private static readonly string configFolder = "config";

        private static readonly string stateParamConfigFileName = "StateParams.xml";
        private static readonly string stateParamRootTag = "StateParams";
        private static readonly string stateParamDefaultTPA = "Default";
        private static readonly string stateParamDefaultCarrier = "Default";


        private static readonly string alertParamConfigFileName = "AlertParams.xml";
        private static readonly string alertParamRootTag = "AlertParams";


        private static readonly string coreParamConfigFile = "config\\CoreParams.xml";
        private static readonly string coreParamRootTag = "CoreParams";


        private static readonly string executorParamConfigFileName = "Executors.xml";
        private static readonly string executorParamRootTag = "Executors";
        private static readonly string executorParamDefaultTPA = "Default";
        private static readonly string executorParamDefaultCarrier = "Default";



        public static ISet<string> GetAlertParamValues(string tpaId, string carrierId, string stateId, string paramName, bool checkForParam = true)
        {
            IDictionary<string, ISet<string>> paramNameValueMap = GetAlertParams(tpaId, carrierId, stateId);
            if (!checkForParam) // i.e don't error out if param does not exist
            {
                if (paramNameValueMap == null || !paramNameValueMap.ContainsKey(paramName))
                {
                    return null;
                }
            }
            return paramNameValueMap[paramName];
        }


        public static string GetAlertParamValue(string tpaId, string carrierId, string stateId, string paramName, bool checkForParam = true)
        {
            string paramValue = string.Empty;

            ISet<string> paramValuesList = GetAlertParamValues(tpaId, carrierId, stateId, paramName, checkForParam);
            if (paramValuesList != null && paramValuesList.Count > 0)
            {
                paramValue = paramValuesList.First<string>();
            }

            return paramValue;
        }


        public static IDictionary<string, ISet<string>> GetAlertParams(string tpaId, string carrierId, string stateId)
        {
            IDictionary<string, ISet<string>> resultMap = null;

            XmlDocument paramDoc = new XmlDocument();
            paramDoc.Load(System.IO.Path.Combine(configFolder, alertParamConfigFileName));

            XmlNode paramNodesList1 = paramDoc.SelectSingleNode("/" + alertParamRootTag + "/TPA[@Id='" + stateParamDefaultTPA + "']/Carrier[@Id='" + stateParamDefaultCarrier + "']/" + stateId);

            if (paramNodesList1 != null)
            {
                IDictionary<string, ISet<string>> paramValuesMap1 = GetParamValuesMap(paramNodesList1);
                resultMap = paramValuesMap1;
            }

            if (tpaId != null && !tpaId.Equals(executorParamDefaultTPA))
            {
                paramDoc.Load(System.IO.Path.Combine(tpaId, configFolder, alertParamConfigFileName));

                XmlNode paramNodesList2 = paramDoc.SelectSingleNode("/" + alertParamRootTag + "/TPA[@Id='" + tpaId + "']/Carrier[@Id='" + stateParamDefaultCarrier + "']/" + stateId);
                if (paramNodesList2 != null)
                {
                    IDictionary<string, ISet<string>> paramValuesMap2 = GetParamValuesMap(paramNodesList2);
                    resultMap = GetParamValuesMap(resultMap, paramValuesMap2);
                }

                if (carrierId != null && !carrierId.Equals(stateParamDefaultCarrier))
                {
                    XmlNode paramNodesList3 = paramDoc.SelectSingleNode("/" + alertParamRootTag + "/TPA[@Id='" + tpaId + "']/Carrier[@Id='" + carrierId + "']/" + stateId);
                    if (paramNodesList3 != null)
                    {
                        IDictionary<string, ISet<string>> paramValuesMap3 = GetParamValuesMap(paramNodesList3);
                        resultMap = GetParamValuesMap(resultMap, paramValuesMap3);
                    }
                }

            }

            return resultMap;
        }

        
        public static ISet<string> GetStateParamValues(string tpaId, string carrierId, string stateId, string paramName, bool checkForParam=true)
        {
            IDictionary<string, ISet<string>> paramNameValueMap = GetStateParams(tpaId, carrierId, stateId);
            if (!checkForParam) // i.e don't error out if param does not exist
            {
                if (paramNameValueMap==null || !paramNameValueMap.ContainsKey(paramName))
                {
                    return null;
                }
            }
            return paramNameValueMap[paramName];
        }

        
        public static string GetStateParamValue(string tpaId, string carrierId, string stateId, string paramName, bool checkForParam = true)
        {
            string paramValue = string.Empty;

            ISet<string> paramValuesList = GetStateParamValues(tpaId, carrierId, stateId, paramName, checkForParam);
            if (paramValuesList!=null && paramValuesList.Count>0)
            {
                paramValue = paramValuesList.First<string>();
            }

            return paramValue;
        }

        
        public static IDictionary<string, ISet<string>> GetStateParams(string tpaId, string carrierId, string stateId)
        {
            IDictionary<string, ISet<string>>  resultMap=null;

            XmlDocument paramDoc = new XmlDocument();
            paramDoc.Load(System.IO.Path.Combine(configFolder, stateParamConfigFileName));

            XmlNode paramNodesList1 = paramDoc.SelectSingleNode("/" + stateParamRootTag + "/TPA[@Id='" + stateParamDefaultTPA + "']/Carrier[@Id='" + stateParamDefaultCarrier + "']/" + stateId);

            if (paramNodesList1 != null)
            {
                IDictionary<string, ISet<string>> paramValuesMap1 = GetParamValuesMap(paramNodesList1);
                resultMap = paramValuesMap1;
            }

            if (tpaId!=null && !tpaId.Equals(executorParamDefaultTPA))
            {
                paramDoc.Load(System.IO.Path.Combine(tpaId,configFolder, stateParamConfigFileName));

                XmlNode paramNodesList2 = paramDoc.SelectSingleNode("/" + stateParamRootTag + "/TPA[@Id='" + tpaId + "']/Carrier[@Id='" + stateParamDefaultCarrier  +  "']/" + stateId);
                if (paramNodesList2 != null)
                {
                    IDictionary<string, ISet<string>> paramValuesMap2 = GetParamValuesMap(paramNodesList2);
                    resultMap = GetParamValuesMap(resultMap, paramValuesMap2);
                }

                if (carrierId != null && !carrierId.Equals(stateParamDefaultCarrier))
                {
                    XmlNode paramNodesList3 = paramDoc.SelectSingleNode("/" + stateParamRootTag + "/TPA[@Id='" + tpaId + "']/Carrier[@Id='" + carrierId + "']/" + stateId);
                    if (paramNodesList3 != null)
                    {
                        IDictionary<string, ISet<string>> paramValuesMap3 = GetParamValuesMap(paramNodesList3);
                        resultMap = GetParamValuesMap(resultMap, paramValuesMap3);
                    }
                }
                
            }

            return resultMap;
        }

        
        public static ISet<string> GetCoreParamValues(string paramCategory, string paramName, bool checkForParam=true)
        {
            IDictionary<string, ISet<string>> paramNameValueMap = GetCoreParams(paramCategory);
            if (!checkForParam) // i.e don't error out if param does not exist
            {
                if (paramNameValueMap == null || !paramNameValueMap.ContainsKey(paramName))
                {
                    return null;
                }
            }
            return paramNameValueMap[paramName];
        }


        public static string GetCoreParamValue(string paramCategory, string paramName, bool checkForParam=true)
        {
            string paramValue = string.Empty;
                        
            ISet<string> paramValuesList = GetCoreParamValues(paramCategory, paramName, checkForParam);
            if (paramValuesList != null && paramValuesList.Count > 0)
            {
                paramValue = paramValuesList.First<string>();
            }
            return paramValue;
            
        }


        public static IDictionary<string, ISet<string>> GetCoreParams(string paramCategory)
        {
            XmlDocument paramDoc = new XmlDocument();
            paramDoc.Load(coreParamConfigFile);

            XmlNode paramNodesList = paramDoc.SelectSingleNode("/" + coreParamRootTag + "/" + paramCategory);

            return GetParamValuesMap(paramNodesList);
        }

        
        public static ISet<string> GetExecutorParamValues(string tpaId, string carrierId,string cycleStateId, bool checkForParam = true)
        {
            IDictionary<string, ISet<string>> paramNameValueMap = GetExecutorParams(tpaId,carrierId);
            if (!checkForParam) 
            {
                if (paramNameValueMap == null || !paramNameValueMap.ContainsKey(cycleStateId))
                {
                    return null;
                }
            }
            return paramNameValueMap[cycleStateId];
        }


        public static string GetExecutorParamValue(string tpaId, string carrierId, string cycleStateId, bool checkForParam = true)
        {
            string paramValue = string.Empty;

            ISet<string> paramValuesList = GetExecutorParamValues(tpaId, carrierId,cycleStateId, checkForParam);
            if (paramValuesList != null && paramValuesList.Count > 0)
            {
                paramValue = paramValuesList.First<string>();
            }

            return paramValue;
        }


        public static IDictionary<string, ISet<string>> GetExecutorParams(string tpaId, string carrierId=null)
        {
            IDictionary<string, ISet<string>> resultMap = null;
            XmlDocument paramDoc = new XmlDocument();
            paramDoc.Load(System.IO.Path.Combine(configFolder, executorParamConfigFileName));


            XmlNode paramNodesList1 = paramDoc.SelectSingleNode("/" + executorParamRootTag + "/TPA[@Id='" + executorParamDefaultTPA + "']/Carrier/State");
            IDictionary<string, ISet<string>> paramValuesMap1 = GetParamValuesMap(paramNodesList1);
            resultMap = paramValuesMap1;

            if (tpaId!=null && !tpaId.Equals(executorParamDefaultTPA))
            {
                paramDoc.Load(System.IO.Path.Combine(tpaId,configFolder, executorParamConfigFileName));

                XmlNode paramNodesList2 = paramDoc.SelectSingleNode("/" + executorParamRootTag + "/TPA[@Id='" + tpaId + "']/Carrier[@Id='" + executorParamDefaultCarrier + "']/State");
                if (paramNodesList2 != null)
                {
                    IDictionary<string, ISet<string>> paramValuesMap2 = GetParamValuesMap(paramNodesList2);
                    resultMap = GetParamValuesMap(resultMap, paramValuesMap2);
                }

                if (carrierId != null && !carrierId.Equals(executorParamDefaultCarrier))
                {
                    XmlNode paramNodesList3 = paramDoc.SelectSingleNode("/" + executorParamRootTag + "/TPA[@Id='" + tpaId + "']/Carrier[@Id='" +carrierId +"']/State");
                    if (paramNodesList3 != null)
                    {
                        IDictionary<string, ISet<string>> paramValuesMap3 = GetParamValuesMap(paramNodesList3);
                        resultMap = GetParamValuesMap(resultMap, paramValuesMap3);
                    }
                }
            }

            return resultMap;
        }

        
        private static IDictionary<string, ISet<string>> GetParamValuesMap(IDictionary<string, ISet<string>> paramValuesMap1, IDictionary<string, ISet<string>> paramValuesMap2)
        {
            if (paramValuesMap1 == null)
            {
                paramValuesMap1= new Dictionary<string, ISet<string>>();
            }

            if (paramValuesMap2 != null)
            {
                foreach (string key in paramValuesMap2.Keys)
                {
                    paramValuesMap1[key] = paramValuesMap2[key];
                }
            }

            return paramValuesMap1;
        }


        private static IDictionary<string, ISet<string>> GetParamValuesMap(XmlNode paramNodesList)
        {
            IDictionary<string, ISet<string>> stateParamsMap = new Dictionary<string, ISet<string>>();

            ISet<string> paramNames = new HashSet<string>();
            foreach (XmlNode paramNode in paramNodesList.ChildNodes.Cast<XmlNode>().Where(c => c.NodeType == XmlNodeType.Element))
            {
                paramNames.Add(paramNode.Name);
            }

            foreach (string paramName in paramNames)
            {
                ISet<string> paramValues = new HashSet<string>();

                XmlNodeList paramNodes = paramNodesList.SelectNodes(paramName);

                foreach (XmlNode paramNode in paramNodes)
                {
                    string paramValue = GetNodeTextValue(paramNode);
                    if (!string.IsNullOrEmpty(paramValue))
                    {
                        paramValues.Add(paramValue);
                    }
                }

                stateParamsMap.Add(paramName, paramValues);
            }

            return stateParamsMap;
        }


        public static string GetNodeTextValue(XmlNode node)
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
