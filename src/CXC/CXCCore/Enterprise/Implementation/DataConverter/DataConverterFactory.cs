using System;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility.CustomException;

namespace CXCCore.Enterprise.Implementation.DataConverter
{
    static class DataConverterFactory
    {
        public static IDataConverter GetDataConverter(string fileFormat, string fileStructure, string fileStyle, params string[] options)
        {
            IDataConverter dataConverter = null;

            if (fileFormat.ToUpper().Equals(CXCFileWriter.Constants.FILE_FORMAT_XML) && fileStructure.ToUpper().Equals(CXCFileWriter.Constants.FILE_STRUCTURE_FLAT) && fileStyle.ToUpper().Equals(CXCFileWriter.Constants.FILE_STYLE_STD))
            {
                dataConverter = new FlatXmlDataConverter();
            }
            else
            {
                throw new CXCNotImplementedYetException();
            }

            return dataConverter;
        }
    }
}
