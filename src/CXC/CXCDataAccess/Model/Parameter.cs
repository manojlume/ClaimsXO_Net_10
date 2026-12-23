using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CXCDataAccess.Model
{
    public class Parameter
    {
        public string Name { get; set; }
        public object Value { get; set; }
        public string Type { get; set; }
        public bool IsAList { get; set; }

        public Parameter(string name, object value, string type)
        {
            this.Name = name;
            this.Value = value;
            this.Type = type;
            IsAList = false;
        }

        public Parameter(string name, object value, string type, bool isAList)
        {
            this.Name = name;
            this.Value = value;
            this.Type = type;
            IsAList = isAList;
        }


        public override string ToString()
        {
            return this.Name;
        }
    }
}
