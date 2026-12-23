using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Text;


namespace WhaysSoftware.Utilities.FileParsers
{
	public delegate void RecordFoundHandler(ref int CurrentLineNumber, TextFieldCollection TextFields);
	public delegate void RecordFailedHandler(ref int CurrentLineNumber, string LineText, string ErrorMessage, ref bool Continue);

    /// <summary>
    /// 1. Added code in ParseFile() and ParseToDataTable() method to skip the first row if input file contains header row
    /// 
    /// </summary>
	public class TextFieldParser
	{
		/// <summary>
		/// Raised once for each record found in the file.
		/// </summary>
		public event RecordFoundHandler RecordFound;

		/// <summary>
		/// Raised when an error occurs on a record
		/// </summary>
		public event RecordFailedHandler RecordFailed;

        #region - Added/Modified by Geetha on 05/07/2020
        private const string ERROR_CODE_ROW_LENGTH = "ROWLENGTH";
        private const string ERROR_CODE_DATE_FORMAT = "DATEFORMAT";
        private const string ERROR_CODE_AMOUNT_FORMAT = "AMTFORMAT";
        private const string ERROR_CODE_COLUMN_COUNT = "COLUMNCOUNT";
        private const string ERROR_CODE_PARSE = "PARSE";
        private const string ERROR_CODE_MISSING_DATE = "NODATE"; //Added/Modified by Geetha on 05/26/2020

        private const string ERROR_STRING_FOR_THRESHOLD = "Error threshold reached. Skipping file.";

        private const string ERROR_FILE_SUFFIX = "_ErrorLines";
        private const string OLD_ERROR_FILE_PREFIX = "old";
        private const string ERROR_FILE_SUBFOLDER = "log";
        #endregion - Added/Modified by Geetha on 05/07/2020

        private TextFieldSchema m_TextFieldSchema = null;
		private string m_FileName = "";
		private string m_SchemaFile = "";
		private int m_CurrentLineNumber = 0;

		public TextFieldParser(string fileName)
		{
			m_FileName = fileName;
			m_TextFieldSchema = new TextFieldSchema();
		}

		public TextFieldParser(string fileName, string schemaFile)
		{
			m_FileName = fileName;
			m_TextFieldSchema = new TextFieldSchema(schemaFile);
		}

		/// <summary>
		/// Path to the data file.
		/// </summary>
		public string FileName
		{
			get{return m_FileName;}
			set{m_FileName = value;}
		}

		/// <summary>
		/// Path to a schema file.
		/// </summary>
		public string SchemaFile
		{
			get{return m_SchemaFile;}
			set{m_SchemaFile = value;}
		}

		//The current line number when parsing
		public int CurrentLineNumber
		{	
			get{return m_CurrentLineNumber;}
		}

		/// <summary>
		/// Parses the file data.
		/// To get the data, subcribe to the RecordFound event
		/// </summary>
		public void ParseFile()
		{
			ParseFile(m_FileName);
		}

