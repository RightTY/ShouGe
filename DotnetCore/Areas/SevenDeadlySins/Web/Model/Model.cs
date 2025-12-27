using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotnetCore.Areas.SevenDeadlySins.Web.Model
{
    /// <summary>
    /// 騎士團Model
    /// </summary>
    public class GulidModel
    {
        /// <summary>
        /// 騎士團ID
        /// </summary>
        public int GuildID { get; set; }
        /// <summary>
        /// 騎士團名稱
        /// </summary>
        public string GuildName { get; set; }
    }
}
