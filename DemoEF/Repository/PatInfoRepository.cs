using DemoEF.Entity;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Repository
{
    public class PatientInfoRepository
    {
        private readonly EITDatasDbContext _dbContext;
        public PatientInfoRepository(EITDatasDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        /// <summary>
        /// 生成患者ID
        /// </summary>
        /// <param name="DateStr"></param>
        /// <returns></returns>
        public string GenerateDefaultPatientID(string DateStr)
        {
            PatientInfo patInfo = _dbContext.PatientInfos.
                Where(p => p.PatientID.StartsWith(DateStr) && p.PatientID.Length < 9).
                OrderByDescending(p => p.PatientID).
                FirstOrDefault();

            if (patInfo == null || string.IsNullOrEmpty(patInfo.PatientID) || patInfo.PatientID.Length <= 4)
            {
                return DateStr + "0001";
            }
            else
            {
                string patientID = patInfo.PatientID;
                string subPatID = patientID.Substring(4);
                int no = Convert.ToInt32(subPatID) + 1;
                return DateStr + no.ToString("0000");
            }
        }
        #region 查询
        /// <summary>
        /// 通过患者姓名查询PatientInformation表
        /// </summary>
        public List<PatientInfo> SelectPatientInfoByName(string patName)
        {
            List<PatientInfo> patList = _dbContext.PatientInfos.
                Where( p => p.PatientName.Contains(patName)).
                OrderBy(p => p.PatientID).
                ToList();
            return patList;
        }
        /// <summary>
        /// 通过患者ID查询PatientInformation表
        /// </summary>
        public List<PatientInfo> SelectPatientInfoByID(string PatientID)
        {
            return _dbContext.PatientInfos.
                Where(p => p.PatientID == PatientID).
                OrderBy(p => p.PatientID).
                ToList();
        }
        /// <summary>
        /// 通过患者ID和姓名查询PatientInformation表
        /// </summary>
        public List<PatientInfo> SelectPatientInfoByIDAndName(string PatientID, string patName)
        {
            return _dbContext.PatientInfos.
                Where(p => p.PatientID == PatientID && p.PatientName ==patName ).
                OrderBy(p => p.PatientID).
                ToList();
        }
        #endregion
        #region 插入
        public int InsertPatInfo(PatientInfo patInfo)
        {
            _dbContext.PatientInfos.Add(patInfo);
            return _dbContext.SaveChanges();
        }

        #endregion
    }
}
