
using System;
using System.Text;

namespace CXC.TSP.Utility
{
    public class TSP_SQLSource : CXCCore.Utility.SQLSource
    {
       
  
        private TSP_SQLSource()
        {
        }




        public static string GenDeleteEligSql(string tpaId, string carrierId = null, bool nonStaticOnly=true)
        {
         
            StringBuilder sql = new StringBuilder();

            sql.Append("delete from Eligibility ");
            sql.Append("where TPAId ='").Append(tpaId).Append("'");
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId='").Append(carrierId).Append("' ");
            }

            if (nonStaticOnly)
            {
                sql.Append("and isnull(IsStatic,0)=0");
            }
            return sql.ToString();
        }



        public static string GenSelectEligSql(string tpaId, string carrierId = null, bool includeStaticData = false)
        {

            StringBuilder sql = new StringBuilder();

            sql.Append("select * from Eligibility ");
            sql.Append("where TPAId ='").Append(tpaId).Append("' ");
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId='").Append(carrierId).Append("' ");
            }

            if (includeStaticData)
            {
                sql.Append("and exists ( ");
                    sql.Append("select * from Eligibility ");
                    sql.Append("where TPAId ='").Append(tpaId).Append("' ");
                    if (!String.IsNullOrEmpty(carrierId))
                    {
                        sql.Append("and CarrierId='").Append(carrierId).Append("' ");
                    }
                    sql.Append("and isnull(IsStatic,0)=0 ");
                sql.Append(") ");
            }
            else
            {
                sql.Append("and isnull(IsStatic,0)=0 ");
            }
            return sql.ToString();
        }

    }
}