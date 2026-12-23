using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace CXCFileWriter
{
    public class XmlWriter
    {

        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, IDictionary<int, Hashtable> htblPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;
            XmlSettings settings = GetSettings(layout);

            XmlDocument outputDoc = new XmlDocument();
            XmlDeclaration xdec = outputDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            outputDoc.AppendChild(xdec);

            XmlNode rootNode = outputDoc.CreateElement(settings.RootNodeName);
            outputDoc.AppendChild(rootNode);

            AddHeaderNode(htblHeader, rootNode, settings);

            AddPayloadNode(layout, htblPayload, rootNode, settings);

            AddTrailerNode(htblTrailer, rootNode, settings);

            outputDoc.Save(outputFileNameWithPath);
        }


        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, IDictionary<int, Hashtable> htblPayload,  XmlSettings settings, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            XmlDocument outputDoc = new XmlDocument();
            XmlDeclaration xdec = outputDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            outputDoc.AppendChild(xdec);

            XmlNode rootNode = outputDoc.CreateElement(settings.RootNodeName);
            outputDoc.AppendChild(rootNode);

            AddHeaderNode(htblHeader, rootNode, settings);

            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;
            AddPayloadNode(layout, htblPayload, rootNode, settings);

            AddTrailerNode(htblTrailer, rootNode, settings);

            outputDoc.Save(outputFileNameWithPath);
        }


        private static void AddHeaderNode(Hashtable htblHeader, XmlNode rootNode, XmlSettings settings)
        {
            if (settings.IncludeHeader && htblHeader != null)
            {
                XmlDocument xmlDoc = rootNode.OwnerDocument;
                XmlNode headerNode = xmlDoc.CreateElement(settings.HeaderNodeName);
                rootNode.AppendChild(headerNode);

                foreach (string curKey in htblHeader.Keys)
                {
                    string value = Convert.ToString(htblHeader[curKey]);
                    XmlNode headerChildNode = xmlDoc.CreateElement(curKey);
                    XmlText recordValue = xmlDoc.CreateTextNode(value);
                    headerChildNode.AppendChild(recordValue);
                    headerNode.AppendChild(headerChildNode);
                }
            }
        }


        private static void AddPayloadNode(System.Xml.Linq.XElement layout, IDictionary<int, Hashtable> htblPayload, XmlNode rootNode, XmlSettings settings)
        {
            var positions = from c in layout.Descendants(Constants.NODE_FIELD)
                            select new
                            {
                                Name = c.Attribute(Constants.ATTR_NAME).Value
                            };

                  

            XmlDocument xmlDoc = rootNode.OwnerDocument;
            XmlNode payloadNode = xmlDoc.CreateElement(settings.PayloadGroupNodeName);
            rootNode.AppendChild(payloadNode);

            

            foreach (int curRowId in htblPayload.Keys)
            {
                XmlElement filterNode = xmlDoc.CreateElement(settings.PayloadItemNodeName);
                payloadNode.AppendChild(filterNode);

                Hashtable htblDataRow = (Hashtable)htblPayload[curRowId];
                foreach (var p in positions)
                {
                    string fieldValue = null;
                    if (htblDataRow.ContainsKey(p.Name))
                    {
                        fieldValue = Convert.ToString(htblDataRow[p.Name]);
                        if (!String.IsNullOrEmpty(fieldValue))
                        {
                            XmlElement filterChildNode = xmlDoc.CreateElement(p.Name);
                            filterNode.AppendChild(filterChildNode);

                            filterChildNode.AppendChild(xmlDoc.CreateTextNode(fieldValue));
                        }
                    }
                }

               
            }
        }


        private static XmlSettings GetSettings(System.Xml.Linq.XElement layout)
        {
            

            var meta = new
            {
                RootNodeName = layout.Attribute(Constants.ATTR_ROOT_NODE) == null ? null : layout.Attribute(Constants.ATTR_ROOT_NODE).Value,
                HeaderNodeName = layout.Attribute(Constants.ATTR_HEADER_NODE) == null ? null : layout.Attribute(Constants.ATTR_HEADER_NODE).Value,
                TrailerNodeName = layout.Attribute(Constants.ATTR_TRAILER_NODE) == null ? null : layout.Attribute(Constants.ATTR_TRAILER_NODE).Value,
                PayloadGroupNodeName = layout.Attribute(Constants.ATTR_PAYLOAD_GROUP_NODE) == null ? null : layout.Attribute(Constants.ATTR_PAYLOAD_GROUP_NODE).Value,
                PayloadNodeName = layout.Attribute(Constants.ATTR_PAYLOAD_NODE) == null ? null : layout.Attribute(Constants.ATTR_PAYLOAD_NODE).Value,
                IncludeHeader = layout.Attribute(Constants.ATTR_HAS_HEADER_ROW) == null ? null : layout.Attribute(Constants.ATTR_HAS_HEADER_ROW).Value,
                IncludeTrailer = layout.Attribute(Constants.ATTR_HAS_TRAILER_ROW) == null ? null : layout.Attribute(Constants.ATTR_HAS_TRAILER_ROW).Value

            };
          


            XmlSettings settings = new XmlSettings();
            settings.RootNodeName = meta.RootNodeName;
            settings.HeaderNodeName = meta.HeaderNodeName;
            settings.TrailerNodeName = meta.TrailerNodeName;
            settings.PayloadGroupNodeName = meta.PayloadGroupNodeName;
            settings.PayloadItemNodeName = meta.PayloadNodeName;
            settings.IncludeHeader = Convert.ToBoolean(meta.IncludeHeader);
            settings.IncludeTrailer = Convert.ToBoolean(meta.IncludeTrailer);

            if (String.IsNullOrEmpty(settings.PayloadGroupNodeName) || String.IsNullOrEmpty(settings.PayloadItemNodeName))
            {
                throw new Exception(Constants.MSG_MISSING_ATTR_PAYLOAD);
            }


            if (settings.IncludeHeader == true && String.IsNullOrEmpty(settings.HeaderNodeName))
            {
                throw new Exception(Constants.MSG_MISSING_ATTR_HEADER); ;
            }

            if (settings.IncludeTrailer == true && String.IsNullOrEmpty(settings.TrailerNodeName))
            {
                throw new Exception(Constants.MSG_MISSING_ATTR_TRAILER);
            }

            return settings;

        }


        private static void AddTrailerNode(Hashtable htblTrailer, XmlNode rootNode, XmlSettings settings)
        {
            if (settings.IncludeTrailer && htblTrailer != null)
            {
                XmlDocument xmlDoc = rootNode.OwnerDocument;
                XmlNode trailerNode = xmlDoc.CreateElement(settings.TrailerNodeName);
                rootNode.AppendChild(trailerNode);

                foreach (string curKey in htblTrailer.Keys)
                {
                    string value = Convert.ToString(htblTrailer[curKey]);
                    XmlNode headerChildNode = xmlDoc.CreateElement(curKey);
                    XmlText recordValue = xmlDoc.CreateTextNode(value);
                    headerChildNode.AppendChild(recordValue);
                    trailerNode.AppendChild(headerChildNode);
                }
            }
        }


        public class XmlSettings
        {
            public string RootNodeName { get; set; }
            public string HeaderNodeName { get; set; }
            public string TrailerNodeName { get; set; }
            public string PayloadGroupNodeName { get; set; }
            public string PayloadItemNodeName { get; set; }

            public bool IncludeHeader { get; set; }
            public bool IncludeTrailer { get; set; }

        }
    }
}
