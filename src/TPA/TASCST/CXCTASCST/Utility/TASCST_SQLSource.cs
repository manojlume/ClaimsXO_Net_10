using CXC.PayFlex;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCDataAccess.Model;
using System.Text;

namespace CXC.TASCST.Utility
{
    public class TASCST_SQLSource : CXC.PayFlex.Utility.PayFlex_SQLSource
    {

        //Changing the date format of service date in the transactions output file to yyyy-mm-dd
        public static new SqlWithParameters GenSelectSqlForSubstantiatedTransactionsNotes(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select TPATransactionId,CarrierID +';'+ ClaimNumber +';'+ Channel +';'+ convert( varchar(10), ServiceFrom, 23) +';' + convert(varchar(14), TotalClaimAmount) +';'+ convert(varchar(14), Amt) + ';' + PatientFirstName +';'+ PatientLastName+';'   Notes, Amt ");
            sql.Append("from ( ");
            sql.Append("select s.TPATransactionId, s.CarrierId, s.ClaimNumber, c.Channel, c.ServiceFrom,s.Amt, c.Copay + c.Deductible +c.Coins + c.OtherPR TotalClaimAmount , ");
            sql.Append("dbo.DecryptValue(c.PatientFirstName) PatientFirstName, dbo.DecryptValue(c.PatientLastName) PatientLastName ");
            sql.Append("from SubstantiatedTransaction s ");
            sql.Append("left join ConsolidatedClaim c ");
            sql.Append("on s.ConsolidatedClaimId = c.Id ");
            sql.Append("where s.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and s.Status='").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_TOBEDONE).Append("' ");
            sql.Append(") a order by a.TPATransactionId ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }

    }
}
