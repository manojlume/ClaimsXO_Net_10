using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXCCore.Utility
{
    public static class Extensions
    {
        public static IList<String> ToStringList(this String str)
        {
            IList<String> list = null;
            if (!String.IsNullOrEmpty(str))
            {
                list=str.Split(',').ToList<String>();
            }
            return list;
        }


        public static IList<int> ToIntList(this String str)
        {
            IList<int> list = null;
            if (!String.IsNullOrEmpty(str))
            {
                list = new List<int>();
                string[]  items = str.Split(',');
                foreach(string item in items)
                {
                    list.Add(Convert.ToInt32(item));
                }
            }
            return list;
        }
    }   
}
