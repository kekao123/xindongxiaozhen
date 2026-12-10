# 客户端逆向：dmp 解元数据 v27 + UI/prefab 特征码

> 目标：从 `xxx.dmp`（3.29 GB，当前客户端运行时转储）里把心动小镇（xdt 0.6.1，Unity 2020.3.13f1，IL2CPP）的类型表、UI 路径、prefab 名全部挖出来，作为重写模组的依据。
> 结论先行：不跑 Il2CppDumper 也能干 —— 直接从 dmp 里定位 global-metadata 头（magic `FAB11BAF`，版本 27），用 200 行 Python 解出 148 个程序集 / 14,780 个类型 / 105,062 个方法；UI 名字不在元数据字串里（在资源包），要对 dmp 做 ASCII + UTF-16 双扫描。游戏有自己的一套物理层 `XDT.Physics`，原版模组没处理。

一句话方法论：minidump 里 il2cpp 把 `global-metadata.dat` 整个映射进堆，文件里的 magic 原样可寻；解出类型表只需要 4 张表（TypeDefinition / Method / Field / Image）和两张字符串表。UI 路径必须按字节在 dmp 里找，并且要同时找 ASCII 和 UTF-16LE（资源包里是 ASCII，Il2CppString 是 UTF-16）。

## 一、客户端特征码（两个构建）

```
                          构建A（2026-12-06 安装）                   构建B（对方机器，2026-09-23 文件）
app.info                 xd / 心动小镇（UTF-8）                      xd / 心动小镇
Unity                     2020.3.13f1 (XD 1.1.1062b)                 2020.3.13f1
xdt.exe                   681,912 B                                   681,912 B
UnityPlayer.dll           28,734,392 B  FileVer 2020.3.13.10994487   28,724,152 B
GameAssembly.dll          52,976,568 B                                52,892,600 B
  SHA-512                 F34F189009153CA7A08ABE83FD863B74…            D010C5B4B6AE3CEC5D771933045F8D53…
global-metadata.dat       12,227,192 B（磁盘明文，magic 可见）        12,122,476 B
GameAssembly 节           .text .il2cpp(.208C3AC) .rdata .data .pdata .reloc   （无壳，标准 il2cpp 布局）
Cpp2IL 定位               codereg 0x182B101E0 / metareg 0x182B13660
反作弊                     Themis 3.8.0.2（THEMIS[xd_xdt_prod]），用户态 themis_x64.dll 在 xdt_Data\Plugins\x86_64，不拦 version.dll 代理注入
TapTap 目录布局            本机 PC Games\Heartopia；对方机器 PC Games\45213（数字 ID 目录）——启动器实际跑的是数字 ID 那份
```

## 二、从 dmp 解元数据（脚本 `_analysis/dump_scan.py` + `_analysis/dump_meta.py`）

```
minidump 头      'MDMP'，12 条流，x64，160 模块，5,198 段内存（Memory64List），dump 索引存 _analysis/dump_index.json
定位 magic       文件偏移 0x2BA9FCA5 = AF 1B B1 FA，version=27，VA 0x2507D870000（堆，不在任何模块里），总长 12,227,192 B
头陷阱           v27 头里的「Count」字段实际是【字节数】：stringLiteralOffset 0x100 + size 0x35180 = stringLiteralDataOffset 0x35280。
                 按 8 字节/条通读到 dataOffset 为止。表项大小：typedef 88 / method 32 / field 12 / image 40。
产出              148 images / 14,780 typedefs / 105,062 methods / 58,285 fields / 27,184 string literals
                 → _analysis/re/il2cpp_types.txt（按 image 分组的类型+字段+方法名）、images.txt、string_literals.txt
游戏程序集        Client.dll 407 类   Unity2Mono.dll 1,866   Assembly-CSharp-firstpass 202   GameApp.dll 42
                 PhysicsManager.dll 5 类   ThemisSDK.dll 14   XD.SDK.* / TapTap.* / XDFishFlock.Runtime 47
```

