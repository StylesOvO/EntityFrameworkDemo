using DemoEF.Entity;
using DemoEF.Utils;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Repository
{
    public class PatPeepReportRepository
    {
        private readonly EITDatasDbContext _dbContext;
        public PatPeepReportRepository(EITDatasDbContext dbContext)
        {
            _dbContext = dbContext;
        } 
        #region 查询
        public PatientPeepReport SelectPeepReportParamsByDiagnosisID(string diagnosisID)
        {
            return _dbContext.PatientPeepReports.
                Where( p => p.DiagnosisID == diagnosisID).
                FirstOrDefault();
        }
        #endregion

        #region 修改
        public int UpdatePatientPeepReportByDiagnosisID(PatientPeepReport pRpt)
        {
            PatientPeepReport patientPeepReport = _dbContext.PatientPeepReports.
                Where(p => p.DiagnosisID == pRpt.DiagnosisID).
                FirstOrDefault();
            if (patientPeepReport == null)
            {
                return 0;
            }
            Utils.Utils.CopyPropertiesValue<PatientPeepReport>(pRpt, patientPeepReport);
            //foreach(var property in pRpt.GetType().GetProperties())
            //{
            //    var value = property.GetValue(pRpt);
            //    if (value != null)
            //    {
            //        property.SetValue(patientPeepReport, value);
            //    }
            //}
            return _dbContext.SaveChanges();
        }

        #endregion

        #region 插入
        public int InsertPatientPeepReport(PatientPeepReport pRpt)
        {
            if (SelectPeepReportParamsByDiagnosisID(pRpt.DiagnosisID) != null)
            {
                return UpdatePatientPeepReportByDiagnosisID(pRpt);
            }
            else
            {
                _dbContext.PatientPeepReports.Add(pRpt);
                return _dbContext.SaveChanges();
            }
        }
        #endregion
    }
}
