using CXCDataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXCSubstantiationDataExtractor.Utility
{
    public class SqlWithParameters
    {
        private readonly HashSet<Parameter> parameters = new HashSet<Parameter>();

        public string Sql { get; set; }
        public HashSet<Parameter> Parameters { get { return parameters; } }
        public void AddParameter(Parameter parameter)
        {
            parameters.Add(parameter);
        }


    }
}
