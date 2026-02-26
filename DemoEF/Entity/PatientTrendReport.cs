using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Entity
{
    [Table("PatientTrendReport")]
    public class PatientTrendReport
    {
        #region 私有字段
        private int patDataID;
        private DateTime printTime;
        private DateTime reportTime;
        private string patName;
        private string patGender;
        private string patAge;
        private string patHeight;
        private string patWeight;
        private string patPosture;
        private string refTime;
        private string refTidalFrequency;
        private string refVentilatoryHeterogrneityIndex;
        private string refApVentilationRatio;
        private string refLrVentilationRatio;
        private string refRVDSd;
        private string refCoV;
        private string refROI1;
        private string refROI2;
        private string refROI3;
        private string refROI4;
        private string refRR;
        private string compTime;
        private string compTidalFrequency;
        private string compVentilatoryHeterogrneityIndex;
        private string compApVentilationRatio;
        private string compLrVentilationRatio;
        private string compRVDSd;
        private string compCoV;
        private string compROI1;
        private string compROI2;
        private string compROI3;
        private string compROI4;
        private string compRR;
        private string waveImagesBase64;
        private string leftImagesBase64;
        private string refImagesBase64;
        private string diagnosisID;
        private string deltaROI1;
        private string deltaROI2;
        private string deltaROI3;
        private string deltaROI4;
        private string deltaROIT;
        private string globalImpImgPath = "";
        private string allImagesPath = "";
        #endregion

        #region 属性
        public int PatDataID { get => patDataID; set => patDataID = value; }
        public DateTime PrintTime { get => printTime; set => printTime = value; }
        public DateTime ReportTime { get => reportTime; set => reportTime = value; }
        public string PatName { get => patName; set => patName = value; }
        public string PatGender { get => patGender; set => patGender = value; }
        public string PatAge { get => patAge; set => patAge = value; }
        public string PatHeight { get => patHeight; set => patHeight = value; }
        public string PatWeight { get => patWeight; set => patWeight = value; }
        public string PatPosture { get => patPosture; set => patPosture = value; }
        public string RefTime { get => refTime; set => refTime = value; }
        public string RefTidalFrequency { get => refTidalFrequency; set => refTidalFrequency = value; }
        public string RefVentilatoryHeterogrneityIndex { get => refVentilatoryHeterogrneityIndex; set => refVentilatoryHeterogrneityIndex = value; }
        public string RefApVentilationRatio { get => refApVentilationRatio; set => refApVentilationRatio = value; }
        public string RefLrVentilationRatio { get => refLrVentilationRatio; set => refLrVentilationRatio = value; }
        public string CompTime { get => compTime; set => compTime = value; }
        public string CompTidalFrequency { get => compTidalFrequency; set => compTidalFrequency = value; }
        public string CompVentilatoryHeterogrneityIndex { get => compVentilatoryHeterogrneityIndex; set => compVentilatoryHeterogrneityIndex = value; }
        public string CompApVentilationRatio { get => compApVentilationRatio; set => compApVentilationRatio = value; }
        public string CompLrVentilationRatio { get => compLrVentilationRatio; set => compLrVentilationRatio = value; }
        public string WaveImagesBase64 { get => waveImagesBase64; set => waveImagesBase64 = value; }
        public string LeftImagesBase64 { get => leftImagesBase64; set => leftImagesBase64 = value; }
        [Key]
        public string DiagnosisID { get => diagnosisID; set => diagnosisID = value; }
        public string RefImagesBase64 { get => refImagesBase64; set => refImagesBase64 = value; }
        public string RefRVDSd { get => refRVDSd; set => refRVDSd = value; }
        public string RefCoV { get => refCoV; set => refCoV = value; }
        public string CompRVDSd { get => compRVDSd; set => compRVDSd = value; }
        public string CompCoV { get => compCoV; set => compCoV = value; }
        public string RefROI1 { get => refROI1; set => refROI1 = value; }
        public string RefROI2 { get => refROI2; set => refROI2 = value; }
        public string RefROI3 { get => refROI3; set => refROI3 = value; }
        public string RefROI4 { get => refROI4; set => refROI4 = value; }
        public string CompROI1 { get => compROI1; set => compROI1 = value; }
        public string CompROI2 { get => compROI2; set => compROI2 = value; }
        public string CompROI3 { get => compROI3; set => compROI3 = value; }
        public string CompROI4 { get => compROI4; set => compROI4 = value; }
        public string DeltaROI1 { get => deltaROI1; set => deltaROI1 = value; }
        public string DeltaROI2 { get => deltaROI2; set => deltaROI2 = value; }
        public string DeltaROI3 { get => deltaROI3; set => deltaROI3 = value; }
        public string DeltaROI4 { get => deltaROI4; set => deltaROI4 = value; }
        public string RefRR { get => refRR; set => refRR = value; }
        public string CompRR { get => compRR; set => compRR = value; }
        public string DeltaROIT { get => deltaROIT; set => deltaROIT = value; }
        public string GlobalImpImgPath { get => globalImpImgPath; set => globalImpImgPath = value; }
        public string AllImagesPath { get => allImagesPath; set => allImagesPath = value; }
        public bool IsDeleted { get; set; }
        #endregion
    }
}
