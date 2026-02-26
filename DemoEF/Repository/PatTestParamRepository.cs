using DemoEF.Entity;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Repository
{
    public class PatTestParamRepository
    {
        private readonly EITDatasDbContext _dbContext;
        public PatTestParamRepository(EITDatasDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        #region 查询
        public List<PatientTestParam> SelectAllPatientParams()
        {
            return _dbContext.PatientTestParams.Where(p => p.IsDeleted == false).
                OrderByDescending(p => p.TestParamID).
                ToList();
        }

        public PatientTestParam SelectLatestPatientParams()
        {
            return _dbContext.PatientTestParams.
                Where(p => p.IsDeleted == false && 
                _dbContext.PatientDiagnosis.OrderByDescending(d => d.EndTime).FirstOrDefault().TestParamID == p.TestParamID).
                FirstOrDefault();
        }

        public List<PatientTestParam> SelectPatientParamsByNameAndPatiD(string patName, string patID)
        {
            return _dbContext.PatientTestParams.
                Where(p => p.IsDeleted == false && p.PatName == patName && p.PatientID == patID).
                ToList();
        }

        public List<PatientTestParam> SelectPatientTestByParams(string PatientID, string PatientName, DateTime StartDate)
        {
            return _dbContext.PatientTestParams.
                Where(p => p.IsDeleted == false && p.PatientID.Contains(PatientID) && p.PatName.Contains(PatientName) && p.CreateTime >= StartDate).
                OrderByDescending(p => p.TestParamID).
                ToList();
        }

        public List<PatientTestParam> SelectPatientParamByPatientName(string PatientName)
        {
            return _dbContext.PatientTestParams.
                Where(p => p.IsDeleted == false && p.PatName == PatientName).
                OrderByDescending(p => p.TestParamID).
                ToList();
        }
        
        public List<PatientTestParam> SelectPatientParamByPatientID(string PatientID)
        {
            return _dbContext.PatientTestParams.
                Where(p => p.IsDeleted == false && p.PatientID == PatientID).
                OrderByDescending(p => p.TestParamID).
                ToList();
        }
        public List<PatientTestParam> SelectPatientParamCreateTimeBeforeParam(DateTime endTime)
        {
            return _dbContext.PatientTestParams.
                Where(p => p.IsDeleted == false && p.CreateTime < endTime).
                OrderByDescending(p => p.TestParamID).
                ToList();
        }
        public List<PatientTestParam> SelectPatientParamCreateTimeAfterParam(DateTime startTime)
        {
            return _dbContext.PatientTestParams.
                Where(p => p.IsDeleted == false && p.CreateTime > startTime).
                OrderByDescending(p => p.TestParamID).
                ToList();
        }

        public PatientTestParam SelectPatientParamByTestParamID(string testParamID)
        {
            if (string.IsNullOrEmpty(testParamID))
                return null;
            return _dbContext.PatientTestParams.
                Where(p => p.IsDeleted == false && p.TestParamID.ToString() == testParamID).
                FirstOrDefault();
        }
        #endregion

        #region 修改
        public int UpdatePatientTestParam(PatientTestParam patTestParam)
        {
            PatientTestParam patientTestParam = _dbContext.PatientTestParams.
                Where(p => p.TestParamID == patTestParam.TestParamID).
                FirstOrDefault();
            if (patientTestParam == null)
                return 0;
            Utils.Utils.CopyPropertiesValue(patTestParam, patientTestParam);
            return _dbContext.SaveChanges();
        }
        #endregion

        #region 插入

        public int InsertPatientTestParam(PatientTestParam patientTestParam)
        {
            _dbContext.PatientTestParams.Add(patientTestParam);
            return _dbContext.SaveChanges();
        }

        #endregion
    }
}
