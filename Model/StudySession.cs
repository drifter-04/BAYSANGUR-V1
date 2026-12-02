using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAYSANGUR_V1._0.Model
{
    public class StudySession
    {
        public int SessionID { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int PausedSeconds { get; set; }
    }
}
