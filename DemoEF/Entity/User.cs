using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Entity
{
    [Table("User")]
    public class User
    {
        #region 私有字段
        private int userID;
        private int userType;
        private string userName;
        private string userPassword;
        #endregion

        #region 属性
        [Key]
        public int UserID
        {
            get { return userID; }
            set { userID = value; }
        }
        public int UserType
        {
            get { return userType; }
            set { userType = value; }
        }
        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }
        public string UserPassword
        {
            get { return userPassword; }
            set { userPassword = value; }
        }
        #endregion
    }
}
