using System.Reflection;
using System.Runtime.InteropServices;
using HeartopiaToolkit;
using MelonLoader;

[assembly: MelonInfo(typeof(Toolkit), "Heartopia Toolkit", "1.0.0", "HeartopiaToolkit", null)]
// 不绑定游戏名：不同地区/版本的客户端 app.info 里产品名可能是 "心动小镇" 或 "Heartopia"，
// 精确匹配会被判为不兼容而不加载。模组本身只认本游戏的 UI 路径，通用声明不会误伤其他游戏。
[assembly: MelonGame]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: ComVisible(false)]
