using Ex13.DAL;

namespace Ex13.BLL;

/// <summary>
/// Wires the DAL and BLL objects together for one database file.
/// With this class the UI project needs no direct reference to the DAL:
/// it only asks the BLL for ready-to-use services.
/// </summary>
public sealed class BllContext
{
    public BllContext(string databasePath)
    {
        var db = new SqliteHelper(databasePath);
        DbInitializer.Initialize(db);

        UserBll = new UserBll(new UserDal(db));
        StudentBll = new StudentBll(new StudentDal(db), new ClassDal(db));
    }

    public IUserBll UserBll { get; }
    public IStudentBll StudentBll { get; }
}
