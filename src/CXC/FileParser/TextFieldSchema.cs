using System;
using System.Xml;

namespace WhaysSoftware.Utilities.FileParsers
{
    /// <summary>
    /// 1. Added a property to allow client to specify whether input file contains Header Row (By Geetha on 11/15/2010) either 
    ///    directly or via the xml schema file
    /// 
    /// </summary>
	internal class TextFieldSchema
	{
		private string m_FilePath = "";
		private string m_TableName = "TEXTDATA";
		private char m_Delimeter = ',';
		private char m_QuoteCharacter = '\"';
        private char m_PrefixCharacter = '\''; //Added/Modified by Geetha on 06/28/2012
        private string m_DateFormat = null; //Added/Modified by Geetha on 12/27/2012, 01/03/2012
        


        #region - Added/Modified by Geetha on 11/15/2010
        private bool m_hasHeaderRow = false;
        #endregion - Added/Modified by Geetha on 11/15/2010


        #region - Added/Modified by Geetha on 05/17/2011
        private bool m_hasTrailerRow = false;
        #endregion - Added/Modified by Geetha on 05/17/2011


        #region - Added/Modified by Geetha on 10/08/2012
        private int m_NoOfTopDataRowsToSkip = 0;
        #endregion - Added/Modified by Geetha on 10/08/2012


        private bool m_RemoveAllQuotes = false;

        #region - Added/Modified by Geetha on 05/07/2020
        private bool m_SkipAndContinueToNextRowOnError = false;
        private int m_SkipOnErrorThreshold = 20;
        #endregion - Added/Modified by Geetha on 05/07/2020

        private FileFormat m_FileFormat = FileFormat.Delimited;
		private TextFieldCollection m_TextFields = null;

		public TextFieldSchema()
		{
		
		}

		public TextFieldSchema(string filePath)
		{
			m_FilePath = filePath;
			ParseSchema();
		}

		private void ParseSchema()
		{
			m_TextFields = new TextFieldCollection();

			XmlDocument doc = new XmlDocument();
			doc.Load(m_FilePath);
			
			XmlNodeList lst = doc.GetElementsByTagName("Table"); //Added/Modified by Geetha on 03/01/2011

			if(lst.Count == 0)
				throw new XmlException("Could not locate the 'Table' node." + Environment.NewLine + 
					"The Schema is case sensitive.");

			if(lst.Count > 1)
				throw new XmlException("There are multiple 'Table' nodes." + Environment.NewLine + 
					"There can be only one 'Table' node.");

			XmlNode tableNode = lst[0];

			foreach(XmlAttribute attribute in tableNode.Attributes)
			{
				switch(attribute.Name.ToLower())
				{
					case "name":
						m_TableName = attribute.Value;
						break;
					case "fileformat":
						m_FileFormat = (FileFormat)Enum.Parse(typeof(FileFormat), attribute.Value);
						break;
					case "delimiter":
						m_Delimeter = attribute.Value[0];
						break;
					case "quotecharacter":
						m_QuoteCharacter = attribute.Value[0];
						break;
                    #region - Added/Modified by Geetha on 06/28/2012
                    case "prefixcharacter":
                        m_PrefixCharacter = attribute.Value[0];
                        break;
                    #endregion - Added/Modified by Geetha on 06/28/2012
                    #region - Added/Modified by Geetha on 11/15/2010
                    case "hasheaderrow":
                        m_hasHeaderRow = Convert.ToBoolean(attribute.Value);
                        break;
                    #endregion - Added/Modified by Geetha on 11/15/2010
                    #region - Added/Modified by Geetha on 05/17/2011
                    case "hastrailerrow":
                        m_hasTrailerRow = Convert.ToBoolean(attribute.Value);
                        break;
                    #endregion - Added/Modified by Geetha on 05/17/2011
                    #region - Added/Modified by Geetha on 03/15/2011
                    case "justification":
                        break;
                    #endregion - Added/Modified by Geetha on 03/15/2011
                    #region - Added/Modified by Geetha on 12/27/2012
                    case "dateformat":
                        m_DateFormat = attribute.Value;
                        break;
                    #endregion - Added/Modified by Geetha on 12/27/2012
                    #region - Added/Modified by Geetha on 10/08/2012
                    case "nooftopdatarowstoskip":
                        m_NoOfTopDataRowsToSkip = Convert.ToInt16(attribute.Value);
                        break;
                    #endregion - Added/Modified by Geetha on 10/08/2012

                    case "removeallquotes":
                        m_RemoveAllQuotes = Convert.ToBoolean(attribute.Value);
                        break;
                    #region - Added/Modified by Geetha on 05/07/2020
                    case "skipandcontinuetonextrowonerror":
                        m_SkipAndContinueToNextRowOnError = Convert.ToBoolean(attribute.Value);
                        break;
                    case "skiponerrorthreshold":
                        m_SkipOnErrorThreshold = Convert.ToInt16(attribute.Value);
                        break;
                    #endregion - Added/Modified by Geetha on 05/07/2020
                    default:
						throw new NotSupportedException("The attribute '" + attribute.Name + "' is not supported.");
				}
			}

            lst = doc.GetElementsByTagName("Field"); //Added/Modified by Geetha on 03/01/2011
			TextField field;
			string name = "";
			TypeCode datatype;
			bool quoted = false;
            bool prefixed = false;
			int length = 0;
            bool isRequired = false; //Added/Modified by Geetha on 05/26/2020
			foreach(XmlNode node in lst)
			{
				name = "";
				datatype = TypeCode.String;
				quoted = false;
                prefixed = false;
				length = 0;
                isRequired = false; //Added/Modified by Geetha on 05/26/2020
				foreach(XmlAttribute fattribute in node.Attributes)
				{
					switch(fattribute.Name.ToLower())
					{
						case "name":  
							name = fattribute.Value;
							break;
                        case "datatype": 
							datatype = (TypeCode)Enum.Parse(typeof(TypeCode), fattribute.Value);
							break;
                        case "quoted": 
							quoted = Boolean.Parse(fattribute.Value);
							break;
                        #region - Added/Modified by Geetha on 06/28/2012
                        case "prefixed":
                            prefixed = Boolean.Parse(fattribute.Value);
                            break;
                        #endregion - Added/Modified by Geetha on 06/28/2012
                        case "length": 
							length = Int32.Parse(fattribute.Value);
							break;
                        #region - Added/Modified by Geetha on 03/15/2011
                        case "justification":
                            break;
                        #endregion - Added/Modified by Geetha on 03/15/2011
                        #region - Added/Modified by Geetha on 11/01/2012
                        case "numberastext":
                            break;
                        #endregion - Added/Modified by Geetha on  11/01/2012
                        #region - Added/Modified by Geetha on 12/26/2012
                        case "addleadingzeros":
                            break;
                        case "addleadingzerosifnotempty":
                            break;
                        #endregion - Added/Modified by Geetha on 12/26/2012
                        #region - Added/Modified by Geetha on 05/26/2020
                        case "isrequired":
                            isRequired = Boolean.Parse(fattribute.Value);
                            break;
                        #endregion - Added/Modified by Geetha on 05/26/2020
                        default:
							throw new NotSupportedException("The attribute '" + fattribute.Name + "' is not supported.");
					}
				}

				if(name.Trim().Length == 0)
					throw new ArgumentException("The attribute 'Name' cannot be blank");
				
				if(m_FileFormat == FileFormat.FixedWidth && length <= 0)
					throw new ArgumentOutOfRangeException("A 'Length' attribute > 0 must be specified for all fields in a fixed width file.");

                if (m_FileFormat == FileFormat.FixedWidth)
                {
                    //field = new TextField(name, datatype, length, m_DateFormat); //Added/Modified by Geetha on 12/27/2012
                    field = new TextField(name, datatype, length, m_DateFormat, isRequired); //Added/Modified by Geetha on 05/26/2020
                }
                else
                {
                    //field = new TextField(name, datatype, quoted, prefixed, m_DateFormat); //Added/Modified by Geetha on 12/27/2012
                    field = new TextField(name, datatype, quoted, prefixed, m_DateFormat, isRequired); //Added/Modified by Geetha on 05/26/2020
                }

				m_TextFields.Add(field);
			}
		}

