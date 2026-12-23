using CXCDataAccess.Source.Interface;
using CXCEngine.Model;

namespace CXCEngine.Enterprise.Interface
{
    public interface IFileLifeCycleData
    {
        void Populate(IDataAccessor dataAccessor);

        FileLifeCycle Get(string fileTypeId);

        void PopulateLifecycleOverride(IDataAccessor dataAccessor);

        int GetOffsetTime(string cycleId);
    }
}
