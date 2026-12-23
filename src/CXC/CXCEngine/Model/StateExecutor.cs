using System;
using System.Reflection;
using System.Text;
using CXCCore;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;

namespace CXCEngine.Model
{
    public class StateExecutor
    {

        public StateExecutor()
        {
        }

        public LifeCycleStateExecutor Get(string state, string tpaId=null,string carrierId=null)
        {
            LifeCycleStateExecutor lcse = null;
            string executorTypeName = ParamReader.GetExecutorParamValue(tpaId, carrierId, state, false);
            if (String.IsNullOrEmpty(executorTypeName ))
            {
                throw new CXCConfigException(new StringBuilder(CoreConstants.MSG_EXECUTOR_NOT_SPECIFIED_IN_CONFIG).Append(" for TPA =").Append(tpaId).Append(" and Carrier = ").Append(carrierId).Append(" and State = ").Append(state).ToString());
            }


            string[] executorTypeNameParts = executorTypeName.Split(',');

            if (executorTypeNameParts == null || executorTypeNameParts.Length < 2)
            {
                throw new CXCConfigException(new StringBuilder(CoreConstants.MSG_INVALID_ASSEMBLY_NAME_SPECIFICATION).Append(": ").Append(executorTypeName).ToString());
            }

            string assemblyPath = executorTypeNameParts[1].Trim();
            AssemblyName assemblyName = AssemblyName.GetAssemblyName(assemblyPath);
            Assembly assembly = Assembly.LoadFrom(assemblyPath);

            Type executorType = assembly.GetType(executorTypeNameParts[0].Trim());
            if (executorType == null)
            {
                throw new CXCConfigException(new StringBuilder(CoreConstants.MSG_INVALID_ASSEMBLY_NAME_SPECIFICATION).Append(": ").Append(executorTypeNameParts[0].Trim()).ToString());
            }

            try
            {
                lcse = (LifeCycleStateExecutor)Activator.CreateInstance(executorType);
            }
            catch (Exception ex)
            {
                throw new CXCException(new CXCExceptionContext { Comment = new StringBuilder(CoreConstants.MSG_UNABLE_TO_LOAD_ASSEMBLY).Append(" ").Append(executorTypeNameParts[0].Trim()).ToString() }, ex);
            }
            
            return lcse;
        }
    }
}