		public string FilePath
		{
			get{return m_FilePath;}
			set
			{
				m_FilePath = value;
				ParseSchema();
			}
		}

		public string TableName
		{
			get{return m_TableName;}
			set{m_TableName = value;}
		}

		public char Delimeter
		{
			get{return m_Delimeter;}
			set{m_Delimeter = value;}
		}

        public char QuoteCharacter
		{
			get{return m_QuoteCharacter;}
			set{m_QuoteCharacter = value;}
		}
        
        #region - Added/Modified by Geetha on 06/28/2012
        public char PrefixCharacter
        {
            get { return m_PrefixCharacter; }
            set { m_PrefixCharacter = value; }
        }
        #endregion - Added/Modified by Geetha on 06/28/2012


        #region - Added/Modified by Geetha on 12/27/2012
        public string DateFormat
        {
            get { return m_DateFormat; }
            set { m_DateFormat = value; }
        }
        #endregion - Added/Modified by Geetha on 12/27/2012


        #region - Added/Modified by Geetha on 11/15/2010
        public bool HasHeaderRow
        {
            get { return m_hasHeaderRow; }
            set { m_hasHeaderRow = value; }
        }
        #endregion - Added/Modified by Geetha on 11/15/2010


        #region - Added/Modified by Geetha on 05/17/2011
        public bool HasTrailerRow
        {
            get { return m_hasTrailerRow; }
            set { m_hasTrailerRow = value; }
        }
        #endregion - Added/Modified by Geetha on 05/17/2011

        
        #region - Added/Modified by Geetha on 10/08/2012
        public int NoOfTopDataRowsToSkip
        {
            get { return m_NoOfTopDataRowsToSkip; }
            set { m_NoOfTopDataRowsToSkip = value; }
        }
        #endregion - Added/Modified by Geetha on 10/08/2012


		#region - Added/Modified by Geetha on 09/18/2019
        
        public bool RemoveAllQuotes
        {
            get { return m_RemoveAllQuotes; }
            set { m_RemoveAllQuotes = value; }
        }
		#endregion - Added/Modified by Geetha on 09/18/2019

        
        #region - Added/Modified by Geetha on 05/07/2020
        public bool SkipAndContinueToNextRowOnError
        {
            get { return m_SkipAndContinueToNextRowOnError; }
            set { m_SkipAndContinueToNextRowOnError = value; }
        }


        public int SkipOnErrorThreshold
        {
            get { return m_SkipOnErrorThreshold; }
            set { m_SkipOnErrorThreshold = value; }
        }
        #endregion - Added/Modified by Geetha on 05/07/2020

        public FileFormat FileFormat
		{
			get{return m_FileFormat;}
			set{m_FileFormat = value;}
		}

		public TextFieldCollection TextFields
		{
			get{return m_TextFields;}
			set{m_TextFields = value;}
		}
	}
}
