using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Entity
{
    [Table("PatientTestParam")]
    public class PatientTestParam : ICloneable
    {
        #region 私有字段
        private int patAge;
        private int testParamID;
        private string patientID;//
        private string patName;//
        private string patGender;//
        private DateTime patBirthDay;//
        private double? patWeight;//
        private double? patHeight;//
        private double? patBust;
        private string patBeltModel;
        private string patDescription = "";
        private string patPosture;//   
        private DateTime createTime;
        private string electrodeSpace;
        private string refEventMarkers;
        #endregion

        #region 属性
        /// <summary>
        /// 患者体重（kg）
        /// </summary>
        public double? PatWeight
        {
            get { return patWeight; }
            set { patWeight = value; }
        }
        /// <summary>
        /// 患者身高（cm）
        /// </summary>
        public double? PatHeight
        {
            get { return patHeight; }
            set { patHeight = value; }
        }
        /// <summary>
        /// 患者电极带大小（cm）
        /// </summary>
        public string PatBeltModel
        {
            get { return patBeltModel; }
            set { patBeltModel = value; }
        }
        /// <summary>
        /// 患者胸围
        /// </summary>
        public double? PatBust
        {
            get { return patBust; }
            set { patBust = value; }
        }

        /// <summary>
        /// 患者电极带间隔（cm）
        /// </summary>
        public string PatDescription
        {
            get { return patDescription; }
            set { patDescription = value; }
        }
        /// <summary>
        /// 患者ID,唯一标识符
        /// </summary>
        public string PatientID
        {
            get { return patientID; }
            set { patientID = value; }
        }
        /// <summary>
        /// 患者姓名
        /// </summary>
        public string PatName
        {
            get { return patName; }
            set { patName = value; }
        }
        /// <summary>
        /// 患者体位姿势
        /// </summary>
        public string PatPosture
        {
            get { return patPosture; }
            set { patPosture = value; }
        }
        /// <summary>
        /// 患者性别
        /// </summary>
        public string PatGender
        {
            get { return patGender; }
            set { patGender = value; }
        }
        /// <summary>
        /// 患者生日
        /// </summary>
        public DateTime PatBirthDay
        {
            get { return patBirthDay; }
            set { patBirthDay = value; }
        }
        [Key]
        public int TestParamID { get => testParamID; set => testParamID = value; }
        public DateTime CreateTime { get => createTime; set => createTime = value; }
        public string DataFolder { get { return CreateTime.ToString("yyyyMMdd") + "_" + testParamID.ToString(); } }

        public int PatAge { get => patAge; set => patAge = value; }
        public string ElectrodeSpace { get => electrodeSpace; set => electrodeSpace = value; }
        /// <summary>
        /// 参考光标参数（该字段不向数据库中保存，仅保存在配置文件中）
        /// </summary>
        public string RefEventMarkers { get => refEventMarkers; set => refEventMarkers = value; }
        public bool IsDeleted { get; set; }

        #endregion

        ///// <summary>
        ///// 获取该患者测试参数下的所有诊断信息
        ///// </summary>
        ///// <returns></returns>
        //public List<PatientDiagnosisInfo> GetPatientDiagnosisInfo()
        //{
        //    return iteBusiness.SelectPatientDiagnosisInfoByTestParamID(TestParamID);
        //}

        ///// <summary>
        ///// 获取该患者测试参数下的所有事件标记
        ///// </summary>
        ///// <returns></returns>
        //public List<PatientEventMarker> GetPatientEventMarkers()
        //{
        //    return iteBusiness.SelectPatEventMarkerByParamID(TestParamID);
        //}
        public bool AreEquals(PatientTestParam s2)
        {
            if (this == null || s2 == null)
                return false;

            return this.PatAge == s2.PatAge && this.PatientID == s2.PatientID && this.PatName == s2.PatName
            && this.PatGender == s2.PatGender && this.PatBirthDay == s2.PatBirthDay && this.PatWeight == s2.PatWeight
            && this.PatBust == s2.PatBust && this.PatBeltModel == s2.PatBeltModel && this.PatHeight == s2.PatHeight
            && this.PatPosture == s2.PatPosture && this.ElectrodeSpace == s2.ElectrodeSpace
            && this.TestParamID == s2.TestParamID;
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