		/// <summary>
		/// Parses the file data.
		/// To get the data, subcribe to the RecordFound event
		/// </summary>
		public void ParseFile(string fileName)
		{
			StreamReader reader = new StreamReader(fileName);
			int actualLineNumber = 0;
			string fileRecord = "";
            int noOfLinesToBeSkipped = 0;


			m_FileName = fileName;

            #region - Added/Modified by Geetha on 11/15/2010
            bool skiprow = m_TextFieldSchema.HasHeaderRow;
            #endregion - Added/Modified by Geetha on 11/15/2010


            #region - Added/Modified by Geetha on 10/08/2012
            if (m_TextFieldSchema.NoOfTopDataRowsToSkip > 0)
            {
                skiprow = true;
                noOfLinesToBeSkipped = m_TextFieldSchema.NoOfTopDataRowsToSkip;
            }
            if (m_TextFieldSchema.HasHeaderRow)
            {
                noOfLinesToBeSkipped++;
            }
            #endregion - Added/Modified by Geetha on 10/08/2012

            while (reader.Peek() != -1)
			{
				//get the data and execute the pattern match
				fileRecord = reader.ReadLine();
				actualLineNumber += 1;
                

                #region - Added/Modified by Geetha on 11/15/2010
                if (skiprow && actualLineNumber > noOfLinesToBeSkipped)
                {
                    skiprow = false;
                    continue;
                }
                #endregion - Added/Modified by Geetha on 11/15/2010

                #region - Added/Modified by Geetha on 05/17/2011
                if (reader.Peek() == -1 && m_TextFieldSchema.HasTrailerRow)
                {
                    break;
                }
                #endregion - Added/Modified by Geetha on 05/17/2011

                //don't process lines that we are supposed to skip
				if(actualLineNumber >= m_CurrentLineNumber)
				{
					//make sure the line number property stays in sync
					m_CurrentLineNumber = actualLineNumber;

                    #region - Added/Modified by Geetha on 08/30/2013
                    if (String.IsNullOrEmpty(fileRecord.Trim()))  //empty data row
                    {
                        continue;
                    }
                    #endregion - Added/Modified by Geetha on 08/30/2013


					//fill the fields array based on file type
					Array fields = GetFieldArray(fileRecord);

                    #region - Added/Modified by Geetha on 08/27/2013
                    if (fields == null) //all fields are empty
                    {
                        continue;
                    }
                    #endregion - Added/Modified by Geetha on 08/27/2013
                    
                    //make sure we found a match
					if(fields.Length == m_TextFieldSchema.TextFields.Count)
					{
						//the record matches our pattern
						try
						{
							//loop through the fields and assign the values
							for(int x = 0; x < m_TextFieldSchema.TextFields.Count; x++)
							{		
								m_TextFieldSchema.TextFields[x].Value = fields.GetValue(x);
							}
							//let the caller know what we found
							int currentLineNumber = actualLineNumber;

							if(RecordFound != null)
								RecordFound(ref currentLineNumber, m_TextFieldSchema.TextFields);
							m_CurrentLineNumber = currentLineNumber;
						}
						catch(Exception ex)
						{
							//pass the unhandled error back to the caller
							//the most likely problem is a conversion/cast error
							bool bContinue = true;
							int currentLineNumber = actualLineNumber;

							if(RecordFailed != null)
							{
								//See if they want to continue
								RecordFailed(ref currentLineNumber, fileRecord, ex.Message, ref bContinue);
								if(!bContinue)
									break;
							}
							else
							{
								//If they didn't subscribe to the error event, quit
								break;
							}
							m_CurrentLineNumber = currentLineNumber;
						}
					}
					else
					{
						//the number of fields located doesn't match the configuration
						bool bContinue = true;
						int currentLineNumber = actualLineNumber;
						if(RecordFailed != null)
						{
							//See if we shoul continue
							RecordFailed(ref currentLineNumber, fileRecord, "The number of fields identified in the file record does not match the number of TextField objects specified.", ref bContinue);
							if(!bContinue)
								break;
						}
						else
						{
							//if not subscribing to the event - quit
							break;
						}

						m_CurrentLineNumber = currentLineNumber;
					}
				}
			}
			//clean up our stream
			reader.Close();
		}

		/// <summary>
		/// Parses a line in the data file
		/// </summary>
		private string[] GetFieldArray(string fileRecord)
		{
			string[] fields = null;
            #region - Added/Modified by Geetha on 02/28/2012
            try
            {
            #endregion - Added/Modified by Geetha on 02/28/2012

                switch (m_TextFieldSchema.FileFormat)
			    {
				    case FileFormat.Delimited:
                        #region - Added/Modified by Geetha on 08/27/2013
                        if (!String.IsNullOrEmpty(fileRecord))
                        {
                            string tempFileRecord = fileRecord.Replace(m_TextFieldSchema.Delimeter, ' ').Trim();
                            if (String.IsNullOrEmpty(tempFileRecord))
                            {
                                return fields;
                            }
                        }
                        #endregion - Added/Modified by Geetha on 08/27/2013

					    //split the fields
					    string[] srawFields = fileRecord.Split(m_TextFieldSchema.Delimeter);
					    TrimFields(ref srawFields);
                        
					    //recombine any with quotes
                        RecombineQuotedFields(ref srawFields);

                        #region - Added/Modified by Geetha on 02/14/2014
                        //remove the extra elements
                        ExtractNullArrayElements(ref srawFields, ref fields);
                        srawFields = fields;
                        #endregion - Added/Modified by Geetha on 02/14/2014



                        #region - Added/Modified by Geetha on 08/05/2016
                        ResetNullTerminatedFields(ref srawFields);
                        #endregion - Added/Modified by Geetha on 08/05/2016



                        #region - Added/Modified by Geetha on 06/28/2012
                        //remove prefix
                        RemovePrefix(ref srawFields);
                        #endregion - Added/Modified by Geetha on 06/28/2012

					   
                        #region - Added/Modified by Geetha on 06/28/2012
                        //trim fields once again since sometimes there are spaces within quoted value
                        TrimFields(ref srawFields);
                        #endregion - Added/Modified by Geetha on 06/28/2012

                        
                        #region - Added/Modified by Geetha on 02/14/2014
                        //remove the extra elements
                        //ExtractNullArrayElements(ref srawFields, ref fields);

                        fields = srawFields; 
                        #endregion - Added/Modified by Geetha on 02/14/2014

                        
					    break;
				    case FileFormat.FixedWidth:

                        #region - Added/Modified by Geetha on 08/27/2013
                        if (!String.IsNullOrEmpty(fileRecord))
                        {
                            string tempFileRecord = fileRecord.Trim();
                            if (String.IsNullOrEmpty(tempFileRecord))
                            {
                                return fields;
                            }
                        }
                        #endregion - Added/Modified by Geetha on 08/27/2013

					    ArrayList rawFields = new ArrayList();
					    int mark = 0;
					    for(int x = 0; x < m_TextFieldSchema.TextFields.Count; x++)
					    {
						    //extract the value and move the book mark
						    rawFields.Add(fileRecord.Substring(mark, m_TextFieldSchema.TextFields[x].Length));
						    mark += m_TextFieldSchema.TextFields[x].Length;
					    }

					    fields = (string[])rawFields.ToArray(typeof(string));

                        #region - Added/Modified by Geetha on 08/05/2016
                        ResetNullTerminatedFields(ref fields);
                        #endregion - Added/Modified by Geetha on 08/05/2016


                        #region - Added/Modified by Geetha on 11/15/2010
                        TrimFields(ref fields);
                        #endregion - Added/Modified by Geetha on 11/15/2010
					    break;
				    default:
					    throw new ApplicationException("The specified FileType is not valid.");
                }

                #region - Added/Modified by Geetha on 02/28/2012
            }
            catch (Exception e)
            {
                StringBuilder errorMsg = new StringBuilder();
                errorMsg.Append("Exception at line number ").Append(m_CurrentLineNumber).Append(": ");
                #region - Added/Modified by Geetha on 03/12/2019
                errorMsg.Append("\n ").Append(e.Message);
                errorMsg.Append("\n ").Append(e.StackTrace);
                #endregion - Added/Modified by Geetha on 03/12/2019
                throw new ApplicationException(errorMsg.ToString(), e);

            }
            #endregion - Added/Modified by Geetha on 02/28/2012
            return fields;
		}

