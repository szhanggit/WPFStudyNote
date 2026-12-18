# Ex04 集合绑定、数据模板与 ICollectionView

> 对应教程：绑定到集合（ItemsSource、ObservableCollection）、数据模板 DataTemplate

## 演示内容

| 选项卡 | 知识点 |
|---|---|
| 1. List / detail | 主从界面：`ListBox` 的 `SelectedItem` 绑定到 ViewModel，右侧表单编辑选中项；隐式 `DataTemplate`（只写 `DataType`、不写 `x:Key`）；`ICollectionView` 的筛选、排序、分组（`GroupStyle`） |
| 2. DataGrid | `DataGrid` 绑定到**同一个** `ICollectionView`，筛选、排序、选中项与第 1 页共享 |
| 3. List vs ObservableCollection | 往 `List<T>` 添加元素界面不变；`ObservableCollection<T>` 会立即更新 |

## 重点文件

- `ViewModels/MainViewModel.cs` — `CollectionViewSource.GetDefaultView`、`Filter`、`SortDescriptions`、`GroupDescriptions`
- `Models/Student.cs` — 在界面中被编辑的模型也需要属性通知
- `MainWindow.xaml` — 隐式数据模板、`GroupStyle`、`ContentControl` 复用同一模板

## 要点

- `ObservableCollection<T>` 实现了 `INotifyCollectionChanged`（集合增删）；元素本身的属性变化仍需元素实现 `INotifyPropertyChanged`。
- `ICollectionView` 只改变"看到的样子"，不修改原集合。
- 筛选条件写成 public 方法 `MatchesFilter`，方便单元测试。
