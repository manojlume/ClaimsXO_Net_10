using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXCCore.StateExecutor.Implementation
{
    public class InsertMemberMapState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertMemberMapState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        private string layoutFile = null;

        private string memberFileExtension = null;
       
        private bool isDeltaFile = true;
        private bool memberFileIncludesDependants=false;
        private string dependantTypeFieldName=null;
        private string subscriberTypeCode=null;
        private string incrementalCodeFieldName = "";
        private string incrementalCodeForAdd=null;
        private string incrementalCodeForUpdate=null;


        
        protected override int Run()
        {

            int insertStatus = 0;
            long totalInsertCount = 0;
            long totalDeleteCount = 0;
            StringBuilder processedMsg = null;
            IDataHandler dh = DataHandler.Instance;

            try
            {

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (String.IsNullOrEmpty(mapType))
                {
                    throw new CXCConfigException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs

                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
                bool hasProcessedFile = false;
       


              

                foreach (string sourceFileNameWithPath in Directory.EnumerateFiles(sourceFolder, memberFileExtension))
                {
                    try
                    {
                        hasProcessedFile = true;

                        string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);


                        if (!IsMemberFile(sourceFileName))
                        {
                            continue;
                        }

                       processedMsg = new StringBuilder("File: ").Append(sourceFileName);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());


                        FileInfo fileInfo = new FileInfo(sourceFileNameWithPath);
                        long fileLength = fileInfo.Length;
                        if (fileLength == 0)
                        {
                            processedMsg = new StringBuilder("File ").Append(sourceFileNameWithPath).Append(" is empty. Ignoring this file.");
                            log.Warn(processedMsg.ToString());
                            Console.WriteLine(processedMsg.ToString());
                            continue;
                        }

                        #region read input claim file
                        DataTable dtMemberMap = GetMemberMap(dh, sourceFileNameWithPath, memberFileExtension, layoutFile);
                        processedMsg = new StringBuilder("No. of rows in source file ").Append(dtMemberMap.Rows.Count);
                        Console.WriteLine(processedMsg.ToString());
                        log.Info(processedMsg.ToString());
                        if (dtMemberMap.Rows.Count==0)
                        {
                            continue;
                        }
                        #endregion read input claim file

               
                        #region massage data before insert
                        foreach (DataRow drMember in dtMemberMap.Rows)
                        {
                            SetMemberMapFields(drMember);
                            MassageMemberBeforeInsert(drMember);
                        }
                        #endregion massage data before insert

                        MassageMembersBeforeInsert(dh, dtMemberMap);
                        Helper.SecureData(dtMemberMap);


                        List<string> memberIdsToBeDeletedList = GetMembersIdForDelete(dtMemberMap);
                        int deleteRecordCount = dh.UpdateData(SQLSource.GenDeleteSqlForMemberMap(tpaId, carrierId, memberIdsToBeDeletedList));
                        totalDeleteCount = totalDeleteCount + deleteRecordCount;
                        processedMsg = new StringBuilder("No. of rows deleted from MemberMap = ").Append(deleteRecordCount);
                        Console.WriteLine(processedMsg.ToString());
                        log.Info(processedMsg.ToString());


                        #region insert to db
                    
                        DataTable dtMemberInsert = GetMembersForInsertAndUpdate(dtMemberMap);

                        if (isDeltaFile)
                        {
                            dtMemberInsert.Columns.Remove(CoreConstants.DBCOLUMN_INCREMENTAL_CODE);
                        }
                        long insertCount = dh.InsertBulkData(dtMemberInsert);
                        totalInsertCount = totalInsertCount + insertCount;

                        processedMsg = new StringBuilder("No. of rows inserted in MemberMap: ").Append(insertCount);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());
                        #endregion insert to db

                    } 
                    catch (CXCClientException ex)
                    {
                        ex.ExceptionContext.FileNameWithPath = sourceFileNameWithPath;
                        Helper.TakeActionOnClientException(log, ex, this.LifeCycle);
                        insertStatus = -1;
                    }
                }


                if (!hasProcessedFile)
                {
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any claim file(s) to process. Waiting for claim file...");
                    throw new FileNotFoundException(processedMsg.ToString());
                }
                else
                {

                    processedMsg = new StringBuilder("Total no. of rows deleted from MemberMap=").Append(totalDeleteCount);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());


                    processedMsg = new StringBuilder("Total no. of rows inserted in MemberMap=").Append(totalInsertCount);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());


                    int deleteRecordCount = dh.UpdateData(SQLSource.GenDeleteDuplicateMemberMapSql(tpaId, carrierId));
                    processedMsg = new StringBuilder("No. of rows with duplicate MemberId deleted from MemberMap = ").Append(deleteRecordCount);
                    Console.WriteLine(processedMsg.ToString());
                    log.Info(processedMsg.ToString());
                }


            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                insertStatus = -1;
            }

            return insertStatus;
        }
        


        protected virtual bool IsMemberFile(string sourceFileNameWithPath)
        {
            return true;
        }



        protected virtual DataTable GetMemberMap(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {
            DataTable dtMemberFeed = Helper.ConvertClaimToDataTable(sourceFile, fileExtn, layoutFile, tpaId, carrierId);
            dtMemberFeed=RemoveDependents(dtMemberFeed);
            dh.GetTableColumns(dtMemberFeed, mapType);

            DataTable dtMember = DataModelHandler.MakeMemberMapTable();

            if (isDeltaFile)
            {
                dtMemberFeed.Columns[incrementalCodeFieldName].ColumnName = CoreConstants.DBCOLUMN_INCREMENTAL_CODE;
                DataModelHandler.AddColumn(dtMember, CoreConstants.DBCOLUMN_INCREMENTAL_CODE, DataModelHandler.DataColumnType.STRINGTYPE);
            }
      
            dh.FillDataTable(dtMemberFeed, dtMember);
            return dtMember;
        }



        private DataTable RemoveDependents(DataTable dtMemberFeed)
        {
            DataTable dtMemberFeedWithoutDependents = dtMemberFeed;

            if (memberFileIncludesDependants)
            {
                StringBuilder filter = new StringBuilder(dependantTypeFieldName).Append("='").Append(subscriberTypeCode).Append("' ");
                DataView dvMember = dtMemberFeed.AsDataView();
                dvMember.RowFilter = filter.ToString();
                dtMemberFeedWithoutDependents = dvMember.ToTable();
            }
            return dtMemberFeedWithoutDependents;
        }



        protected virtual DataTable GetMembersForInsertAndUpdate(DataTable dtMember)
        {
            DataTable dtResult = dtMember;
            if (isDeltaFile)
            {
                StringBuilder filter = new StringBuilder(CoreConstants.DBCOLUMN_INCREMENTAL_CODE).Append("='").Append(incrementalCodeForAdd).Append("' ");
                filter.Append("or ").Append(CoreConstants.DBCOLUMN_INCREMENTAL_CODE).Append("='").Append(incrementalCodeForUpdate).Append("' ");

                DataView dvMember = dtMember.AsDataView();
                dvMember.RowFilter = filter.ToString();
                dtResult= dvMember.ToTable();
            }

            return dtResult;
        }



        protected virtual List<string> GetMembersIdForDelete(DataTable dtMember)
        {
            List<string> memberIdList = new List<string>();

            foreach (DataRow drMember in dtMember.Rows)
            {
                string memberId= Helper.GetStringValue(drMember,CoreConstants.DBCOLUMN_MEMBER_ID);
                memberIdList.Add(memberId);
            }
            
            return memberIdList;
        }


        protected virtual void MassageMemberBeforeInsert(DataRow drClaim)
        {
        }


        protected virtual void MassageMembersBeforeInsert(IDataHandler dh, DataTable dtClaim)
        {
        }


        protected virtual void MassageMembersAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
        }

               
        public override void InitFromConfig()
        {

            /*
               <INSERT_MEMBERMAP>
                    <SOURCE_INFO>
                      <FILE_EXTENSION/> <!-- default: txt -->
                      <IS_DELTA_FILE /> <!-- default: True -->
                      <INCREMENTAL_CODE_FIELD_NAME /> 
                      <INCREMENTAL_CODE_FOR_ADD/ >
                      <INCREMENTAL_CODE_FOR_UPDATE/ >
          
                      <HAS_DEPENDANTS/> <!-- default: False -->
                      <DEPENDANT_TYPE_FIELD_NAME/>
                      <SUBSCRIBER_TYPE_CODE/>
                    </SOURCE_INFO>
      
                </INSERT_MEMBERMAP>
                */


            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;
           
            layoutFile = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            memberFileExtension = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(memberFileExtension))
            {
                memberFileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                memberFileExtension = "*." + memberFileExtension;
            }



            string isDeltaFileStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_IS_DELTA_FILE, false);
            if (!String.IsNullOrEmpty(isDeltaFileStr))
            {
                isDeltaFile = Convert.ToBoolean(isDeltaFileStr);
            }

            if (isDeltaFile)
            {
                incrementalCodeFieldName = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_FIELD_NAME_INCREMENTAL_CODE, true);
                incrementalCodeForAdd = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_INCREMENTAL_CODE_FOR_ADD, true);
                incrementalCodeForUpdate = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_INCREMENTAL_CODE_FOR_UPDATE, true);
            }
         

            string memberFileIncludesDependentsStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_HAS_DEPENDANTS, false);
            if (!String.IsNullOrEmpty(memberFileIncludesDependentsStr))
            {
                memberFileIncludesDependants = Convert.ToBoolean(memberFileIncludesDependentsStr);
            }

            if (memberFileIncludesDependants)
            {
                dependantTypeFieldName = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_FIELD_NAME_DEPENDANT_TYPE, true);
                subscriberTypeCode = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_SUBSCRIBER_TYPE_CODE, true);
            }

           
            #endregion read SOURCE_INFO params


        }


        private void SetMemberMapFields(DataRow drClaim)
        {
            drClaim[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drClaim[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;

            drClaim[CoreConstants.DBCOLUMN_MEMBER_SSN] = Helper.RemoveHyphensAndSpaces(Convert.ToString(drClaim[CoreConstants.DBCOLUMN_MEMBER_SSN]));
            drClaim[CoreConstants.DBCOLUMN_MEMBER_ID] = Helper.RemoveHyphensAndSpaces(Convert.ToString(drClaim[CoreConstants.DBCOLUMN_MEMBER_ID]));
        }


    }
}
