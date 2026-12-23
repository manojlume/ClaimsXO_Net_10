using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using CXCCore.Model;
using CXCDataAccess.Source.Interface;
using CXCEngine.Enterprise.Interface;
using CXCEngine.Model;
using CXCCore.Utility.CustomException;


namespace CXCEngine.Enterprise.Implementation
{
    public class FileLifeCycleData : IFileLifeCycleData
    {
        private readonly IDictionary<string, FileLifeCycle> fileTypeToLifeCycleMap = new Dictionary<string, FileLifeCycle>();
        private readonly IDictionary<string, int> lifeCycleTimeOffset = new Dictionary<string, int>();

        public void Populate(IDataAccessor dataAccessor)
        {
            string sqlQuery = "Select * from FileLifeCycle";
            Dictionary<int, Hashtable> fileLifeCycleData = (Dictionary<int, Hashtable>)dataAccessor.GetData(sqlQuery, null);

            foreach (int thisRow in fileLifeCycleData.Keys)
            {
                Hashtable tableRowData = fileLifeCycleData[thisRow];

                string fileTypeId = tableRowData["FileTypeId"].ToString();

                FileLifeCycle fileLifeCycle = new FileLifeCycle(fileTypeId);

                string cycleId = tableRowData["CycleId"].ToString();

                fileLifeCycle.MyLifeCycle = this.GetMyLifeCycle(dataAccessor, cycleId);

                try
                {
                    fileTypeToLifeCycleMap.Add(fileTypeId, fileLifeCycle);
                }
                catch (Exception e)
                {
                    StringBuilder errMsg = new StringBuilder("Error adding to map FileTypeId=").Append(fileTypeId).Append(" and CycleId=").Append(fileLifeCycle.GetCycleId());
                    throw new CXCConfigException(errMsg.ToString(), e);
                }
            }
        }

        public FileLifeCycle Get(string fileTypeId)
        {
            try
            {
                return fileTypeToLifeCycleMap[fileTypeId];
            }
            catch(Exception ex)
            {
                throw new CXCConfigException(String.Concat("For FileTypeId ",fileTypeId) , ex);
            }

        }

        public int GetOffsetTime(string cycleId)
        {
            int offsetTime = 0;

            if (lifeCycleTimeOffset.ContainsKey(cycleId))
            {
                offsetTime = lifeCycleTimeOffset[cycleId];
            }

            return offsetTime;
        }

        public void PopulateLifecycleOverride(IDataAccessor dataAccessor)
        {
            string sqlQuery = "Select * from LifeCycleOverride";
            Dictionary<int, Hashtable> lifeCycleOverrideData = (Dictionary<int, Hashtable>)dataAccessor.GetData(sqlQuery, null);

            lifeCycleTimeOffset.Clear();

            foreach (int thisRow in lifeCycleOverrideData.Keys)
            {
                Hashtable tableRowData = lifeCycleOverrideData[thisRow];

                string cycleId = tableRowData["CycleId"].ToString();
                int timeOffset = Int32.Parse(tableRowData["StartTimeOffset"].ToString());

                lifeCycleTimeOffset.Add(cycleId, timeOffset);
            }
        }

        private SortedDictionary<int, LifeCycle> GetMyLifeCycle(IDataAccessor dataAccessor, string cycleId)
        {
            SortedDictionary<int, LifeCycle> lifeCycle = new SortedDictionary<int, LifeCycle>();

            string sqlQuery = "Select * from LifeCycle where CycleId='" + cycleId + "'";
            Dictionary<int, Hashtable> lifeCycleData = (Dictionary<int, Hashtable>)dataAccessor.GetData(sqlQuery,null);

            foreach (int thisRow in lifeCycleData.Keys)
            {
                Hashtable tableRowData = lifeCycleData[thisRow];

                LifeCycle thisLifeCycle = new LifeCycle(tableRowData["CycleId"].ToString(),
                    tableRowData["CycleState"].ToString(),
                    Int32.Parse(tableRowData["CycleStateSeq"].ToString()));

                thisLifeCycle.StartTime = DateTime.Parse(tableRowData["CycleStartTime"].ToString());
                thisLifeCycle.EndTime = DateTime.Parse(tableRowData["CycleEndTime"].ToString());

                thisLifeCycle.EntryPoint = tableRowData["CycleEntryPoint"].ToString();
                thisLifeCycle.ExitPoint = tableRowData["CycleEndPoint"].ToString();

                thisLifeCycle.Pattern = tableRowData["Pattern"].ToString();
                thisLifeCycle.ConfigFile = tableRowData["ConfigFile"].ToString();

                thisLifeCycle.TPAId = tableRowData["TPAId"].ToString();
                thisLifeCycle.CarrierId = tableRowData["CarrierId"].ToString();
                thisLifeCycle.ServiceType = tableRowData["ServiceType"].ToString();
                thisLifeCycle.EIN = tableRowData["EIN"].ToString();
                thisLifeCycle.Program = tableRowData["Program"].ToString();
                thisLifeCycle.MapType = tableRowData["MapType"].ToString();

                try
                {
                    lifeCycle.Add(thisLifeCycle.StateSequence, thisLifeCycle);
                }
                catch (Exception e)
                {
                    StringBuilder errMsg = new StringBuilder("Error adding to map Sequence=").Append(thisLifeCycle.StateSequence).Append(" and LifeCycleId=").Append(thisLifeCycle.Id);
                    throw new CXCConfigException(errMsg.ToString(), e);
                }

            }

            return lifeCycle;
        }
    }
}
