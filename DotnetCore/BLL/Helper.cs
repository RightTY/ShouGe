using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace DotnetCore.BLL
{
    /// <summary>
    /// Helper
    /// </summary>
    public class Helper
    {
        /// <summary>
        /// GetId
        /// </summary>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static string GetId()
        {

            string Id1 = (new Random(Guid.NewGuid().GetHashCode()).Next(100000)).ToString().Substring(0, 3);

            string Id2 = (new Random(Guid.NewGuid().GetHashCode()).Next(100000)).ToString().Substring(0, 3);

            string Id3 = (new Random(Guid.NewGuid().GetHashCode()).Next(100000)).ToString().Substring(0, 3);

            return Id1 + "," + Id2 + "," + Id3;
        }
    }
}