		/// <summary>
		/// Removes extra spaces from around the data
		/// </summary>
		/// <param name="fields"></param>
		private void TrimFields(ref string[] fields)
		{
            for (int x = 0; x < fields.Length; x++)
            {
                if (!String.IsNullOrEmpty(fields[x])) //Added/Modified by Geetha on 08/16/2012
                {
                    #region - Added/Modified by Geetha on 02/11/2016
                    if (fields[x].StartsWith(m_TextFieldSchema.QuoteCharacter.ToString()))
                    {
                            if (fields[x].LastIndexOf(m_TextFieldSchema.QuoteCharacter) <= 0)
                            {
                                continue;
                            }
                    }
                     
                    else if (fields[x].LastIndexOf(m_TextFieldSchema.QuoteCharacter) > 0)
                    {
                        continue;
                    }
                    #endregion - Added/Modified by Geetha on 02/11/2016
                    
                    fields[x] = fields[x].Trim();
                   
                }
            }
		}






        #region - Added/Modified by Geetha on 08/05/2016
        /// <summary>
        /// Resets fields with NUL TERMINATOR
        /// </summary>
        /// <param name="fields"></param>
        private void ResetNullTerminatedFields(ref string[] fields)
        {
            for (int x = 0; x < m_TextFieldSchema.TextFields.Count; x++)
            {
                #region - Added/Modified by Geetha on 05/07/2020
                //if (!String.IsNullOrEmpty(fields[x]))
                if (x < fields.Length && !String.IsNullOrEmpty(fields[x]))
                #endregion - Added/Modified by Geetha on 05/07/2020
                {
                    if (String.Compare(fields[x], "\0").Equals(0))
                    {
                        fields[x] = String.Empty;
                    }
                }
            }
        }
        #endregion - Added/Modified by Geetha on 08/05/2016





        #region - Added/Modified by Geetha on 06/28/2012
        /// <summary>
		/// Removes prefix
		/// </summary>
		/// <param name="fields"></param>
        private void RemovePrefix(ref string[] fields)
		{
            for (int x = 0; x < m_TextFieldSchema.TextFields.Count; x++)
            {
                #region - Added/Modified by Geetha on 08/29/2012
                //if (m_TextFieldSchema.TextFields[x].Prefixed && !String.IsNullOrEmpty(fields[x]) && fields[x].Length>1)
                #region - Added/Modified by Geetha on 05/07/2020
                //if (m_TextFieldSchema.TextFields[x].Prefixed && !String.IsNullOrEmpty(fields[x]) && fields[x].Length > 0)
                if (x < fields.Length && m_TextFieldSchema.TextFields[x].Prefixed && !String.IsNullOrEmpty(fields[x]) && fields[x].Length > 0)
                #endregion - Added/Modified by Geetha on 05/07/2020
                #endregion - Added/Modified by Geetha on 08/29/2012
                {
                    if (fields[x][0].Equals(PrefixCharacter))
                    {
                        fields[x] = fields[x].Substring(1);
                    }
                }
            }
		}
        #endregion - Added/Modified by Geetha on 06/28/2012


