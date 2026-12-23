using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using WhaysSoftware.Utilities.FileParsers;

namespace CXC.GDI.Utility
{
    public static class HPHC_Helper
    {
       
        public static readonly string PPDB_NUMBER_PREFIX = "PPDB";
        public static readonly string PLAN_TYPE_4_NAME = "HRA";
        public static readonly string SSN_UNKNOWN = "UNKNOWN";


        public static readonly  List<double> ALLOWED_COPAYS_FOR_REDUCTION= new List<double>() {50.0, 25.0};
        

        private enum DivisionModifierRule
        {
            Equal,
            NotEqual,
            GreaterThan,
            None
        };



        private enum PlanType
        {
            PlanType_4=4,
            PlanType_5=5,
            PlanType_8=8
        };



        private enum ClaimAmountType
        {
            Deductible,
            Copay,
            Coins
        };


        private static Dictionary<DivisionModifierRule, string> divisionModifierTable = new Dictionary<DivisionModifierRule, string>()
        {
            {DivisionModifierRule.Equal, "Y"},
            {DivisionModifierRule.NotEqual, "N"},
            {DivisionModifierRule.GreaterThan, ">"},
        };



        private static Dictionary<PlanType, string> planSuffixTable = new Dictionary<PlanType, string>()
        {
            {PlanType.PlanType_4, "4R"},
            {PlanType.PlanType_5, "5R"},
            {PlanType.PlanType_8, "8R"},
        };



        private static Dictionary<ClaimAmountType, int> bitPositionForFieldsBasedOnAmountType = new Dictionary<ClaimAmountType, int>()
        {
            {ClaimAmountType.Deductible, 100},
            {ClaimAmountType.Coins, 10},
            {ClaimAmountType.Copay, 1},
        };

      
    

        private static readonly ILog log = LogManager.GetLogger(typeof(HPHC_Helper));


        #region massaging claim before insert


        /// 1) If PlanRow specific to Division exist
        ///     If Plan8 Row specific to Division exists, this PlanRow will be used for Ded, Coins and Copay
        ///     Else If Plan5 Row specific to Division exists, this PlanRow will be used for Ded, Coins and Copay
        /// Else if there is no specific to Division
        ///     Plan4 Row will be used for Deductible
        ///     If PlanRow Based on Coins (but not Division) exists, this PlanRow will be used for Coins, else Plan4 Row will be used for Coins
        ///     If PlanRow Based on Copay (but not Division) exists, this PlanRow will be used for Copay, else Plan4 Row will be used for Copay
        ///     
        /// 2) At this the plans to be used for Deductible, Coins and Copay have been determined
        /// 
        /// 3) If HasDeductible is blank in PlanRow for Deductible, only then this Plan will be used for processing Deductible amount
        ///    If HasCoins is "Y" in PlanRow for Coins, only then this Plan will be used for processing Coins amount
        ///    If HasCopay(used the appropriate flag for "H" and "P") is "Y" in PlanRow for Copay, only then this Plan will be used for processing Copay amount
        public static void MassageDataUsingControlFile(DataTable dtControl, DataRow drClaim)
        {
            DataRow drControlForDeductible = null;
            DataRow drControlForCoins = null;
            DataRow drControlForCopay = null;

            DataRow drDivisionSpecificPlanRow = GetDivisionSpecificPlanRow(dtControl, drClaim);
            if (drDivisionSpecificPlanRow != null) // has PlanRow specific to this Division
            {
                drControlForDeductible = drDivisionSpecificPlanRow;
                drControlForCoins = drDivisionSpecificPlanRow;
                drControlForCopay = drDivisionSpecificPlanRow;
                
            }
            else // has no PlanRow specific to this Division
            {
                GetPlanRowNotSpecificToAnyDivision(dtControl, drClaim, out drControlForDeductible, out drControlForCoins, out drControlForCopay);
            }


            #region check the HasDeductible, HasCoins and HasMedicalCopay and HasPharmaCopay flags
            bool planHasDeductible = PlanHasDeductible(drControlForDeductible, drClaim);
            if (!planHasDeductible)
            {
                drControlForDeductible = null;
            }

            bool planHasCoins = PlanHasCoins(drControlForCoins, drClaim);
            if (!planHasCoins)
            {
                drControlForCoins = null;
            }

            bool planHasCopay = PlanHasCopay(drControlForCopay, drClaim);
            if (!planHasCopay)
            {
                drControlForCopay = null;
            }
            #endregion check the HasDeductible, HasCoins and HasMedicalCopay and HasPharmaCopay flags


            AddControlInfo(drControlForDeductible, drControlForCoins, drControlForCopay, drClaim);

        }


        public static DataTable ConvertControlFileToDataTable(string fileNameWithPath, string fileExtension, string layoutFileName, string tpaId, string carrierId)
        {
            XmlDocument sourceDoc = new XmlDocument();
            string layoutFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_LAYOUT_PATH);
            string schemaPath = System.IO.Path.Combine(tpaId, layoutFolder, layoutFileName);

            TextFieldParser tfp = new TextFieldParser(fileNameWithPath, schemaPath);
            DataTable dt = tfp.ParseToDataTable();

            return dt;
        }


