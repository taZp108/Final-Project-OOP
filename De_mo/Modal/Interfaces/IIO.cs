using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTHDT.Modal
{
    internal interface IIO
    {
        string FilePath { get; set; }
        bool SaveAll(string FilePath);
        bool LoadAll(string FilePath);
    }
}