v27 TypeDefinition 布局（88 字节）：`nameIndex, namespaceIndex, byvalTypeIndex, declaringTypeIndex, parentIndex, elementTypeIndex, genericContainerIndex, flags, fieldStart, methodStart, eventStart, propertyStart, nestedTypesStart, interfacesStart, vtableStart, interfaceOffsetsStart`（16 × int32）+ 8 × uint16 计数 + `bitfield, token`。

### XDT.Physics —— 游戏自己的物理层（原版模组没处理）

```
XDT.Physics.PhysicsManager      UsingXDCollider / _overlapCastColliders / _xdOverlapResult
  方法  Tick Init AddBoxCollider AddMeshCollider AddCapsuleCollider AddTerrainCollider CreateCharacterController(8) DestroyCharacterController
        EnableCollider MoveCharacterController(3) SimpleMoveCharacterController(3) IsGround
        OverlapBox OverlapBoxNonAlloc(6)×2  OverlapSphere OverlapSphereNonAlloc(5)×2  OverlapCapsuleNonAlloc(6)×2
        Raycast/RaycastNonAlloc/SphereCast/BoxCast/Linecast/IgnoreCollision/ClosestPoint/BakeMesh
XDT.Physics.XDCharacterController  Move / MoveReturnStatus（包着一个 Unity CharacterController）
XDT.Physics.XDCollider / XDTerrainCollider
=> 家具摆放绕过 = Prefix OverlapBoxNonAlloc/OverlapSphereNonAlloc 让 __result=0；传送时还要跳过 XDCharacterController.Move 和
   PhysicsManager.MoveCharacterController/SimpleMoveCharacterController，否则自家控制器会把人拉回去。
```

## 三、UI / prefab 特征码（dmp 字节扫描，`_analysis/re/dump_name_hits.txt`）

```
根路径          GameApp/startup_root(Clone)/XDUIRoot
状态 HUD         Status/StatusPanel(Clone)/AniRoot@ani@queueanimation   energy_bar@go@w/root/energy_progress@go/energy_more@slider/energy_progress@txt（"12/30"）
钓鱼            Status/FishingPanel(Clone)   鱼影 VFX p_vfx_fishing_struggling_01..04_H(Clone) / p_vfx_fishing_bite_01..03(_H)(Clone)   浮漂 p_vfx_fishing_floating_01_L/M/H
                 其他 p_vfx_fishing_casting_01 / ice_bite_01 / ice_nofish / diaoqiyu / lureball / perfume / fishtide
烹饪            Full/CookPanel(Clone)/AniRoot@queueanimation/detail@t/btnBar@go/confirm@swapbtn   危险烹饪 tracking_cook_danger@list/CommonIconForCookDanger(Clone)
交互按钮        Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_{chop|mine|harvest|common}@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn
                 quick_action@btn（当前构建已不存在，别依赖）   技能摇杆 skill_bar@w@go/main_joy@go@w/Joy@ani/stick@frame/normal
背包            Scene/BagPanel(Clone)/bag1@unbreakscroll/Content   close@btn   tip@w@t/operate@go/operate1@btn（文字 "Use"/"Eat"）
                 物品图标 ui_item_normal_p_*（dmp 里 9,428 处）  修理包 ui_item_normal_p_toolrestorer_toolrestorer_1
提示            Tip/TipPanel(Clone)  BottomDialogPanel(Clone)   耐久耗尽 toast 字串 "Tool durability depleted" / "No available throwing position"
对话            Scene/DialoguePanel(Clone)/AniRoot@go@ani/exit@btn@go
雪雕            Status/SnowSculpturePanel(Clone)   控件 SnowSculptureButtonWidget/AniRoot@queuegroup/Button/{Light@go, Correct@go}
气泡/昆虫/陨石   p_bubble_bubble_1..28   p_insect_insect<id>（_aquarium/_craft/_dots 变体）   p_rock_meteorite_1..6
不存在          p_ore / p_apple / p_mushroom / oyster / pennybun   → 这些只能靠坐标，不能靠名字扫
绘画            Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/{bg@img/paper, canvasPanel/drawing_back_bg/drawing_canvas/{drawing_bg@img/drawing_view@rimg, touch@w}}
                 预览 previewCanvasPanel@go/…/preview_drawing_view@rimg   调色 Color/selectColor@scroll@go/Content   色阶 selectColorHueColor@scroll@go/Content   back@btn   色块 cell@btn / color@img
玩家            p_player_skeleton(Clone) / sk_player_player_skeleton   预制 Assets/resource_index/entity_prefab/playerskeleton/p_player_skeleton.prefab
脚本路径          采集/资源点的 GameObject.Find 必须完整路径；名字扫描用 name.ToLower().Contains("p_bubble_bubble_") && Contains("(clone)")
```

