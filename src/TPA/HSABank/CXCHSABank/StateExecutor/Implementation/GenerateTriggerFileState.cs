using CXC.HSABank.Utility;
using CXCCore.Enterprise.Implementation;
using CXCCore.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class GenerateTriggerFileState : CXCCore.StateExecutor.Implementation.AbsGenerateReportState
    {
        protected override SqlWithParameters GetSelectSql()
        {
            string groupId = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, null, HSABank_Constants.CONFIG_STATE_GENERATE_TRIGGER_FILE, HSABank_Constants.CONFIG_PARAM_LIST_OF_GROUP_IDS_INCLUDE_FOR_GENERATE_TRIGGER_FILE, false);

            return HSABank_SQLSource.GenSelectSqlForTriggerFile(tpaId, groupId);
        }

        protected override void MassageDataRow(DataRow drData)
        {
            drData[HSABank_Constants.DBCOLUMN_FSAX_DIRECTORY] = HSABank_Constants.FSAX_DIRECTORY_DEFAULT;
            string benefitEffectiveDate = Helper.GetStringValue(drData, HSABank_Constants.DBCOLUMN_FSAX_EOB_EFFECTIVE_DATE);
            drData[HSABank_Constants.DBCOLUMN_FSAX_EFFECTIVE_YEAR] = Convert.ToDateTime(benefitEffectiveDate).Year.ToString()[2..];  
        }

        protected override void AddAdditionalColumns(DataTable dtData)
        {
            DataModelHandler.AddColumn(dtData, HSABank_Constants.DBCOLUMN_FSAX_EFFECTIVE_YEAR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtData, HSABank_Constants.DBCOLUMN_FSAX_SECTION_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtData, HSABank_Constants.DBCOLUMN_FSAX_MIDDLE_INITIAL, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtData, HSABank_Constants.DBCOLUMN_FSAX_DIRECTORY, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtData, HSABank_Constants.DBCOLUMN_FSAX_SYSTEM_CODE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtData, HSABank_Constants.DBCOLUMN_FSAX_FILLER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtData, HSABank_Constants.DBCOLUMN_FSAX_DLC, DataModelHandler.DataColumnType.STRINGTYPE);

        }
    }
}