        public static void SetProviderInfo(DataRow drClaim)
        {
            string providerFirstName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME]);
            string providerLastName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME]);
            string[] providerFirstNames = providerFirstName.Split(' ');
            string[] providerLastNames = providerLastName.Split(' ');

            StringBuilder providerName = new StringBuilder();
            foreach (string name in providerFirstNames)
            {
                if (!String.IsNullOrEmpty(name))
                {
                    if (providerName.Length > 0)
                    {
                        providerName.Append(" ");
                    }
                    providerName.Append(name);
                }
            }
            foreach (string name in providerLastNames)
            {
                if (!String.IsNullOrEmpty(name))
                {
                    if (providerName.Length > 0)
                    {
                        providerName.Append(" ");
                    }
                    providerName.Append(name);
                }
            }
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
        }


        #endregion massaging claim before insert


        #region massaging claim during claim gen

        public static void SplitClaim(DataRow drClaim, DataTable dtSplitClaim)
        {
            bool hasDeductible = SetDeductible(drClaim, dtSplitClaim);
            bool hasCoins = SetCoinsurance(drClaim, dtSplitClaim, hasDeductible);
            SetCopay(drClaim, dtSplitClaim, hasDeductible, hasCoins);
        }


        public static void MassageDataTable(IDataHandler dh, DataTable dtClaim, ICollection<int> processedClaims, string tpaId)
        {
            IDictionary<string, List<int>> filteredIds = HPHC_Helper.RemoveFlaggedRows(dtClaim, processedClaims);


            List<int> deductibleFlagNotSetClaimIds = filteredIds[GDI_Constants.CLAIM_PROCESSED_DEDUCTIBLE_FLAG_NOT_SET];
            if (deductibleFlagNotSetClaimIds != null && deductibleFlagNotSetClaimIds.Count > 0)
            {
                int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, GDI_Constants.CLAIM_PROCESSED_DEDUCTIBLE_FLAG_NOT_SET, deductibleFlagNotSetClaimIds));
                string processedMsg = "Set Processed to " + GDI_Constants.CLAIM_PROCESSED_DEDUCTIBLE_FLAG_NOT_SET + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
            }




            List<int> coinsFlagNotSetClaimIds = filteredIds[GDI_Constants.CLAIM_PROCESSED_COINSURANCE_FLAG_NOT_SET];
            if (coinsFlagNotSetClaimIds != null && coinsFlagNotSetClaimIds.Count > 0)
            {
                int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, GDI_Constants.CLAIM_PROCESSED_COINSURANCE_FLAG_NOT_SET, coinsFlagNotSetClaimIds));
                string processedMsg = "Set Processed to " + GDI_Constants.CLAIM_PROCESSED_COINSURANCE_FLAG_NOT_SET + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
            }


            List<int> copayFlagNotSetClaimIds = filteredIds[GDI_Constants.CLAIM_PROCESSED_COPAY_FLAG_NOT_SET];
            if (copayFlagNotSetClaimIds != null && copayFlagNotSetClaimIds.Count > 0)
            {
                int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, GDI_Constants.CLAIM_PROCESSED_COPAY_FLAG_NOT_SET, copayFlagNotSetClaimIds));
                string processedMsg = "Set Processed to " + GDI_Constants.CLAIM_PROCESSED_COPAY_FLAG_NOT_SET + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
            }

        }


        public static void AddAdditionalColumns(DataTable dtClaim)
        {
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_CLAIM_TYPE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_FULL_CLAIM_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY, DataModelHandler.DataColumnType.DOUBLETYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_ORIGINATING_CLAIM_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_SERVICE_FROM_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_SERVICE_TO_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_CROSSOVER_DATE_STR, DataModelHandler.DataColumnType.STRINGTYPE);
        }


        public static string GetFileDateFromFileName(string sourceFileName, string serviceType, char delimiter=' ')
        {
            string fileDateStr = null;

            string fileName = System.IO.Path.GetFileNameWithoutExtension(sourceFileName);

            if (fileName.ToUpper().Contains(GDI_Constants.PATTERN_REPROCESS))
            {
                fileDateStr = GDI_Constants.PATTERN_REPROCESS;
            }
            else
            {
                string[] fileNameParts = fileName.Split(delimiter);
                if (fileNameParts.Length > 1)
                {
                    fileDateStr = fileNameParts[1];
                }
                else
                {
                    fileDateStr = fileName.Substring(fileName.Length - 8);
                }
                fileNameParts = fileDateStr.Split('_');
                fileDateStr = fileNameParts[0];
            }

            return fileDateStr;
        }
 
        #endregion massaging claim during claim gen

                

        #region determining PlanRow(s) before insert

        private static DataRow GetDivisionSpecificPlanRow(DataTable dtControl, DataRow drClaim)
        {
            DataRow drControl = null;
            DataRow drPlan5DivisionSpecificRow = GetDivisionSpecificPlanRow(dtControl, drClaim, PlanType.PlanType_5);
            DataRow drPlan8DivisionSpecificRow = GetDivisionSpecificPlanRow(dtControl, drClaim, PlanType.PlanType_8);
            if (drPlan8DivisionSpecificRow != null || drPlan5DivisionSpecificRow != null)
            {
                #region determine Plan Rows for Division Specific
                if (drPlan8DivisionSpecificRow != null)
                {
                    drControl = drPlan8DivisionSpecificRow;
                }
                else if (drPlan5DivisionSpecificRow != null)
                {
                    drControl = drPlan5DivisionSpecificRow;
                }
                //drControlForDeductible = drControl;
                //drControlForCoins = drControl;
                //drControlForCopay = drControl;
                #endregion determine Plan Rows for Division Specific
            }
            return drControl;
        }


        private static void GetPlanRowNotSpecificToAnyDivision(DataTable dtControl, DataRow drClaim, out DataRow drControlForDeductible, out DataRow drControlForCoins, out DataRow drControlForCopay)
        {
            drControlForDeductible = null;
            drControlForCoins = null;
            drControlForCopay = null;

            DataRow drPlan4Row = GetPlan4Row(dtControl, drClaim);

            DataRow drPlanBasedOnCoinsurance = GetPlanBasedOnCoinsButNotDivision(dtControl, drClaim);

            DataRow drPlanBasedOnCopay = GetPlanBasedOnCopayButNotDivision(dtControl, drClaim);


            drControlForDeductible = drPlan4Row;
            if (drPlanBasedOnCoinsurance != null)
            {
                drControlForCoins = drPlanBasedOnCoinsurance;
            }
            else
            {
                drControlForCoins = drPlan4Row;
            }


            if (drPlanBasedOnCopay != null)
            {
                drControlForCopay = drPlanBasedOnCopay;
            }
            else
            {
                drControlForCopay = drPlan4Row;
            }

        }


        private static DataRow GetDivisionSpecificPlanRow(DataTable dtControl, DataRow drClaim, PlanType planType)
        {
            DataRow drDivisionSpecific=null;

            string claimPPDBNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PLAN_ID]);

            foreach (DataRow drControl in dtControl.Rows)
            {
                string controlHPHCNumber = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_HPHC_NUMBER]);

                if (claimPPDBNumber.Length >= 6 && !String.IsNullOrEmpty(controlHPHCNumber) && claimPPDBNumber.Substring(0, 6).Equals(controlHPHCNumber.Substring(0, 6)))
                {
                    if (IsAValidPlan(drControl, drClaim))
                    {
                       if (!IsPlanOfType(drControl, planType))
                        {
                            continue;
                        }

                        bool planIsSpecificToThisDivision=IsPlanSpecificToThisDivision(drControl, drClaim);
                        if (planIsSpecificToThisDivision)
                        {
                            drDivisionSpecific= drControl;
                            break;
                        }
                        
                    }
                }
            }
            

            return drDivisionSpecific;
        }


        private static DataRow GetPlanBasedOnCoinsButNotDivision(DataTable dtControl, DataRow drClaim)
        {
            DataRow drPlanBasedOnCoins=null;

            string claimPPDBNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PLAN_ID]);

            foreach (DataRow drControl in dtControl.Rows)
            {
                string controlHPHCNumber = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_HPHC_NUMBER]);

                if (claimPPDBNumber.Length >= 6 && !String.IsNullOrEmpty(controlHPHCNumber) && claimPPDBNumber.Substring(0, 6).Equals(controlHPHCNumber.Substring(0, 6)))
                {
                    if (IsAValidPlan(drControl, drClaim))
                    {
                        string controlPlanTypeStr = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PLAN_TYPE]);
                        PlanType controlPlanType = (PlanType)(Enum.Parse(typeof(PlanType), controlPlanTypeStr));

                        if (!controlPlanType.Equals(PlanType.PlanType_4))
                        {
                            bool planIsSpecificToThisDivision = IsPlanSpecificToThisDivision(drControl, drClaim);
                            if (planIsSpecificToThisDivision)
                            {
                                continue;
                            }

                        }

                       
                        bool planIsBasedOnCoins=IsPlanBasedOnCoins(drControl, drClaim);
                        if (planIsBasedOnCoins)
                        {
                            drPlanBasedOnCoins=drControl;
                            break;
                        }
                    }
                }
            }
            

            return drPlanBasedOnCoins;
        }


        private static DataRow GetPlanBasedOnCopayButNotDivision(DataTable dtControl, DataRow drClaim)
        {
            DataRow drPlanBasedOnCopay=null;

            string claimPPDBNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PLAN_ID]);

            foreach (DataRow drControl in dtControl.Rows)
            {
                string controlHPHCNumber = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_HPHC_NUMBER]);

                if (claimPPDBNumber.Length >= 6 && !String.IsNullOrEmpty(controlHPHCNumber) && claimPPDBNumber.Substring(0, 6).Equals(controlHPHCNumber.Substring(0, 6)))
                {
                    if (IsAValidPlan(drControl, drClaim))
                    {
                        string controlPlanTypeStr = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PLAN_TYPE]);
                        PlanType controlPlanType = (PlanType)(Enum.Parse(typeof(PlanType), controlPlanTypeStr));
                        if (!controlPlanType.Equals(PlanType.PlanType_4))
                        {
                            bool planIsSpecificToThisDivision = IsPlanSpecificToThisDivision(drControl, drClaim);
                            if (planIsSpecificToThisDivision)
                            {
                                continue;
                            }
                        }

                        bool planIsBasedOnCopay=IsPlanBasedOnCopay(drControl, drClaim);
                        if (planIsBasedOnCopay)
                        {
                            drPlanBasedOnCopay=drControl;
                            break;
                        }
                    }
                }
            }
            

            return drPlanBasedOnCopay;
        }

        
        private static DataRow GetPlan4Row(DataTable dtControl, DataRow drClaim)
        {
            DataRow drResultRow = null;
            string claimPPDBNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PLAN_ID]);

            foreach (DataRow drControl in dtControl.Rows)
            {
                string controlHPHCNumber = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_HPHC_NUMBER]);

                if (claimPPDBNumber.Length >= 6 && !String.IsNullOrEmpty(controlHPHCNumber) && claimPPDBNumber.Substring(0, 6).Equals(controlHPHCNumber.Substring(0, 6)))
                {
                    if (IsAValidPlan(drControl, drClaim))
                    {
                        if (!IsPlanOfType(drControl, PlanType.PlanType_4))
                        {
                            continue;
                        }


                        drResultRow = drControl;
                        break;
                    }
                }

            }
            return drResultRow;
        }


        private static bool IsAValidPlan(DataRow drControl, DataRow drClaim)
        {
            bool isAValidPlan = false;

            string hphcNumber = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_HPHC_NUMBER]);
            string controlPPDBNumber = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PPDB_NUMBER]);

            if (!String.IsNullOrEmpty(hphcNumber) && !String.IsNullOrEmpty(controlPPDBNumber))
            {
                if (IsServiceDateWithPlanPeriod(drControl, drClaim))
                {
                    isAValidPlan = true;
                }
            }
            return isAValidPlan;

        }


        private static bool IsServiceDateWithPlanPeriod(DataRow drControl, DataRow drClaim)
        {
            bool serviceDateWithinPlanPeriod = false;
            DateTime serviceFrom = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);

            #region ServiceDate should be after PlanBeginDate
            string planBeginDateStr = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PPDB_BEGIN_DATE]);
            if (!String.IsNullOrEmpty(planBeginDateStr))
            {
               
                DateTime ppdbBeginDate = Convert.ToDateTime(planBeginDateStr);
                if (serviceFrom >= ppdbBeginDate)
                {
                    serviceDateWithinPlanPeriod = true;
                }
            }
            else
            {
                serviceDateWithinPlanPeriod = true;
            }
            #endregion ServiceDate should be after PlanBeginDate


            if (serviceDateWithinPlanPeriod)
            {
                #region ServiceDate should be before PlanPayThruDate
                serviceDateWithinPlanPeriod = false;

                //Assumption: PayThruDate will always be listed in Control file
                string planPayThruDateStr = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PAY_THRU_DATE]);
                DateTime payThruDate = Convert.ToDateTime(planPayThruDateStr);
                if (serviceFrom <= payThruDate)
                {
                    serviceDateWithinPlanPeriod = true;
                }

                #endregion ServiceDate should be before PlanPayThruDate
            }

            return serviceDateWithinPlanPeriod;
        }
               
        
        private static bool IsPlanSpecificToThisDivision(DataRow drControl, DataRow drClaim)
        {
            bool planIsSpecificToDivision = false;

            if (drControl != null)
            {
                if (IsPlanBasedOnDivision(drControl))
                {
                    string controlDivision = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PLAN_DIVISION]);
                    if (String.IsNullOrEmpty(controlDivision))
                    {
                        string planTypeStr = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PLAN_TYPE]);
                        string ppdbNumber = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PPDB_NUMBER]);
                        StringBuilder errMsg = new StringBuilder(GDI_Constants.MSG_MISSING_PLAN_DIVISION).Append(planTypeStr).Append(" for PPDB # ").Append(ppdbNumber);
                        throw new ApplicationException(errMsg.ToString());
                    }
                    else
                    {
                        string claimDivision = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_DIVISION_ID]);
                        if (PassesDivisionRule(controlDivision, claimDivision))
                        {
                            planIsSpecificToDivision = true;
                        }

                    }
                }
            }
            return planIsSpecificToDivision;
        }


        private static bool IsPlanBasedOnCoins(DataRow drControl, DataRow drClaim)
        {
            bool planIsBasedOnCoins = false;
            if (drControl != null)
            {
                planIsBasedOnCoins = GDI_Helper.GetBooleanValue(drControl[GDI_Constants.DBCOLUMN_CONTROL_PLAN_IS_BASED_ON_COINSURANCE]);
            }
            return planIsBasedOnCoins;
        }


        private static bool IsPlanBasedOnCopay(DataRow drControl, DataRow drClaim)
        {
            bool planIsBasedOnCopay = false;
            if (drControl != null)
            {
                planIsBasedOnCopay = GDI_Helper.GetBooleanValue(drControl[GDI_Constants.DBCOLUMN_CONTROL_PLAN_IS_BASED_ON_COPAY]);
            }
            return planIsBasedOnCopay;
        }


        private static bool IsPlanOfType(DataRow drControl, PlanType planType)
        {
            bool planIsOfGivenType = false;
            string controlPlanTypeStr = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PLAN_TYPE]);
            PlanType controlPlanType = (PlanType)(Enum.Parse(typeof(PlanType), controlPlanTypeStr));

            if (controlPlanType.Equals(planType))
            {
                planIsOfGivenType = true;
            }

            return planIsOfGivenType;
        }


        private static bool IsPlanBasedOnDivision(DataRow drControl)
        {
            bool planIsBasedOnDivision = false;
            if (drControl != null)
            {
                planIsBasedOnDivision = GDI_Helper.GetBooleanValue(drControl[GDI_Constants.DBCOLUMN_CONTROL_PLAN_IS_BASED_ON_DIVISION]);
            }
            return planIsBasedOnDivision;
        }
        

        private static bool PassesDivisionRule(string controlDivision, string claimDivision)
        {
            DivisionModifierRule divModifierRule = GetDivisionModifier(controlDivision);
            bool pass = false;

            int controlDivisionId = Convert.ToInt32(controlDivision.Substring(1));
            int claimDivisionId = Convert.ToInt32(claimDivision);

            switch (divModifierRule)
            {
                case DivisionModifierRule.Equal:
                    if (claimDivisionId == controlDivisionId)
                    {
                        pass = true;
                    }
                    break;

                case DivisionModifierRule.NotEqual:
                    if (claimDivisionId != controlDivisionId)
                    {
                        pass = true;
                    }
                    break;

                case DivisionModifierRule.GreaterThan:
                    if (claimDivisionId > controlDivisionId)
                    {
                        pass = true;
                    }
                    break;
                case DivisionModifierRule.None:
                    StringBuilder errMsg = new StringBuilder(GDI_Constants.MSG_INVALID_DIVISION_MODIFIER).Append(": ").Append(divModifierRule);
                    throw new ApplicationException(errMsg.ToString());
            }
            return pass;

        }


        private static DivisionModifierRule GetDivisionModifier(string controlDivision)
        {
            DivisionModifierRule divModifierRule = DivisionModifierRule.None;
            string divModifierSymbol = controlDivision.Substring(0, 1);
            foreach (DivisionModifierRule key in divisionModifierTable.Keys)
            {
                if (divisionModifierTable[key].Equals(divModifierSymbol))
                {
                    divModifierRule = key;

                }
            }
            return divModifierRule;
        }
        

        private static bool PlanHasDeductible(DataRow drControl, DataRow drClaim)
        {   
             bool hasDeductible=false; //default is true for HasDeductible

             if (drControl != null)
             {
                 hasDeductible = GDI_Helper.GetBooleanValue(drControl[GDI_Constants.DBCOLUMN_CONTROL_HAS_DEDUCTIBLE], true);
             }

             return hasDeductible;  
        }

        
        private static bool PlanHasCoins(DataRow drControl, DataRow drClaim)
        {
            bool hasCoins=false; //default is false for HasCoins
            if (drControl != null)
            {
                hasCoins = GDI_Helper.GetBooleanValue(drControl[GDI_Constants.DBCOLUMN_CONTROL_HAS_COINSURANCE]);
            }
            return hasCoins;
        }


        private static bool PlanHasCopay(DataRow drControl, DataRow drClaim)
        {
            bool hasCopay = false; //default is false for HasCopay
            if (drControl != null)
            {
                string serviceType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);
                if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
                {
                    hasCopay = GDI_Helper.GetBooleanValue(drControl[GDI_Constants.DBCOLUMN_CONTROL_HAS_MED_COPAY]);
                }
                else
                {
                    hasCopay = GDI_Helper.GetBooleanValue(drControl[GDI_Constants.DBCOLUMN_CONTROL_HAS_PHARMA_COPAY]);
                }
            }
            return hasCopay;
        }


        #endregion determining PlanRow(s) before insert


        #region setting Plan Info in Claim before insert

        private static void AddControlInfo(DataRow drControlForDeductible, DataRow drControlForCoins, DataRow drControlForCopay, DataRow drClaim)
        {
    
            SetFullPPDBNumber(drControlForDeductible, drControlForCoins, drControlForCopay, drClaim);
                                            
            SetEarliestPayThruDate(drControlForDeductible, drControlForCoins, drControlForCopay, drClaim); // for GDISDF flag purposes
            
            PatientSSNIsEmbeddedFlag(drControlForDeductible, drControlForCoins, drControlForCopay, drClaim);
          
            SetHasPharmacyFileFlag(drControlForDeductible, drControlForCoins, drControlForCopay, drClaim);

            ReduceCopay(drControlForCopay, drClaim);
            
        }


        private static string GetPPDBNumberBasedOnPlanType(DataRow drControl, DataRow drClaim)
        {
            StringBuilder ppdbNumber = null;

            if (drControl != null)
            {
                ppdbNumber = new StringBuilder(Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PPDB_NUMBER]));
                string planTypeStr = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PLAN_TYPE]);
                PlanType planType = (PlanType)(Enum.Parse(typeof(PlanType), planTypeStr));

                string planName = GetPlanName(drControl, planType);
                string ppdbSuffix = planSuffixTable[planType];
                ppdbNumber = ppdbNumber.Append(planName).Append(ppdbSuffix);
            }

            return ppdbNumber.ToString();
        }


        private static string GetPlanName(DataRow drControl, PlanType planType)
        {
            string planName = PLAN_TYPE_4_NAME;
            if (planType != PlanType.PlanType_4) //since for Plan 4, PlanName is null in control file
            {
                planName = Convert.ToString(drControl[GDI_Constants.DBCOLUMN_CONTROL_PLAN_NAME]);
            }
            return planName;
        }


        private static void SetEarliestPayThruDate(DataRow drControlForDeductible, DataRow drControlForCoins, DataRow drControlForCopay, DataRow drClaim)
        {
            double deductible = GDI_Helper.GetDoubleValue(drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE]);
            double coins = GDI_Helper.GetDoubleValue(drClaim[CoreConstants.DBCOLUMN_COINS]);
            double copay = GDI_Helper.GetDoubleValue(drClaim[CoreConstants.DBCOLUMN_COPAY]);

            DateTime payThruDate = DateTime.MaxValue;

            if (deductible != 0 && drControlForDeductible != null)
            {
                DateTime payThruDateForDeductible = Convert.ToDateTime(drControlForDeductible[GDI_Constants.DBCOLUMN_CONTROL_PAY_THRU_DATE]);
                payThruDate = payThruDateForDeductible;
            }

            if (coins != 0 && drControlForCoins != null)
            {
                DateTime payThruDateForCoins = Convert.ToDateTime(drControlForCoins[GDI_Constants.DBCOLUMN_CONTROL_PAY_THRU_DATE]);
                if (payThruDateForCoins < payThruDate)
                {
                    payThruDate = payThruDateForCoins;
                }
            }


            if (copay != 0 && drControlForCopay != null)
            {
                DateTime payThruDateForCopay = Convert.ToDateTime(drControlForCopay[GDI_Constants.DBCOLUMN_CONTROL_PAY_THRU_DATE]);
                if (payThruDateForCopay < payThruDate)
                {
                    payThruDate = payThruDateForCopay;
                }
            }


            if (!payThruDate.Equals(DateTime.MaxValue))
            {
                drClaim[GDI_Constants.DBCOLUMN_PAY_THRU_DATE] = payThruDate;
            }

        }


        private static int GetBitRepresentation(DataRow drControlForDeductible, DataRow drControlForCoins, DataRow drControlForCopay, string columnName)
        {
            int forClaim = 0;
            if (drControlForDeductible != null)
            {
                bool flagForDeductible = GDI_Helper.GetBooleanValue(drControlForDeductible[columnName]);
                if (flagForDeductible)
                {
                    forClaim = forClaim | bitPositionForFieldsBasedOnAmountType[ClaimAmountType.Deductible];
                }
            }


            if (drControlForCoins != null)
            {
                bool flagForCoins = GDI_Helper.GetBooleanValue(drControlForCoins[columnName]);
                if (flagForCoins)
                {
                    forClaim = forClaim | bitPositionForFieldsBasedOnAmountType[ClaimAmountType.Coins];
                }
            }


            if (drControlForCopay != null)
            {
                bool flagForCopay = GDI_Helper.GetBooleanValue(drControlForCopay[columnName]);
                if (flagForCopay)
                {
                    forClaim = forClaim | bitPositionForFieldsBasedOnAmountType[ClaimAmountType.Copay];
                }
            }
            return forClaim;
        }

        
        private static void SetFullPPDBNumber(DataRow drControlForDeductible, DataRow drControlForCoins, DataRow drControlForCopay, DataRow drClaim)
        {
            string planId = null;
            if (drControlForDeductible != null)
            {
                string ppdbNumberForDeductible = GetPPDBNumberBasedOnPlanType(drControlForDeductible, drClaim);
                drClaim[GDI_Constants.DBCOLUMN_PLAN_FOR_DEDUCTIBLE] = ppdbNumberForDeductible;
                planId = (planId == null) ? ppdbNumberForDeductible : planId;
            }
            if (drControlForCopay != null)
            {
                string ppdbNumberForCopay = GetPPDBNumberBasedOnPlanType(drControlForCopay, drClaim);
                drClaim[GDI_Constants.DBCOLUMN_PLAN_FOR_COPAY] = ppdbNumberForCopay;
                planId = (planId == null) ? ppdbNumberForCopay : planId;
            }
            if (drControlForCoins != null)
            {
                string ppdbNumberForCoins = GetPPDBNumberBasedOnPlanType(drControlForCoins, drClaim);
                drClaim[GDI_Constants.DBCOLUMN_PLAN_FOR_COINSURANCE] = ppdbNumberForCoins;
                planId = (planId == null) ? ppdbNumberForCoins : planId;
            }

            //although the value in this column is not used,  this is done so that they do not get flagged as INVPLAN
            if (planId != null)
            {
                drClaim[CoreConstants.DBCOLUMN_PLAN_ID] = planId;
            }
        }


        private static void PatientSSNIsEmbeddedFlag(DataRow drControlForDeductible, DataRow drControlForCoins, DataRow drControlForCopay, DataRow drClaim)
        {
            int patientSSNIsEmbedded = GetBitRepresentation(drControlForDeductible, drControlForCoins, drControlForCopay, GDI_Constants.DBCOLUMN_CONTROL_SSN_IS_EMBEDDED);
            drClaim[GDI_Constants.DBCOLUMN_PATIENT_SSN_EMBEDDED] = patientSSNIsEmbedded;
        }


        private static void SetHasPharmacyFileFlag(DataRow drControlForDeductible, DataRow drControlForCoins, DataRow drControlForCopay, DataRow drClaim)
        {
            int hasPharmacyFile = GetBitRepresentation(drControlForDeductible, drControlForCoins, drControlForCopay, GDI_Constants.DBCOLUMN_CONTROL_HAS_PHARMACY_FILE);
            if (hasPharmacyFile > 0)
            {
                drClaim[GDI_Constants.DBCOLUMN_HAS_PHARMACY_FILE] = true;
            }
            else
            {
                drClaim[GDI_Constants.DBCOLUMN_HAS_PHARMACY_FILE] = false;
            }
        }


        private static void ReduceCopay(DataRow drControlForCopay, DataRow drClaim)
        {
            if (drControlForCopay != null)
            {
                double copayReductionAmount = Helper.GetDoubleValue(drControlForCopay, GDI_Constants.DBCOLUMN_CONTROL_COPAY_REDUCTION_AMOUNT);
                double copay = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);

                if (copayReductionAmount > 0 && copay>0)
                {
                    copayReductionAmount = copayReductionAmount / 100;
                    drClaim[GDI_Constants.DBCOLUMN_COPAY_REDUCTION_AMOUNT] = copayReductionAmount;

                    if (ALLOWED_COPAYS_FOR_REDUCTION.Contains(copay))
                    {
                        drClaim[CoreConstants.DBCOLUMN_COPAY] = copay - copayReductionAmount;
                    }
                    else
                    {
                        drClaim[CoreConstants.DBCOLUMN_COPAY] = 0;

                        string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);

                        StringBuilder msg = new StringBuilder(GDI_Constants.MSG_COPAY_RESET_TO_ZERO);
                        msg.Append(" for Claim ").Append(claimNumber);
                        msg.Append(", Copay=").Append(copay).Append(", CopayReductionAmount =").Append(copayReductionAmount);

                        Console.WriteLine(msg.ToString());
                        log.Warn(msg.ToString());

                    }
                }
            }
        }
               

        #endregion setting Control Info in Claim before insert


        #region massaging claim during claim gen

        private static bool SetDeductible(DataRow drClaim, DataTable dtSplitClaim)
        {
            bool hasDeductible = false;

            double deductible = GDI_Helper.GetDoubleValue(drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE]);
            if (deductible != 0)
            {
               
                string planIdToBeUsedForDeductible = Convert.ToString(drClaim[GDI_Constants.DBCOLUMN_PLAN_FOR_DEDUCTIBLE]);
                string processed = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROCESSED]);
             
                if (!String.IsNullOrEmpty(planIdToBeUsedForDeductible))
                {
                    drClaim[CoreConstants.DBCOLUMN_PLAN_ID] = drClaim[GDI_Constants.DBCOLUMN_PLAN_FOR_DEDUCTIBLE];
                    SetPatientSSN(drClaim, ClaimAmountType.Deductible);
                    drClaim[GDI_Constants.DBCOLUMN_CLAIM_TYPE] = GDI_Constants.CLAIM_TYPE_DEDUCTIBLE;
                    drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = deductible;

                    hasDeductible = true;
                }
                else if (processed != null && !processed.Equals(ClaimConstants.CLAIM_PROCESSED_TOBEDONE))
                {
                    drClaim[GDI_Constants.DBCOLUMN_CLAIM_TYPE] = GDI_Constants.CLAIM_TYPE_DEDUCTIBLE;
                    drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = deductible;
                    hasDeductible = true;
                }
                else
                {   
                    drClaim[CoreConstants.DBCOLUMN_PROCESSED] = GDI_Constants.CLAIM_PROCESSED_DEDUCTIBLE_FLAG_NOT_SET;

                    StringBuilder msg = new StringBuilder(GDI_Constants.MSG_DEDUCTIBLE_FLAG_NOT_SET);
                    string id = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ID]);
                    string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                    string claimRecordNum = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER]);
                    string adjustmenttype = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
                    string ppdbNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PLAN_ID]);
                    msg.Append(" for ID=").Append(id).Append(", ClaimNumber=").Append(claimNumber).Append(", ClaimRecordNum=").Append(claimRecordNum).Append(", AdjustmentType=").Append(adjustmenttype).Append(", PPDBNumber=").Append(ppdbNumber);
                    log.Warn(msg.ToString());
                    
                }
            }
            return hasDeductible;
        }


        private static bool SetCoinsurance(DataRow drClaim, DataTable dtSplitClaim, bool hasDeductible)
        {
            bool hasCoins = false;
            double coins = GDI_Helper.GetDoubleValue(drClaim[CoreConstants.DBCOLUMN_COINS]);
            if (coins != 0)
            {
                string planIdToBeUsedForCoinsurance = Convert.ToString(drClaim[GDI_Constants.DBCOLUMN_PLAN_FOR_COINSURANCE]);
                string processed = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROCESSED]);

                if (!String.IsNullOrEmpty(planIdToBeUsedForCoinsurance))
                {
                    DataRow drCoinsRow = drClaim;
                    if (hasDeductible)
                    {
                        dtSplitClaim.ImportRow(drClaim);
                        drCoinsRow = dtSplitClaim.Rows[dtSplitClaim.Rows.Count - 1];
                    }

                    drCoinsRow[CoreConstants.DBCOLUMN_PLAN_ID] = drClaim[GDI_Constants.DBCOLUMN_PLAN_FOR_COINSURANCE];
                    SetPatientSSN(drCoinsRow, ClaimAmountType.Coins);
                    drCoinsRow[GDI_Constants.DBCOLUMN_CLAIM_TYPE] = GDI_Constants.CLAIM_TYPE_COINSURANCE;
                    drCoinsRow[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = coins;
                    hasCoins = true;
                }
                else if (processed != null && !processed.Equals(ClaimConstants.CLAIM_PROCESSED_TOBEDONE))
                {
                    drClaim[GDI_Constants.DBCOLUMN_CLAIM_TYPE] = GDI_Constants.CLAIM_TYPE_COINSURANCE;
                    drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = coins;
                    hasCoins = true;
                }
                else
                {
                    if (!hasDeductible)
                    {
                        drClaim[CoreConstants.DBCOLUMN_PROCESSED] = GDI_Constants.CLAIM_PROCESSED_COINSURANCE_FLAG_NOT_SET;
                    
                        StringBuilder msg = new StringBuilder(GDI_Constants.MSG_COINSURANCE_FLAG_NOT_SET);
                        string id = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ID]);
                        string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                        string claimRecordNum = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER]);
                        string adjustmenttype = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
                        string ppdbNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PLAN_ID]);
                        msg.Append(" for ID=").Append(id).Append(", ClaimNumber=").Append(claimNumber).Append(", ClaimRecordNum=").Append(claimRecordNum).Append(", AdjustmentType=").Append(adjustmenttype).Append(", PPDBNumber=").Append(ppdbNumber);
                        log.Warn(msg.ToString());
                    }
                }
            }

            return hasCoins;
        }


        private static bool SetCopay(DataRow drClaim, DataTable dtSplitClaim, bool hasDeductible, bool hasCoinsurance)
        {
          
            bool hasCopay = false;

            double copay = GDI_Helper.GetDoubleValue(drClaim[CoreConstants.DBCOLUMN_COPAY]);
            if (copay != 0)
            {
                string planIdToBeUsedForCopay = Convert.ToString(drClaim[GDI_Constants.DBCOLUMN_PLAN_FOR_COPAY]);
                string processed = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROCESSED]);

                if (!String.IsNullOrEmpty(planIdToBeUsedForCopay))
                {
                     DataRow drCopayRow = drClaim;
                     if (hasDeductible | hasCoinsurance)
                     {
                         dtSplitClaim.ImportRow(drClaim);
                         drCopayRow = dtSplitClaim.Rows[dtSplitClaim.Rows.Count - 1];
                     }

                     drCopayRow[CoreConstants.DBCOLUMN_PLAN_ID] = drClaim[GDI_Constants.DBCOLUMN_PLAN_FOR_COPAY];
                     SetPatientSSN(drCopayRow, ClaimAmountType.Copay);

                     drCopayRow[GDI_Constants.DBCOLUMN_CLAIM_TYPE] = GDI_Constants.CLAIM_TYPE_COPAY;
                     drCopayRow[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = copay;
                     hasCopay = true;
                }
                else if (processed!=null && !processed.Equals(ClaimConstants.CLAIM_PROCESSED_TOBEDONE))
                {
                    drClaim[GDI_Constants.DBCOLUMN_CLAIM_TYPE] = GDI_Constants.CLAIM_TYPE_COPAY;
                    drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = copay;
                    hasCopay = true;
                }
                else
                {
                    if (!hasDeductible && !hasCoinsurance)
                    {
                        drClaim[CoreConstants.DBCOLUMN_PROCESSED] = GDI_Constants.CLAIM_PROCESSED_COPAY_FLAG_NOT_SET;
                   
                        StringBuilder msg = new StringBuilder(GDI_Constants.MSG_COPAY_FLAG_NOT_SET);
                        string id = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ID]);
                        string claimNumber= Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                        string claimRecordNum = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER]);
                        string adjustmenttype = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
                        string ppdbNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PLAN_ID]);
                        msg.Append(" for ID=").Append(id).Append(", ClaimNumber=").Append(claimNumber).Append(", ClaimRecordNumber=").Append(claimRecordNum).Append(", AdjustmentType=").Append(adjustmenttype).Append(", PPDBNumber=").Append(ppdbNumber);
                        log.Warn(msg.ToString());
                    }
                }
            }
            return hasCopay;
        }

        
        private static void SetPatientSSN(DataRow drClaim, ClaimAmountType amountType)
        {
            string patientSSN = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PATIENT_SSN]);
            if (patientSSN != null && patientSSN.Equals(SSN_UNKNOWN))
            {
                int isPatientSSNEmbedded = Convert.ToInt16(drClaim[GDI_Constants.DBCOLUMN_PATIENT_SSN_EMBEDDED]);
                if ((isPatientSSNEmbedded & bitPositionForFieldsBasedOnAmountType[amountType])>0)
                {
                    drClaim[CoreConstants.DBCOLUMN_PATIENT_SSN] = DBNull.Value;
                }
                else
                {
                    drClaim[CoreConstants.DBCOLUMN_PATIENT_SSN] = drClaim[CoreConstants.DBCOLUMN_PAYOR_ID];
                }
            }
        }


        private static IDictionary<string, List<int>> RemoveFlaggedRows(DataTable dtClaim, ICollection<int> processedClaims)
        {
            IDictionary<string, List<int>> filteredIds = new Dictionary<string, List<int>>();
            List<int> claimsWithNoCopayFlag = new List<int>();
            List<int> claimsWithNoCoinsFlag = new List<int>();
            List<int> claimsWithNoDeductibleFlag = new List<int>();
            filteredIds.Add(GDI_Constants.CLAIM_PROCESSED_COPAY_FLAG_NOT_SET, claimsWithNoCopayFlag);
            filteredIds.Add(GDI_Constants.CLAIM_PROCESSED_COINSURANCE_FLAG_NOT_SET, claimsWithNoCoinsFlag);
            filteredIds.Add(GDI_Constants.CLAIM_PROCESSED_DEDUCTIBLE_FLAG_NOT_SET, claimsWithNoDeductibleFlag);


            StringBuilder filter = new StringBuilder(CoreConstants.DBCOLUMN_PROCESSED).Append("='").Append(GDI_Constants.CLAIM_PROCESSED_COINSURANCE_FLAG_NOT_SET).Append("' or ").Append(CoreConstants.DBCOLUMN_PROCESSED).Append("='").Append(GDI_Constants.CLAIM_PROCESSED_COPAY_FLAG_NOT_SET).Append("' or ").Append(CoreConstants.DBCOLUMN_PROCESSED).Append("='").Append(GDI_Constants.CLAIM_PROCESSED_DEDUCTIBLE_FLAG_NOT_SET).Append("' ");
            DataRow[] drDeleteList = dtClaim.Select(filter.ToString());
            if (drDeleteList != null && drDeleteList.Length > 0)
            {
                foreach (DataRow drDelete in drDeleteList)
                {
                    int id = Convert.ToInt32(drDelete[CoreConstants.DBCOLUMN_ID]);
                    string flag = Convert.ToString(drDelete[CoreConstants.DBCOLUMN_PROCESSED]);

                    dtClaim.Rows.Remove(drDelete);
                    processedClaims.Remove(id);


                    if (flag.Equals(GDI_Constants.CLAIM_PROCESSED_COPAY_FLAG_NOT_SET))
                    {
                        claimsWithNoCopayFlag.Add(id);
                    }
                    else if (flag.Equals(GDI_Constants.CLAIM_PROCESSED_COINSURANCE_FLAG_NOT_SET))
                    {
                        claimsWithNoCoinsFlag.Add(id);
                    }
                    else
                    {
                        claimsWithNoDeductibleFlag.Add(id);
                    }
                }
                dtClaim.AcceptChanges();

                StringBuilder msg = new StringBuilder("Removed ").Append(drDeleteList.Length).Append(" claims since Deductible/Coinsurance/Copay flag is not set in Control File.");
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());
            }


            return filteredIds;


        }

        #endregion massaging claim during claim gen



    }
}
