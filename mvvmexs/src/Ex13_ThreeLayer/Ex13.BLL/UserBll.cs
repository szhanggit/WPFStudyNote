using Ex13.Common;
using Ex13.DAL;
using Ex13.Models;

namespace Ex13.BLL;

public class UserBll : IUserBll
{
    private readonly UserDal _userDal;

    public UserBll(UserDal userDal) => _userDal = userDal;

    public OperationResult<UserInfo> Login(string userName, string password)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
        {
            return OperationResult<UserInfo>.Fail("Please enter user name and password.");
        }

        var user = _userDal.GetByUserName(userName.Trim());

        // Same message for "no such user" and "wrong password": do not reveal which user names exist.
        if (user is null || !PasswordHasher.Verify(password, user.PasswordHash))
        {
            return OperationResult<UserInfo>.Fail("User name or password is incorrect.");
        }

        if (user.IsLocked)
        {
            return OperationResult<UserInfo>.Fail("This account is locked. Please contact the administrator.");
        }

        var now = DateTime.Now;
        _userDal.UpdateLastLoginTime(user.UserId, now);
        user.LastLoginTime = now;
        return OperationResult<UserInfo>.Ok(user, "Login successful.");
    }
}