        /// <summary>
		/// Removes quotes from around the field
		/// </summary>
		/// <param name="fields"></param>
		private void RecombineQuotedFields(ref string[] fields)
		{
			char firstChar;
			char lastChar;

			for(int x = 0; x < fields.Length; x++)
			{
				//get the potential delimitters
				if(fields[x].Length > 0)
				{
					firstChar = fields[x][0];
					lastChar = fields[x][fields[x].Length - 1];
				}
				else
				{
					firstChar = char.MinValue;
					lastChar = char.MinValue;
				}
				//start the comparisons
				if(firstChar == m_TextFieldSchema.QuoteCharacter)
				{
                    //we started with a valid quote character
                    //#region - Added/Modified by Geetha on 04/14/2021
                    //if (firstChar == lastChar)
                    if (firstChar == lastChar && fields[x].Length > 1)
					{
                    //#endregion - Added/Modified by Geetha on 04/14/2021
                            //strip off the matched quotes
                            fields.SetValue(fields[x].Substring(1, fields[x].Length - 2), x);
                    }
                    #region - Added/Modified by Anoop on 06/15/2017
                    else if (fields[x].IndexOf(m_TextFieldSchema.QuoteCharacter,1)>0)
                    {
                        fields[x] = fields[x].Replace(m_TextFieldSchema.QuoteCharacter.ToString(), "").Trim();
                    }
                    #endregion - Added/Modified by Anoop on 06/15/2017
                    else
					{
						int startIndex = x;
						char quoteChar = firstChar;
						do
						{
							//skip to the next item
							x += 1;

                            //#region - Added/Modified by Geetha on 03/12/2019
                            ////get the new "endpoints"
                            //firstChar = fields[x][0];
                            //#endregion - Added/Modified by Geetha on 03/12/2019
 
                            #region - Added/Modified by Geetha on 02/11/2016
                            if (fields[x].IndexOf(quoteChar) >= 0) //Added/Modified by Rohit on 12/22/2016
                            {
                                fields[x] = fields[x].TrimEnd();
                            }
                            #endregion - Added/Modified by Geetha on 02/11/2016

                            //#region - Added/Modified by Geetha on 03/12/2019
                            //lastChar = fields[x][fields[x].Length - 1];
                            //#endregion - Added/Modified by Geetha on 03/12/2019
                            
							
                          
                            
                            //this field better not start with a quote
                            if (fields[x].Length > 1 && fields[x][0] == m_TextFieldSchema.QuoteCharacter) //Added/Modified by Geetha on 03/12/2019
                                throw new ApplicationException("There was an unclosed quotation mark.");

                            //#region - Added/Modified by Geetha on 03/12/2019
                            lastChar = '@'; //this is just a dummy value since we cannot assign an empty char
                            if (fields[x].Length > 0)
                            {
                                lastChar = fields[x][fields[x].Length - 1];
                            }
                            //#endregion - Added/Modified by Geetha on 03/12/2019


                            // recombine the items
                            fields.SetValue(String.Concat(fields[startIndex].ToString(), m_TextFieldSchema.Delimeter, fields[x].ToString()), startIndex);
                            //flush the unused array element
                            
							Array.Clear(fields, x, 1);

						}while(lastChar != quoteChar);

                        //strip off the outer quotes
                        #region - Added/Modified by Geetha on 02/11/2016
                        fields[startIndex] = fields[startIndex].Trim();
						fields.SetValue(fields[startIndex].Substring(1, fields[startIndex].Length - 2).Trim(), startIndex);
                        #endregion - Added/Modified by Geetha on 02/11/2016
                    }
				}
			}
		}

		private void ExtractNullArrayElements(ref string[] input, ref string[] output)
		{
			int x;
			int maxInputIndex = input.Length - 1;
			int count = 0;
			int mark = 0;

			//get the actual field count
			for(x = 0; x <= maxInputIndex; x++)
			{
				if(input[x] != null)
					count += 1;
			}
		
			//resize the output array
			output = (string[])Array.CreateInstance(typeof(String), count);
			for(x = 0; x <= maxInputIndex; x++)
			{
				if(input[x] != null)
				{
					//save the value and incriment the book mark
					output.SetValue(input[x], mark);
					mark += 1;
				}
			}
		}

