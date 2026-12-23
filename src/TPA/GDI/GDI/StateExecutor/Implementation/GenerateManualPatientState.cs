
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CXC.GDI.Utility;
using CXCCore;
using log4net;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using System.Text;
using CXCCore.Enterprise.Implementation;
namespace CXC.GDI.StateExecutor.Implementation
{
    class GenerateManualPatientState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateManualPatientState));
        protected ICollection<string> processedPatientSSNs = new HashSet<string>();

        private string patientSSN;
        private string employerNameInControl;

        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = GDI_SQLSource.GenSelectSqlForManualPatient(this.LifeCycle.TPAId, this.carrierId, this.serviceType);
            return sqlWithParameters;
        }
  

        protected override void MassageDataRow(DataRow drClaim)
        {             
              
             employerNameInControl = Helper.GetStringValue(drClaim, GDI_Constants.DBCOLUMN_EMPLOYER_NAME_IN_CONTROL);
            
            if (String.IsNullOrEmpty(employerNameInControl))
            {
                drClaim[GDI_Constants.DBCOLUMN_EMPLOYER_NAME_IN_CONTROL] = drClaim[CoreConstants.DBCOLUMN_EMPLOYER_NAME];
            }

             patientSSN = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_SSN);

            if (! processedPatientSSNs.Contains(patientSSN) )
            { 
                processedPatientSSNs.Add(patientSSN);
            }
        }

        
        protected override void UpdateProcessedClaims(IDataHandler dh)
        {
            if (updateProcessedFlags && setProcessedDateOnly)
            {
                StringBuilder msg = new StringBuilder("Total no. of Patients whose Claims need to be updated: ").Append(processedPatientSSNs.Count);
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());

                int totalUpdateCountForProcessedClaims = 0;
                int subsetLength = 500;


                string subsetLengthstr = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, GDI_Constants.CONFIG_PARAM_UPDATE_COUNT_OF_PATIENTS_PER_BATCH, false);
                if (!String.IsNullOrEmpty(subsetLengthstr))
                {
                    subsetLength = int.Parse(subsetLengthstr);
                }

                ICollection<string> processedPatientSSNsSubset = new HashSet<string>();

                for (int i = 0; i < processedPatientSSNs.Count; i = i + subsetLength)
                {
                    processedPatientSSNsSubset = processedPatientSSNs.Skip(i).Take(subsetLength).ToList();

                    msg = new StringBuilder("Updating Claims of ").Append(processedPatientSSNsSubset.Count).Append(" Patients in this batch");
                    log.Info(msg.ToString());
                    Console.WriteLine(msg.ToString());


                    int updateCountForProcessedClaims = dh.UpdateData(GDI_SQLSource.GenUpdateSqlForProcessedDateForManualPatient(tpaId, processedPatientSSNsSubset.ToList<String>()));
                    totalUpdateCountForProcessedClaims = totalUpdateCountForProcessedClaims + updateCountForProcessedClaims;

                    msg = new StringBuilder("Updated Processed Date for " + updateCountForProcessedClaims + " Claim rows in this batch");
                    log.Info(msg.ToString());
                    Console.WriteLine(msg.ToString());
                }

                msg = new StringBuilder("Updated Processed Date for a total of " + totalUpdateCountForProcessedClaims + " Claim rows");
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());
            }
             
        }
       
     
    }
}





