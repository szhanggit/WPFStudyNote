using Ex13.Models;

namespace Ex13.DAL;

public class ClassDal
{
    private readonly SqliteHelper _db;

    public ClassDal(SqliteHelper db) => _db = db;

    public List<ClassInfo> GetAll()
    {
        return _db.Query("SELECT ClassId, ClassName FROM Classes ORDER BY ClassId",
            r => new ClassInfo { ClassId = r.GetInt32(0), ClassName = r.GetString(1) });
    }
}
