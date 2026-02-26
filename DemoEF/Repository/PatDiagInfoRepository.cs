using DemoEF.Entity;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Repository
{
    public class PatDiagInfoRepository
    {
        private readonly EITDatasDbContext _dbContext;
        public PatDiagInfoRepository(EITDatasDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        #region 查询
        public PatientTrendReport GetPatientTrendReport(string diagnosisID)
        {
            return _dbContext.PatientTrendReports.
                Where(p => p.DiagnosisID == diagnosisID).
                FirstOrDefault();
        }
        public PatientTestParam GetPatTestParam(int testParamID)
        {
            return _dbContext.PatientTestParams.
                Where(p => p.TestParamID == testParamID).
                FirstOrDefault();
        }
        public List<PatientDiagnosis> GetPatientDiagnosisByTestParamID(int testParamID)
        {
            return _dbContext.PatientDiagnosis.
                Where(p => p.TestParamID == testParamID).
                ToList();
        }
        public PatientDiagnosis GetLastDiagnosisInfo()
        {
            return _dbContext.PatientDiagnosis.
                Where(p => p.IsDelete == false).
                OrderByDescending(p => p.PatDataID).
                FirstOrDefault();
        }
        public PatientDiagnosis GetLastPeepDiagnosisByTestParamID(int testParamID)
        {
            return _dbContext.PatientDiagnosis.
                Where(p => p.TestParamID == testParamID && p.IsDelete == false && p.IsPeep == true).
                OrderByDescending(p => p.PatDataID).
                FirstOrDefault();
        }
        public PatientDiagnosis GetPatientDiagnosisByDiagnosisID(string diagnosisID)
        {
            return _dbContext.PatientDiagnosis.
                Where(p => p.DiagnosisID == diagnosisID && p.IsDelete == false).
                FirstOrDefault();
        }

        public PatientDiagnosis GetPatientDiagnosisByPatDataID(int patDataID)
        {
            return _dbContext.PatientDiagnosis.
                Where(d => d.PatDataID == patDataID).
                FirstOrDefault();
        }
        #endregion

        #region 修改
        public int UpdatePatDiagnosisByDiagnosisID(PatientDiagnosis patientDiagnosis)
        {
            PatientDiagnosis diagnosis = _dbContext.PatientDiagnosis.Where( p => p.DiagnosisID == patientDiagnosis.DiagnosisID).FirstOrDefault();
            if (diagnosis != null)
            {
                diagnosis.IsDelete = patientDiagnosis.IsDelete;
                diagnosis.IsPeep = patientDiagnosis.IsPeep;
                diagnosis.PatDataID = patientDiagnosis.PatDataID;
                diagnosis.TestParamID = patientDiagnosis.TestParamID;
                diagnosis.PatientID = patientDiagnosis.PatientID;
                diagnosis.IsContainReport = patientDiagnosis.IsContainReport;
                diagnosis.RefStartTime = patientDiagnosis.RefStartTime;
                diagnosis.RefMarkerStartTime = patientDiagnosis.RefMarkerStartTime;
                diagnosis.RefMarkerEndTime = patientDiagnosis.RefMarkerEndTime;
                diagnosis.RefMarkerMidTime = patientDiagnosis.RefMarkerMidTime;
                diagnosis.CompMarkerStartTime = patientDiagnosis.CompMarkerStartTime;
                diagnosis.CompMarkerEndTime = patientDiagnosis.CompMarkerEndTime;
                diagnosis.CompMarkerMidTime = patientDiagnosis.CompMarkerMidTime;
                diagnosis.IsContainReport = patientDiagnosis.IsContainReport;
                diagnosis.ReportPath = patientDiagnosis.ReportPath;
                diagnosis.ImagesPath = patientDiagnosis.ImagesPath;
                diagnosis.PdfPath = patientDiagnosis.PdfPath;
                return _dbContext.SaveChanges();
            }
            else return 0;
        }
        public int UpdateLastDiagnosisDataEndTime(string DiagnosisDataID, DateTime dateTime)
        {
            PatientDiagnosis diagnosis = _dbContext.PatientDiagnosis.Where(p=>p.DiagnosisID == DiagnosisDataID).FirstOrDefault();
            if (diagnosis != null)
            {
                diagnosis.EndTime = dateTime;
                return _dbContext.SaveChanges();
            }
            else return 0;
        }

        public int UpdateDiagnosisDataRIOParams(string DiagnosisDataID, string ROIParams)
        {
            PatientDiagnosis diagnosis = _dbContext.PatientDiagnosis.Where(p => p.DiagnosisID == DiagnosisDataID).FirstOrDefault();
            if (diagnosis != null)
            {
                diagnosis.ROIParams = ROIParams;
                return _dbContext.SaveChanges();
            }
            else return 0;
        }

        #endregion

        #region 新增

        #endregion

        #region 删除
        public void DeleteDiagnosisInfoByPatDataID(int patDataID)
        {
            PatientDiagnosis patientDiagnosis = GetPatientDiagnosisByPatDataID(patDataID);
            if (patientDiagnosis != null)
            {
                patientDiagnosis.IsDelete = true;
                _dbContext.SaveChanges();
            }
        }
        #endregion

    }
}
