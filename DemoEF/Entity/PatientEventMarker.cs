using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Entity
{
    [Table("PatientEventMarker")]
    public class PatientEventMarker
    {
        #region 私有字段
        private int eventID;
        private int testParamID;
        private string patName;
        private DateTime eventDate;
        private string eventDescription;
        #endregion

        #region 属性
        /// <summary>
        /// 患者姓名
        /// </summary>
        public string PatName
        {
            get { return patName; }
            set { patName = value; }
        }
        /// <summary>
        /// 事件ID 主键
        /// </summary>
        [Key]
        public int EventID
        {
            get { return eventID; }
            set { eventID = value; }
        }
        /// <summary>
        /// 事件姓名
        /// </summary>
        public DateTime EventDate
        {
            get { return eventDate; }
            set { eventDate = value; }
        }
        /// <summary>
        /// 事件描述
        /// </summary>
        public string EventDescription
        {
            get { return eventDescription; }
            set { eventDescription = value; }
        }

        public int TestParamID { get => testParamID; set => testParamID = value; }
        public bool IsDeleted { get; set; }
        #endregion
    }
}
