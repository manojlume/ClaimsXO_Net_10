using CXCCore.Model;
using CXCDataAccess.Source.Interface;

namespace CXCCore.Enterprise.Interface
{
    public interface IData
    {
        void PopulateColumnMap(IDataAccessor dataAccessor);
        void PopulateXmlColumnMap(IDataAccessor dataAccessor);

        string GetInsertStmt();

        void GetUpdateStmt();

        void GetDeleteStmt();

        XmlColumnMap GetXmlColumnMap(string mapType);
    }
}
