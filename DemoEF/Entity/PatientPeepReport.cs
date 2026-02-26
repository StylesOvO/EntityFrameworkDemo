using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Entity
{
    [Table("PatientPeepReport")]
    public class PatientPeepReport
    {
        #region 私有字段
        private DateTime printTime = DateTime.Now;
        private DateTime reportTime = DateTime.Now;
        private string patName = string.Empty;
        private string patGender = string.Empty;
        private string patAge = string.Empty;
        private string patHeight = string.Empty;
        private string patWeight = string.Empty;
        private string patPosture = string.Empty;
        private string diagnosisID = string.Empty;

        private double downInitPeep;
        private double downGapTime;
        private double downGapPeep;
        private double downFinalPeep;

        private string breathComplImgBase64 = string.Empty;
        private string uniformTidalImgBase64 = string.Empty;
        private double breathComplPeep;
        private double breathCompl;//最大呼吸系统顺应性值
        private double uniformTidalPeep;//均匀通气图时的Peep值

        private string hyperImgBase64 = string.Empty;
        private string collapseImgBase64 = string.Empty;

        private string hyperCollapseLineImgBase64 = string.Empty;
        private double hyperCollapsePeep;

        private string rvdImgBase64 = string.Empty;
        private string rvdAnalysisImgBase64 = string.Empty;

        private double rvdPeep;
        private string rvd = string.Empty;
        private string rvdLocaArea = string.Empty;

        private string conclusion = string.Empty;
        private string cLHImpAndPrssrImgPath = string.Empty;
        private string cLHTidalImgPath = string.Empty;

        private string cLLPHPImgPath = string.Empty;
        private string cWLImpAndPrssrImgPath = string.Empty;

        private string cWLTidalImgPath = string.Empty;
        private string cwinlossImgPath = string.Empty;
        #endregion

        #region 属性
        public DateTime PrintTime { get => printTime; set => printTime = value; }
        public DateTime ReportTime { get => reportTime; set => reportTime = value; }
        public string PatName { get => patName; set => patName = value; }
        public string PatGender { get => patGender; set => patGender = value; }
        public string PatAge { get => patAge; set => patAge = value; }
        public string PatHeight { get => patHeight; set => patHeight = value; }
        public string PatWeight { get => patWeight; set => patWeight = value; }
        public string PatPosture { get => patPosture; set => patPosture = value; }
        [Key]
        public string DiagnosisID { get => diagnosisID; set => diagnosisID = value; }
        /// <summary>
        /// Peep递减法初始Peep值
        /// </summary>
        public double DownInitPeep { get => downInitPeep; set => downInitPeep = value; }
        /// <summary>
        /// Peep递减法间隔时间段
        /// </summary>
        public double DownGapTime { get => downGapTime; set => downGapTime = value; }
        /// <summary>
        /// Peep递减法Peep步进值
        /// </summary>
        public double DownGapPeep { get => downGapPeep; set => downGapPeep = value; }
        /// <summary>
        /// Peep递减法Peep最终值
        /// </summary>
        public double DownFinalPeep { get => downFinalPeep; set => downFinalPeep = value; }
        /// <summary>
        /// 呼吸系统顺应性折线图
        /// </summary>
        public string BreathComplImgBase64 { get => breathComplImgBase64; set => breathComplImgBase64 = value; }
        /// <summary>
        /// 通气均匀潮气图
        /// </summary>
        public string UniformTidalImgBase64 { get => uniformTidalImgBase64; set => uniformTidalImgBase64 = value; }
        /// <summary>
        /// 呼吸系统顺应性最大值时Peep值
        /// </summary>
        public double BreathComplPeep { get => breathComplPeep; set => breathComplPeep = value; }
        /// <summary>
        /// 呼吸系统顺应性值
        /// </summary>
        public double BreathCompl { get => breathCompl; set => breathCompl = value; }
        /// <summary>
        /// 通气均匀时Peep值
        /// </summary>
        public double UniformTidalPeep { get => uniformTidalPeep; set => uniformTidalPeep = value; }
        /// <summary>
        /// 膨胀图
        /// </summary>
        public string HyperImgBase64 { get => hyperImgBase64; set => hyperImgBase64 = value; }
        /// <summary>
        /// 塌陷图
        /// </summary>
        public string CollapseImgBase64 { get => collapseImgBase64; set => collapseImgBase64 = value; }
        /// <summary>
        /// 膨胀塌陷折现图
        /// </summary>
        public string HyperCollapseLineImgBase64 { get => hyperCollapseLineImgBase64; set => hyperCollapseLineImgBase64 = value; }
        /// <summary>
        /// 膨胀塌陷最优时Peep值
        /// </summary>
        public double HyperCollapsePeep { get => hyperCollapsePeep; set => hyperCollapsePeep = value; }
        /// <summary>
        /// RVD图
        /// </summary>
        public string RvdImgBase64 { get => rvdImgBase64; set => rvdImgBase64 = value; }
        /// <summary>
        /// RVD分析折线图
        /// </summary>
        public string RvdAnalysisImgBase64 { get => rvdAnalysisImgBase64; set => rvdAnalysisImgBase64 = value; }
        /// <summary>
        /// RVD Peep值
        /// </summary>
        public double RvdPeep { get => rvdPeep; set => rvdPeep = value; }
        /// <summary>
        /// RVD值
        /// </summary>
        public string Rvd { get => rvd; set => rvd = value; }
        /// <summary>
        /// RVD定位区域
        /// </summary>
        public string RvdLocaArea { get => rvdLocaArea; set => rvdLocaArea = value; }
        /// <summary>
        /// 结论
        /// </summary>
        public string Conclusion { get => conclusion; set => conclusion = value; }
        public string CLHImpAndPrssrImgPath { get => cLHImpAndPrssrImgPath; set => cLHImpAndPrssrImgPath = value; }
        public string CLHTidalImgPath { get => cLHTidalImgPath; set => cLHTidalImgPath = value; }
        public string CLLPHPImgPath { get => cLLPHPImgPath; set => cLLPHPImgPath = value; }
        public string CWLImpAndPrssrImgPath { get => cWLImpAndPrssrImgPath; set => cWLImpAndPrssrImgPath = value; }
        public string CWLTidalImgPath { get => cWLTidalImgPath; set => cWLTidalImgPath = value; }
        public string CwinlossImgPath { get => cwinlossImgPath; set => cwinlossImgPath = value; }
        #endregion
    }
}