## 四、互操作程序集的怪癖（编译时才会暴露）

```
Il2CppInterop 命名空间重命名   XDT.Physics.* → Il2CppXDT.Physics.*；TMPro → Il2CppTMPro；游戏程序集加 Il2Cpp 前缀（Il2CppPhysicsManager.dll），
                               但 UnityEngine.* / Unity.TextMeshPro.dll 不加。补丁游戏类型时按 "Il2Cpp"+原名 找，别用 AccessTools.TypeByName
                               （它会枚举所有程序集的类型，把 UIElements/ParticleSystem 的 ReflectionTypeLoadException 喷一万四千行）。
UnityHelper.dll（游戏程序集）  自己声明了一个 UnityEngine.Object → 和 CoreModule 的 CS0433 冲突，编译引用时排除。
RaycastResult                   是引用类型（非 blittable 结构体 → class），default(RaycastResult) = null，hit.gameObject=… 直接 NRE。
                                运行时实测：资源采集每轮 8 条「按钮点击失败: Object reference not set」就是这个。原版根本没设 pointerCurrentRaycast。
Physics.Raycast/SphereCast       参数是 out RaycastHit，不是 ref。
ExecuteEvents.Execute<T>         真实互操作没有 IEventSystemHandler 泛型约束（Cpp2IL dummy 有）；自己的泛型包装要把约束放进 #if DUMMY。
ExecuteEvents.pointerDragHandler 这版 UGUI 里不存在。
Il2CppStructArray<byte>.op_Implicit  不能显式调用，用 new Il2CppStructArray<byte>(bytes)。
il2cpp_class_get_method_from_name  paramCount 是 int 不是 uint。MelonCoroutines.Start 返回 object（token），不是 Coroutine。
Font                            IMGUI 默认 Arial 无汉字字形；Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","SimSun"},14) 挂到所有缓存 GUIStyle。
Dummy DLL vs 真程序集            Cpp2IL dummy 的 IMGUI 模块被裁剪（无 GUIStyle 设置器/BeginScrollView），UI 层只能在真程序集下编译。
```

🧠 **教训**：硬编码 UI 路径只能用当前构建的 dmp 验证，元数据字串表里一条都找不到（第一次查全是 0 命中时别怀疑解析错了）。按名字扫描前先查 `dump_name_hits.txt` 的「ascii=/utf16=」计数，0 的就别写名字扫描。

## 五、复现步骤

```powershell
python _analysis\dump_scan.py     # 解 minidump 头/模块/内存段，定位 metadata magic，写 dump_index.json
python _analysis\dump_meta.py     # 解 v27 表 → re/il2cpp_types.txt / images.txt / string_literals.txt / ui_strings.txt
python _analysis\dump_names.py    # ASCII + UTF-16 双扫描关键名字 → re/dump_name_hits.txt
# Cpp2IL dummy DLL（编译检查用）
Cpp2IL-2022.0.7-Windows.exe --game-path "<游戏目录>" --exe-name xdt --output-root <out> --skip-analysis --skip-metadata-txts --disable-registration-prompts
# 注意 --exe-name 不带 .exe（它自己加）；--output-as/--output-to 是 2022.1 的参数，2022.0.7 用 --output-root
```