		/// <summary>
		/// Does the same as Parse, but puts the results in a datatable.
		/// </summary>
		/// <returns></returns>
		public DataTable ParseToDataTable()
        {
            #region - Added/Modified by Geetha on 05/07/2020
            string errorFileNamePattern = String.Concat("*", System.IO.Path.GetFileNameWithoutExtension(m_FileName), ERROR_FILE_SUFFIX, System.IO.Path.GetExtension(m_FileName));
            string errorFolderName = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ERROR_FILE_SUBFOLDER);
            string[] existingErrorFileNames = Directory.GetFiles(errorFolderName, errorFileNamePattern);
            foreach (string existingErrorFileNameWithPath in existingErrorFileNames) //note: there should be at most only one such file
            {
                string existingErrorFileName = System.IO.Path.GetFileName(existingErrorFileNameWithPath);
                if (!existingErrorFileName.StartsWith(OLD_ERROR_FILE_PREFIX))
                {
                    string oldErrorFileName = String.Concat(OLD_ERROR_FILE_PREFIX, String.Format("{0:MMddyyHHmmsss}", DateTime.Now), existingErrorFileName);
                    string oldErrorFileNameWithPath = System.IO.Path.Combine(errorFolderName, oldErrorFileName);

                    System.IO.File.Move(existingErrorFileNameWithPath, oldErrorFileNameWithPath);
                }

            }
            #endregion - Added/Modified by Geetha on 05/07/2020


            DataTable dt = MakeTable();

			StreamReader reader = new StreamReader(m_FileName);
			int actualLineNumber = 0;
			string fileRecord = "";
            int noOfLinesToBeSkipped = 0;

            int noOfErrorRows = 0; //Added/Modified by Geetha on 05/07/2020

            //#region - Added/Modified by Geetha on 11/15/2010
            //bool skiprow = m_TextFieldSchema.HasHeaderRow;
            //#endregion - Added/Modified by Geetha on 11/15/2010


            #region - Added/Modified by Geetha on 05/05/2016
            bool skiprow = false;
            if (m_TextFieldSchema.NoOfTopDataRowsToSkip > 0)
            {
                skiprow = true;
                noOfLinesToBeSkipped = m_TextFieldSchema.NoOfTopDataRowsToSkip;
            }
            if (m_TextFieldSchema.HasHeaderRow)
            {
                skiprow = true;
                noOfLinesToBeSkipped++;
            }
            #endregion - Added/Modified by Geetha on  05/05/2016



