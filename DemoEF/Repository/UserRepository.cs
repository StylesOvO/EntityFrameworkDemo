using DemoEF.Entity;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Repository
{
    public class UserRepository
    {
        private readonly EITDatasDbContext _dbContext;
        public UserRepository(EITDatasDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        #region 查询
        public List<User> SelectAllUsers()
        {
            return _dbContext.Users.ToList();
        }

        public User SelectUserByID(int userID)
        {
            return _dbContext.Users.
                Where(u => u.UserID == userID).
                FirstOrDefault();
        }
        public User SelectUserByUserName(string userName)
        {
            return _dbContext.Users.
                Where(u => u.UserName == userName).
                FirstOrDefault();
        }
        public User SelectUserByUserNameAndPwd(string userName, string userPwd)
        {
            return _dbContext.Users.
                Where(u => u.UserName == userName && u.UserPassword == userPwd).
                FirstOrDefault();
        }
        public User SelectUserByUserNameAndID(int id, string userName)
        {
            return _dbContext.Users.
                Where(u => u.UserID == id && u.UserName == userName).
                FirstOrDefault();
        }
        #endregion

        #region 修改
        public int UpdateUserPWDByUserName(User user)
        {
            User oldUser = SelectUserByUserName(user.UserName);
            oldUser.UserPassword = user.UserPassword;
            return _dbContext.SaveChanges();
        }
        #endregion

        #region 新增
        public int InsertUser(User user)
        {
            _dbContext.Users.Add(user);
            return _dbContext.SaveChanges();
        }
        #endregion

        #region 删除
        public void DeleteUserByUserNameAndID(int id, string userName)
        {
            _dbContext.Users.Remove(SelectUserByUserNameAndID(id, userName));
            _dbContext.SaveChanges();
        }
        #endregion
    }
}
