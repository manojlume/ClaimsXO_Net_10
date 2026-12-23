using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Xml;


namespace CXCFileWriter
{
    public static class FileWriter
    {
        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, IDictionary<int, Hashtable> htblPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {

            XmlDocument layoutDoc = new XmlDocument();
            layoutDoc.Load(layoutFileNameWithPath);
            XmlNode rootNode = layoutDoc.DocumentElement;
            XmlAttribute fileFormatAttr = rootNode.Attributes[Constants.ATTR_FILE_FORMAT];
            string fileFormat = fileFormatAttr.Value.ToUpper();


            if (fileFormat.Equals(Constants.FILE_FORMAT_XML))
            {
                XmlWriter.Write(layoutFileNameWithPath, outputFileNameWithPath, htblPayload, htblHeader, htblTrailer);
            }
            else if (fileFormat.Equals(Constants.FILE_FORMAT_TEXT_FIXED_WIDTH))
            {
                FixedLengthWriter.Write(layoutFileNameWithPath, outputFileNameWithPath, htblPayload, htblHeader, htblTrailer);
            }
            else if (fileFormat.Equals(Constants.FILE_FORMAT_TEXT_DELIMITED))
            {
                DelimitedWriter.Write( layoutFileNameWithPath, outputFileNameWithPath, htblPayload, htblHeader, htblTrailer);
            }
            else
            {

                throw new ApplicationException(Constants.MSG_INVALID_FILE_FORMAT + ": " + fileFormat);
            }
        }


        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {

            XmlDocument layoutDoc = new XmlDocument();
            layoutDoc.Load(layoutFileNameWithPath);
            XmlNode rootNode = layoutDoc.DocumentElement;
            XmlAttribute fileFormatAttr = rootNode.Attributes[Constants.ATTR_FILE_FORMAT];
            string fileFormat = fileFormatAttr.Value.ToUpper();


            if (fileFormat.Equals(Constants.FILE_FORMAT_XML))
            {
                throw new ApplicationException(Constants.MSG_NOT_YET_IMPLEMENTED + ": " + fileFormat);
            }
            else if (fileFormat.Equals(Constants.FILE_FORMAT_TEXT_FIXED_WIDTH))
            {
                FixedLengthWriter.Write(layoutFileNameWithPath, outputFileNameWithPath, dtPayload, htblHeader, htblTrailer);

            }
            else if (fileFormat.Equals(Constants.FILE_FORMAT_TEXT_ALG))
            {
                ALGWriter.Write(layoutFileNameWithPath, outputFileNameWithPath, dtPayload, htblHeader);

            }
            else if (fileFormat.Equals(Constants.FILE_FORMAT_TEXT_WEX_HEALTH))
            {
                WexHealthWriter.Write(layoutFileNameWithPath, outputFileNameWithPath, dtPayload, htblHeader);

            }
            else if (fileFormat.Equals(Constants.FILE_FORMAT_TEXT_DELIMITED))
            {
                DelimitedWriter.Write(layoutFileNameWithPath, outputFileNameWithPath, dtPayload, htblHeader, htblTrailer);

            }
            else
            {
                throw new ApplicationException(Constants.MSG_INVALID_FILE_FORMAT + ": " + fileFormat);
            }
        }

        
        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, DataTable[] dtPayloads, Hashtable htblHeader = null)
        {
            XmlDocument layoutDoc = new XmlDocument();
            layoutDoc.Load(layoutFileNameWithPath);
            XmlNode rootNode = layoutDoc.DocumentElement;
            XmlAttribute fileFormatAttr = rootNode.Attributes[Constants.ATTR_FILE_FORMAT];
            string fileFormat = fileFormatAttr.Value.ToUpper();


            if (fileFormat.ToUpper().Equals(Constants.FILE_FORMAT_TEXT_ALG))
            {
                ALGWriter.Write(layoutFileNameWithPath, outputFileNameWithPath, dtPayloads, htblHeader);
            }
            else if (fileFormat.Equals(Constants.FILE_FORMAT_TEXT_WEX_HEALTH))
            {
                WexHealthWriter.Write(layoutFileNameWithPath, outputFileNameWithPath, dtPayloads, htblHeader);
            }
            else if (fileFormat.Equals(Constants.FILE_FORMAT_TEXT_DELIMITED)) //note: header and trailer are part of payloads. htblHeader is therefore not used.
            {
                DelimitedWriter.Write(layoutFileNameWithPath, outputFileNameWithPath, dtPayloads);
            }
            else if (fileFormat.Equals(Constants.FILE_FORMAT_TEXT_FIXED_WIDTH))  //note: header and trailer are part of payloads. htblHeader is therefore not used.
            {
                FixedLengthWriter.Write(layoutFileNameWithPath, outputFileNameWithPath, dtPayloads);
            }
            else
            {
                throw new ApplicationException(Constants.MSG_NOT_YET_IMPLEMENTED);
            }
        }

        
        public static void Write(string fileFormat, string fileStructure, string fileStyle, string outputFileNameWithPath, DataTable dtPayload, IDictionary<string, string> options)
        {

            if (fileFormat.ToUpper().Equals(Constants.FILE_FORMAT_XML) && fileStructure.ToUpper().Equals(Constants.FILE_STRUCTURE_LH1) && fileStyle.ToUpper().Equals(Constants.FILE_STYLE_STD))
            {
                LH1Writer.Write(outputFileNameWithPath, dtPayload, options);
            }
            else
            {
                throw new ApplicationException(Constants.MSG_NOT_YET_IMPLEMENTED);
            }
        }


        public static void Write(string fileFormat, string outputFileNameWithPath, PaymentAdvice paymentAdvice)
        {

            if (fileFormat.ToUpper().Equals(Constants.FILE_FORMAT_EDI_835))
            {
                EDI835Writer.Write(outputFileNameWithPath, paymentAdvice);
            }
            else
            {
                throw new ApplicationException(Constants.MSG_NOT_YET_IMPLEMENTED + ": " + fileFormat);
            }

        }

    }
}