            #region - Added/Modified by Geetha on 11/02/2011
            //modified code to throw an exception instead of displaying an error msg when an error occurs 
            // or when column count does not match with the provided schema
            try
            {
                bool lineHasError = false; //Added/Modified by Geetha on 05/07/2020
                while (reader.Peek() != -1)
                {
                    #region - Added/Modified by Geetha on 05/07/2020
                    if (lineHasError)
                    {
                        noOfErrorRows++;
                        if (noOfErrorRows == m_TextFieldSchema.SkipOnErrorThreshold)
                        {
                            WriteToFeedErrorsFile(m_FileName, "", m_TextFieldSchema.SkipOnErrorThreshold, ERROR_STRING_FOR_THRESHOLD);
                            throw new ApplicationException(String.Concat("Skipping file. No. of error rows has reached the threshold of ", m_TextFieldSchema.SkipOnErrorThreshold, " in file ", Path.GetFileName(m_FileName)));
                        }
                    }
                    lineHasError = false;
                    #endregion - Added/Modified by Geetha on 05/07/2020

                    //get the data and execute the pattern match
                    fileRecord = reader.ReadLine();
                    #region - Added/Modified by Geetha on 09/18/2019
                    if (fileRecord!=null && m_TextFieldSchema.RemoveAllQuotes)
                    {
                        fileRecord = fileRecord.Replace("\"", "");
                    }
                    #endregion - Added/Modified by Geetha on 09/18/2019

                    actualLineNumber += 1;


                    #region - Added/Modified by Geetha on 05/05/2016
                    if (skiprow)
                    {
                        if (actualLineNumber == noOfLinesToBeSkipped)
                        {
                            skiprow = false;
                            
                        }
                        continue;
                    }
                    #endregion - Added/Modified by Geetha on 05/05/2016

                    //#region - Added/Modified by Geetha on 11/15/2010
                    //if (skiprow)
                    //{
                    //    skiprow = false;
                    //    continue;
                    //}
                    //#endregion - Added/Modified by Geetha on 11/15/2010

                    #region - Added/Modified by Geetha on 05/17/2011
                    if (reader.Peek() == -1 && m_TextFieldSchema.HasTrailerRow)
                    {
                        break;
                    }
                    #endregion - Added/Modified by Geetha on 05/17/2011

                    //don't process lines that we are supposed to skip
                    if (actualLineNumber >= m_CurrentLineNumber)
                    {
                        //make sure the line number property stays in sync
                        m_CurrentLineNumber = actualLineNumber;

                        #region - Added/Modified by Geetha on 08/30/2013
                        if (String.IsNullOrEmpty(fileRecord.Trim()))  //empty data row
                        {
                            continue;
                        }
                        #endregion - Added/Modified by Geetha on 08/30/2013

                       
                        //fill the fields array based on file type
                        try //Added/Modified by Geetha on 05/07/2020
                        { //Added/Modified by Geetha on 05/07/2020

                            #region - Added/Modified by Geetha on 05/07/2020
                            if (m_TextFieldSchema.FileFormat == FileFormat.FixedWidth && fileRecord.Length < GetSchemaRowLength(m_TextFieldSchema))
                            {
                                if (m_TextFieldSchema.SkipAndContinueToNextRowOnError)
                                {
                                    WriteToFeedErrorsFile(m_FileName, fileRecord, m_CurrentLineNumber, ERROR_CODE_ROW_LENGTH);
                                    lineHasError = true;
                                    continue;
                                }

                                throw new ApplicationException("Incorrect row length in line no." + m_CurrentLineNumber + " of file " + Path.GetFileName(m_FileName));
                            }
                            #endregion - Added/Modified by Geetha on 05/07/2020

                            Array fields = GetFieldArray(fileRecord);
                        

                            #region - Added/Modified by Geetha on 08/27/2013
                            if (fields == null) //all  fields are empty
                            {
                                continue;
                            }
                            #endregion - Added/Modified by Geetha on 08/27/2013

                            //make sure we found a match
                            if (fields.Length == m_TextFieldSchema.TextFields.Count)
                            {
                                //the record matches our pattern
                                try
                                {
                                    //loop through the fields and assign the values
                                    for (int x = 0; x < m_TextFieldSchema.TextFields.Count; x++)
                                    {
                                        #region - Added/Modified by Geetha on 05/07/2020
                                        if (m_TextFieldSchema.TextFields[x].DataType==TypeCode.DateTime)
                                        {
                                            try
                                            {
                                                m_TextFieldSchema.TextFields[x].Value = fields.GetValue(x);

                                                #region - Added/Modified by Geetha on 05/26/2020
                                                if (m_TextFieldSchema.SkipAndContinueToNextRowOnError)
                                                {
                                                    if (m_TextFieldSchema.TextFields[x].IsRequired && m_TextFieldSchema.TextFields[x].Value.GetType() == typeof(System.DBNull))
                                                    {
                                                        WriteToFeedErrorsFile(m_FileName, fileRecord, m_CurrentLineNumber, ERROR_CODE_MISSING_DATE);
                                                        lineHasError = true;
                                                        break;
                                                    }
                                                }
                                                #endregion - Added/Modified by Geetha on 05/26/2020
                                            }
                                            catch  
                                            {
                                                if (m_TextFieldSchema.SkipAndContinueToNextRowOnError)
                                                {
                                                    WriteToFeedErrorsFile(m_FileName, fileRecord, m_CurrentLineNumber, ERROR_CODE_DATE_FORMAT);
                                                    lineHasError = true;
                                                    break;
                                                }
                                                else 
                                                {
                                                    //Added/Modified by Geetha on 01/09/2021
                                                    //rethrowing the exception (as a fix for defaulting to prev row value), instead of setting the value to dbnull. 
                                                    //Otherwise we end up quietly inserting dbnull values in our db, and there are currently no explicit 
                                                    //missing date validations other than for claim service date and PF elig cov start 
                                                    throw; 
                                                }
                                            }
                                        }
                                        else if (m_TextFieldSchema.TextFields[x].DataType == TypeCode.Decimal || m_TextFieldSchema.TextFields[x].DataType == TypeCode.Double)
                                        {
                                            try
                                            {
                                                m_TextFieldSchema.TextFields[x].Value = fields.GetValue(x);
                                            
                                            }
                                            catch
                                            {
                                                if (m_TextFieldSchema.SkipAndContinueToNextRowOnError)
                                                {
                                                    WriteToFeedErrorsFile(m_FileName, fileRecord, m_CurrentLineNumber, ERROR_CODE_AMOUNT_FORMAT);
                                                    lineHasError = true;
                                                    break;
                                                }
                                            
                                                throw new ApplicationException("Invalid Amount in line no." + m_CurrentLineNumber + " of file " + Path.GetFileName(m_FileName));
                                            }
                                        }
                                        #endregion - Added/Modified by Geetha on 05/07/2020
                                        else //Added/Modified by Geetha on 05/07/2020
                                        {
                                            m_TextFieldSchema.TextFields[x].Value = fields.GetValue(x);
                                        }

                                    }

                                    #region - Added/Modified by Geetha on 05/07/2020
                                    if (lineHasError)
                                        continue;
                                    #endregion - Added/Modified by Geetha on 05/07/2020
                                   

                                    //let the caller know what we found
                                    int currentLineNumber = actualLineNumber;

                                    AddRow(dt, m_TextFieldSchema.TextFields);

                                    if (RecordFound != null)
                                        RecordFound(ref currentLineNumber, m_TextFieldSchema.TextFields);
                                    m_CurrentLineNumber = currentLineNumber;
                                }
                                #region - Added/Modified by Geetha on 05/07/2020
                                //catch (Exception ex)
                                //{
                                //    ////pass the unhandled error back to the caller
                                //    ////the most likely problem is a conversion/cast error
                                //    //bool bContinue = true;
                                //    //int currentLineNumber = actualLineNumber;

                                //    //if(RecordFailed != null)
                                //    //{
                                //    //    //See if they want to continue
                                //    //    RecordFailed(ref currentLineNumber, fileRecord, ex.Message, ref bContinue);
                                //    //    if(!bContinue)
                                //    //        break;
                                //    //}
                                //    //else
                                //    //{
                                //    //    //If they didn't subscribe to the error event, quit
                                //    //    break;
                                //    //}
                                //    //m_CurrentLineNumber = currentLineNumber;
                                //}
                                catch
                                {
                                    throw;
                                }
                                #endregion - Added/Modified by Geetha on 05/07/2020
                            }
                            else
                            {

                                #region - Added/Modified by Geetha on 05/07/2020
                                if (m_TextFieldSchema.SkipAndContinueToNextRowOnError)
                                {
                                    WriteToFeedErrorsFile(m_FileName, fileRecord, m_CurrentLineNumber, ERROR_CODE_COLUMN_COUNT);
                                    lineHasError = true;
                                    continue;
                                }
                                #endregion - Added/Modified by Geetha on 05/07/2020

                                throw new ApplicationException("No of columns does not match schema in line no." + m_CurrentLineNumber + " of file " + Path.GetFileName(m_FileName));

                                ////the number of fields located doesn't match the configuration
                                //bool bContinue = true;
                                //int currentLineNumber = actualLineNumber;
                                //if(RecordFailed != null)
                                //{
                                //    //See if we shoul continue
                                //    RecordFailed(ref currentLineNumber, fileRecord, "The number of fields identified in the file record does not match the number of TextField objects specified.", ref bContinue);
                                //    if(!bContinue)
                                //        break;
                                //}
                                //else
                                //{
                                //    //if not subscribing to the event - quit
                                //    break;
                                //}

                                //m_CurrentLineNumber = currentLineNumber;


                           
                            }

                        } //Added/Modified by Geetha on 05/07/2020
                        #region - Added/Modified by Geetha on 05/07/2020
                        catch (Exception ex)
                        {
                            if (m_TextFieldSchema.SkipAndContinueToNextRowOnError)
                            {
                                WriteToFeedErrorsFile(m_FileName, fileRecord, m_CurrentLineNumber, ERROR_CODE_PARSE);
                                lineHasError = true;
                                continue;
                            }
                             throw new ApplicationException("In line no." + m_CurrentLineNumber + " of file " + Path.GetFileName(m_FileName) + ": " + ex.Message + "\r\n" + ex.StackTrace);
                        }
                        #endregion - Added/Modified by Geetha on 05/07/2020

                    }
                }
            }
            finally
            {
                //clean up our stream
                reader.Close();
            }
            #endregion - Added/Modified by Geetha on 11/02/2011
            return dt;
		}

