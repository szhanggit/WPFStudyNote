# Ex13 MVVM + 简单三层：学生信息管理

> 对应教程：搭建 MVVM + 简单三层、各层间的引用、MVVM 应用 - 大学管理系统（登录、学生信息管理、分页控件、学生信息窗口）

把前面所有知识点组合成一个小而完整的应用。数据库使用 **SQLite**（通过 ADO.NET 提供程序 `Microsoft.Data.Sqlite`，用法与教程中 SQL Server 的 `SqlConnection` / `SqlCommand` 相同，但不需要安装数据库服务器）。

## 项目结构与引用关系

```
Ex13.Models   实体类（UserInfo、Student、ClassInfo、分页类）     不引用其他项目
Ex13.Common   通用工具（PasswordHasher、OperationResult）         不引用其他项目
Ex13.DAL      数据访问：SQL + ADO.NET                              引用 Models、Common
Ex13.BLL      业务逻辑：校验和规则；对外提供接口                     引用 Models、DAL、Common
Ex13.App      WPF 界面：View + ViewModel                           引用 Models、BLL、Common（不引用 DAL）
```

## 功能

- **登录**：账号 + 密码（PasswordBox 附加属性绑定）；密码以哈希存储；冻结账号不能登录
- **学生列表**：关键字 / 班级筛选、分页（首页、上页、下页、尾页、跳转）、双击或行内按钮编辑
- **新增 / 修改学生**：同一个模态窗口和 ViewModel；BLL 校验（学号格式、唯一性、年龄范围等）
- **删除**：软删除（`IsDeleted = 1`）；只有管理员可以删除（基于角色的权限）
- **退出登录**：回到登录窗口

演示账号（密码都是 `123456`）：`admin`（管理员）、`teacher`（教师，不能删除）、`frozen`（已冻结）

数据库默认位于 `%LOCALAPPDATA%\MvvmExamples\ex13.db`，首次运行自动建表并生成 35 条学生数据。也可以用命令行参数指定：`Ex13.App.exe --db D:\temp\test.db`（UI 测试就是这样使用独立数据库的）。

## 重点文件

| 文件 | 说明 |
|---|---|
| `Ex13.DAL/SqliteHelper.cs` | ADO.NET 帮助类；始终使用参数化查询防止 SQL 注入 |
| `Ex13.DAL/StudentDal.cs` | 分页查询（`LIMIT/OFFSET` + `COUNT(*)`）、可选条件 `@kw IS NULL OR ...` |
| `Ex13.BLL/StudentBll.cs` | 业务校验，返回 `OperationResult` 而不是抛异常 |
| `Ex13.BLL/BllContext.cs` | 组装 DAL 与 BLL，让界面层不必引用 DAL |
| `Ex13.App/Services/AppNavigator.cs` | 窗口流程（底层使用 Ex07 的 WindowManager），通过接口供 ViewModel 使用 |
| `Ex13.App/ViewModels/PagerViewModel.cs` + `Views/PagerControl.xaml` | 可复用的分页控件 |
| `Ex13.App/ViewModels/MainViewModel.cs` | 学生管理页面的属性和命令 |
| `Ex13.App/Views/*.xaml` | 控件上的 `AutomationProperties.AutomationId` 供 UI 自动化测试使用 |

## 测试

- `tests/Tests.Unit/Ex13_ViewModelTests.cs` — ViewModel 单元测试（假的 BLL 和导航器，不需要数据库和窗口）
- `tests/Tests.Integration/DataLayer` — 真实 BLL + DAL + 临时 SQLite 数据库
- `tests/Tests.Integration/Ui` — FlaUI 启动真实程序，模拟用户登录、翻页、新增学生
