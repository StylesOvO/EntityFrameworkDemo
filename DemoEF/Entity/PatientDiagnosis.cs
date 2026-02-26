using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Entity
{
    [Table("PatientDiagnosis")]
    public class PatientDiagnosis : ICloneable
    {
        #region 私有属性
        private int patDataID;
        private int testParamID;
        private string patientID;
        private bool isContainReport = false;
        private DateTime startTime;
        private DateTime endTime;
        private string patName;
        private string diagnosisResult;
        private byte[] imageData;
        private string diagnosisID = ""; //数据文件ID，对应数据文件名称
        private string reportPath;
        private string imagesPath;
        private string pdfPath;
        private DateTime refStartTime;
        private DateTime refMarkerStartTime;
        private DateTime refMarkerMidTime;
        private DateTime refMarkerEndTime;
        private DateTime compStartTime;
        private DateTime compMarkerStartTime;
        private DateTime compMarkerMidTime;
        private DateTime compMarkerEndTime;
        private string roiParams;
        private bool isPeep;
        private int stimMode;
        private string ventilationModel;
        private bool isDelet = false;

        #endregion

        #region 属性
        [Key]
        public string PatientID { get => patientID; set => patientID = value; }
        public DateTime StartTime { get => startTime; set => startTime = value; }
        public DateTime EndTime { get => endTime; set => endTime = value; }
        public string PatName { get => patName; set => patName = value; }
        public string DiagnosisResult { get => diagnosisResult; set => diagnosisResult = value; }
        public byte[] ImageData { get => imageData; set => imageData = value; }
        public int TestParamID { get => testParamID; set => testParamID = value; }
        public int PatDataID { get => patDataID; set => patDataID = value; }
        public string DiagnosisID
        {
            get => diagnosisID;
            set => diagnosisID = value;
        }
        public bool IsContainReport { get => isContainReport; set => isContainReport = value; }
        public DateTime RefStartTime { get => refStartTime; set => refStartTime = value; }
        public DateTime RefMarkerStartTime { get => refMarkerStartTime; set => refMarkerStartTime = value; }
        public DateTime RefMarkerMidTime { get => refMarkerMidTime; set => refMarkerMidTime = value; }
        public DateTime RefMarkerEndTime { get => refMarkerEndTime; set => refMarkerEndTime = value; }
        public DateTime CompStartTime { get => compStartTime; set => compStartTime = value; }
        public DateTime CompMarkerStartTime { get => compMarkerStartTime; set => compMarkerStartTime = value; }
        public DateTime CompMarkerMidTime { get => compMarkerMidTime; set => compMarkerMidTime = value; }
        public DateTime CompMarkerEndTime { get => compMarkerEndTime; set => compMarkerEndTime = value; }
        /// <summary>
        /// 报告文件路径
        /// </summary>
        public string ReportPath { get => reportPath; set => reportPath = value; }
        /// <summary>
        /// 图像文件路径
        /// </summary>
        public string ImagesPath { get => imagesPath; set => imagesPath = value; }
        public string PdfPath { get => pdfPath; set => pdfPath = value; }
        public bool IsPeep { get => isPeep; set => isPeep = value; }
        public string ROIParams { get => roiParams; set => roiParams = value; }
        public int StimMode { get => stimMode; set => stimMode = value; }
        public string VentilationModel { get => ventilationModel; set => ventilationModel = value; }
        public string Duration
        {
            get
            {
                double dis = Math.Ceiling(EndTime.Subtract(StartTime).TotalMinutes);
                if (dis >= 0)
                    return dis.ToString() + "分钟";
                return "";
            }
        }

        public bool IsDelete { get => isDelet; set => isDelet = value; }
        #endregion

        public object Clone()
        {
            var clone = (PatientDiagnosis)this.MemberwiseClone();

            // 深拷贝 ImageData 字段
            if (this.ImageData != null)
            {
                clone.ImageData = new byte[this.ImageData.Length];
                Array.Copy(this.ImageData, clone.ImageData, this.ImageData.Length);
            }
            else
            {
                clone.ImageData = null;
            }

            return clone;
        }
    }

}