		/// <summary>
		/// Builds a datatable based on the TextFieldSchema
		/// </summary>
		/// <returns></returns>
		private DataTable MakeTable()
		{
			DataTable dt = new DataTable(m_TextFieldSchema.TableName);
			DataColumn column;
			foreach(TextField field in m_TextFieldSchema.TextFields)
			{
				column = new DataColumn(field.Name);

				//I don't really like this.
				//I could not find a way to convert from TypeCode to Type.
				//If you find the way, please let me know.
				switch(field.DataType)
				{
					case TypeCode.Boolean:
						column.DataType = Type.GetType("System.Boolean");
						break;
					case TypeCode.Byte:
						column.DataType = Type.GetType("System.Byte");
						break;
					case TypeCode.Char:
						column.DataType = Type.GetType("System.Char");
						break;
					case TypeCode.DateTime:
						column.DataType = Type.GetType("System.DateTime");
						break;
					case TypeCode.Decimal:
						column.DataType = Type.GetType("System.Decimal");
						break;
					case TypeCode.Double:
						column.DataType = Type.GetType("System.Double");
						break;
					case TypeCode.Int16:
						column.DataType = Type.GetType("System.Int16");
						break;
					case TypeCode.Int32:
						column.DataType = Type.GetType("System.Int32");
						break;
					case TypeCode.Int64:
						column.DataType = Type.GetType("System.Int64");
						break;
					case TypeCode.Object:
						column.DataType = Type.GetType("System.Object");
						break;
					case TypeCode.Single:
						column.DataType = Type.GetType("System.Single");
						break;
					case TypeCode.String:
						column.DataType = Type.GetType("System.String");
						break;
				}

				dt.Columns.Add(column);
			}

			return dt;
		}

