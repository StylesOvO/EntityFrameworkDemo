using DemoEF.Entity;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Repository
{
    public class PatTrendReportRepository
    {
        private readonly EITDatasDbContext _dbContext;
        public PatTrendReportRepository(EITDatasDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        #region 查询

        public PatientTrendReport SelectTrendReportParamsByDiagnosisID(string diagnosisID)
        {
            return _dbContext.PatientTrendReports.
                Where(p => p.DiagnosisID == diagnosisID && p.IsDeleted == false).
                FirstOrDefault();
        }
        #endregion
        #region 修改
        public int UpdatePatientTrendReportByDiagnosisID(PatientTrendReport tRpt)
        {
            PatientTrendReport patientTrendReport = _dbContext.PatientTrendReports.
                Where(p => p.DiagnosisID == tRpt.DiagnosisID).
                FirstOrDefault();
            if (patientTrendReport == null)
            {
                return 0;
            }
            Utils.Utils.CopyPropertiesValue(tRpt, patientTrendReport);
            _dbContext.SaveChanges();
            return 1;
        }

        #endregion

        #region 新增

        public int InsertPatientTrendReport(PatientTrendReport tRpt)
        {
            if (SelectTrendReportParamsByDiagnosisID(tRpt.DiagnosisID) != null)
            {
                return UpdatePatientTrendReportByDiagnosisID(tRpt);
            }
            _dbContext.PatientTrendReports.Add(tRpt);
            return _dbContext.SaveChanges();
        }        
        #endregion

    }
}
