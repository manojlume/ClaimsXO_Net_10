using CXCCore;
using CXCCore.Utility.CustomException;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.PayFlex.Utility.Matching
{
    public static class MatchingRuleFactory
    {

        public static IMatchingRule GetMatchingRule(string ruleName)
        {
            IMatchingRule rule=null;
            string typeName = "CXC.PayFlex.Utility.Matching.MatchingRule";

            //if (String.Compare(ruleName, "A1")==0)
            //{
            //    typeName = "CXC.PayFlex.Utility.Matching.MatchingRuleA1";
            //}

            typeName = "CXC.PayFlex.Utility.Matching.MatchingRule" + ruleName;


            //Assembly assembly = Assembly.LoadFrom(assemblyPath);

            Type matchingRuleType = Type.GetType(typeName);


            if (matchingRuleType == null)
            {
                throw new CXCConfigException(new StringBuilder(CoreConstants.MSG_INVALID_ASSEMBLY_NAME_SPECIFICATION).Append(": ").Append(typeName).ToString());
            }

            try
            {

                rule = (IMatchingRule)Activator.CreateInstance(matchingRuleType);
            }
            catch (Exception ex)
            {
                string errorMsg =new StringBuilder(CoreConstants.MSG_UNABLE_TO_LOAD_ASSEMBLY).Append(" ").Append(typeName).Append("\n").Append(ex.Message).Append("\n").Append(ex.StackTrace).ToString();
                throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() });
                
            }

            return rule;
        }
    }
}
