using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTHDT.Modal
{
    internal class ParseManager : Singleton<ParseManager>
    {
        public bool IntParse(ref int res, string txt)
        {
            return int.TryParse(txt, out res);
        }
        public bool DoubleParse(ref double res, string txt)
        {
            return double.TryParse(txt, out res);
        }
        public bool EnumParse<T>(ref T res, string txt) where T : struct, Enum
        {
            return Enum.TryParse(txt, true, out res);
        }

    }
}
