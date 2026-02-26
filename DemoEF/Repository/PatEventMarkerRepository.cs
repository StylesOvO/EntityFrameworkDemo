using DemoEF.Entity;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Repository
{
    public class PatEventMarkerRepository
    {
        private readonly EITDatasDbContext _dbContext;
        public PatEventMarkerRepository(EITDatasDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        #region 查询
        /// <summary>
        /// 通过患者ID查询PatientEventMarker表所有数据
        /// </summary>
        public List<PatientEventMarker> SelectPatEventMarkerByParamID(int ParamID)
        {
            List<PatientEventMarker> patList = _dbContext.PatientEventMarkers.
                Where(p => p.TestParamID == ParamID && p.IsDeleted == false).
                OrderBy(p => p.EventID).
                ToList();//.ForEach(p => patList.Add(p));

            return patList;
        }
        #endregion

        #region 插入
        public int InsertNewEvent(PatientEventMarker sQLPatientEventMarker)
        {
            _dbContext.PatientEventMarkers.Add(sQLPatientEventMarker);
            return _dbContext.SaveChanges();
        }
        #endregion
    }
}