		/// <summary>
		/// Adds a row to the datatable
		/// </summary>
		private void AddRow(DataTable dt, TextFieldCollection textFields)
		{
			DataRow dr = dt.NewRow();
			
			foreach(TextField field in textFields)
			{
				dr[field.Name] = field.Value;
                                     
			}

			dt.Rows.Add(dr);
		}

		/// <summary>
		/// Gets - sets the path to the data.
		/// </summary>
		public string FilePath
		{
			get{return m_TextFieldSchema.FilePath;}
			set{m_TextFieldSchema.FilePath = value;}
		}

		/// <summary>
		/// Gets - sets the name of the datatable
		/// </summary>
		public string TableName
		{
			get{return m_TextFieldSchema.TableName;}
			set{m_TextFieldSchema.TableName = value;}
		}

		/// <summary>
		/// Gets - sets the delimiter in a delimitted file
		/// </summary>
		public char Delimeter
		{
			get{return m_TextFieldSchema.Delimeter;}
			set{m_TextFieldSchema.Delimeter = value;}
		}

		/// <summary>
		/// Gets sets the character used for quoted fields
		/// </summary>
		public char QuoteCharacter
		{
			get{return m_TextFieldSchema.QuoteCharacter;}
			set{m_TextFieldSchema.QuoteCharacter = value;}
		}


        #region - Added/Modified by Geetha on 06/28/2012
        /// <summary>
        /// Gets sets the character used for prefixed fields
        /// </summary>
        public char PrefixCharacter
        {
            get { return m_TextFieldSchema.PrefixCharacter; }
            set { m_TextFieldSchema.PrefixCharacter = value; }
        }
        #endregion - Added/Modified by Geetha on 06/28/2012

        /// <summary>
		/// Gets - sets the format of the file
		/// </summary>
		public FileFormat FileFormat
		{
			get{return m_TextFieldSchema.FileFormat;}
			set{m_TextFieldSchema.FileFormat = value;}
		}

		/// <summary>
		/// Gets - sets the TextFields
		/// </summary>
		public TextFieldCollection TextFields
		{
			get{return m_TextFieldSchema.TextFields;}
			set{m_TextFieldSchema.TextFields = value;}
		}


        #region - Added/Modified by Geetha on 05/07/2020
        private void WriteToFeedErrorsFile(string sourceFileName, string line, int lineNumber, string additionalInfo)
        {
            string outputFileName = String.Concat(System.IO.Path.GetFileNameWithoutExtension(sourceFileName), ERROR_FILE_SUFFIX, System.IO.Path.GetExtension(sourceFileName));
            string outputFileNameWithPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ERROR_FILE_SUBFOLDER, System.IO.Path.GetFileName(outputFileName));
            using (System.IO.StreamWriter streamWriter = new System.IO.StreamWriter(outputFileNameWithPath, append: true))
            {
                additionalInfo = (additionalInfo == null) ? String.Empty : additionalInfo;
                additionalInfo = String.Concat(String.Format("{0:yyyyMMddHHmmsss}", DateTime.Now), "\t", lineNumber==0? "": lineNumber.ToString(), "\t", additionalInfo, "\t");

                streamWriter.Write(additionalInfo);
                streamWriter.WriteLine(line.ToString());
                streamWriter.Flush();
            }
        }
        #endregion - Added/Modified by Geetha on 05/07/2020


        #region - Added/Modified by Geetha on 05/07/2020
        private static int GetSchemaRowLength(TextFieldSchema textFieldSchema)
        {
            int rowLength = 0;
            foreach (TextField tf in textFieldSchema.TextFields)
            {
                rowLength = rowLength + tf.Length;
            }
            return rowLength;
        }
        #endregion - Added/Modified by Geetha on 05/07/2020
    }
}



