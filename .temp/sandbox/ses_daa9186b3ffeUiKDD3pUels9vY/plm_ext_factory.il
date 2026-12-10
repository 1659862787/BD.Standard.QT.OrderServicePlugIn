
//  Microsoft (R) .NET Framework IL Disassembler.  Version 4.8.3928.0



// 警告 : 这是一个不完整的反汇编程序，不适合于重新汇编



.class public auto ansi beforefieldinit Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory
       extends [mscorlib]System.Object
{
  .field private static string[] _assemblynames
  .field private static string _binPath
  .field private static class [mscorlib]System.Type[] interfaces
  .field private static class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> _interfaceTypes
  .field private static object _lockObject
  .field private static class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object> _cacheInstance
  .field private static class [mscorlib]System.Func`2<string,string> 'CS$<>9__CachedAnonymousMethodDelegate1'
  .custom instance void [mscorlib]System.Runtime.CompilerServices.CompilerGeneratedAttribute::.ctor() = ( 01 00 00 00 ) 
  .method private hidebysig static string 
          GetComponentNames() cil managed
  {
    // 代码大小       245 (0xf5)
    .maxstack  4
    .locals init (string V_0,
             string V_1,
             string V_2,
             class [mscorlib]System.Reflection.Assembly V_3,
             string V_4,
             class [mscorlib]System.Collections.Generic.List`1<string> V_5)
    IL_0000:  ldsfld     string Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_binPath
    IL_0005:  brfalse.s  IL_000d

    IL_0007:  ldsfld     string Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_binPath
    IL_000c:  ret

    IL_000d:  ldsfld     string [mscorlib]System.String::Empty
    IL_0012:  stloc.0
    IL_0013:  call       bool [System.Web]System.Web.Hosting.HostingEnvironment::get_IsHosted()
    IL_0018:  brfalse.s  IL_0058

    IL_001a:  ldtoken    [Kingdee.BOS]Kingdee.BOS.KDConfiguration
    IL_001f:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0024:  callvirt   instance class [mscorlib]System.Reflection.Assembly [mscorlib]System.Type::get_Assembly()
    IL_0029:  callvirt   instance string [mscorlib]System.Reflection.Assembly::get_CodeBase()
    IL_002e:  newobj     instance void [System]System.Uri::.ctor(string)
    IL_0033:  call       instance string [System]System.Uri::get_LocalPath()
    IL_0038:  stloc.1
    IL_0039:  ldloc.1
    IL_003a:  call       string [mscorlib]System.IO.Path::GetDirectoryName(string)
    IL_003f:  call       class [mscorlib]System.IO.DirectoryInfo [mscorlib]System.IO.Directory::GetParent(string)
    IL_0044:  callvirt   instance string [mscorlib]System.IO.FileSystemInfo::get_FullName()
    IL_0049:  stloc.2
    IL_004a:  ldloc.2
    IL_004b:  ldstr      "Bin"
    IL_0050:  call       string [Kingdee.K3.PLM.Common.Core]Kingdee.K3.PLM.Common.Core.FileSystem.FileSystemHelper::Combine(string,
                                                                                                                            string)
    IL_0055:  stloc.0
    IL_0056:  br.s       IL_008c

    IL_0058:  call       class [mscorlib]System.Reflection.Assembly [mscorlib]System.Reflection.Assembly::GetCallingAssembly()
    IL_005d:  stloc.3
    IL_005e:  ldloc.3
    IL_005f:  callvirt   instance string [mscorlib]System.Reflection.Assembly::get_CodeBase()
    IL_0064:  call       string [mscorlib]System.IO.Path::GetDirectoryName(string)
    IL_0069:  newobj     instance void [System]System.Uri::.ctor(string)
    IL_006e:  call       instance string [System]System.Uri::get_LocalPath()
    IL_0073:  stloc.s    V_4
    IL_0075:  ldloc.s    V_4
    IL_0077:  call       class [mscorlib]System.IO.DirectoryInfo [mscorlib]System.IO.Directory::GetParent(string)
    IL_007c:  callvirt   instance string [mscorlib]System.IO.FileSystemInfo::get_FullName()
    IL_0081:  ldstr      "Bin"
    IL_0086:  call       string [Kingdee.K3.PLM.Common.Core]Kingdee.K3.PLM.Common.Core.FileSystem.FileSystemHelper::Combine(string,
                                                                                                                            string)
    IL_008b:  stloc.0
    IL_008c:  ldloc.0
    IL_008d:  call       string [Kingdee.K3.PLM.Common.Core]Kingdee.K3.PLM.Common.Core.FileSystem.FileSystemHelper::GetBinPath(string)
    IL_0092:  stloc.0
    IL_0093:  ldloc.0
    IL_0094:  ldstr      "Kingdee.K3.PLM.Industry.*.Common.BusinessEntity.dll"
    IL_0099:  call       string[] [mscorlib]System.IO.Directory::GetFiles(string,
                                                                          string)
    IL_009e:  call       class [mscorlib]System.Collections.Generic.List`1<!!0> [System.Core]System.Linq.Enumerable::ToList<string>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>)
    IL_00a3:  stloc.s    V_5
    IL_00a5:  ldloc.s    V_5
    IL_00a7:  ldloc.0
    IL_00a8:  ldstr      "ISV.*.Common.BusinessEntity.dll"
    IL_00ad:  call       string[] [mscorlib]System.IO.Directory::GetFiles(string,
                                                                          string)
    IL_00b2:  call       class [mscorlib]System.Collections.Generic.List`1<!!0> [System.Core]System.Linq.Enumerable::ToList<string>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>)
    IL_00b7:  callvirt   instance void class [mscorlib]System.Collections.Generic.List`1<string>::AddRange(class [mscorlib]System.Collections.Generic.IEnumerable`1<!0>)
    IL_00bc:  ldstr      ";"
    IL_00c1:  ldloc.s    V_5
    IL_00c3:  ldsfld     class [mscorlib]System.Func`2<string,string> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::'CS$<>9__CachedAnonymousMethodDelegate1'
    IL_00c8:  brtrue.s   IL_00db

    IL_00ca:  ldnull
    IL_00cb:  ldftn      string Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::'<GetComponentNames>b__0'(string)
    IL_00d1:  newobj     instance void class [mscorlib]System.Func`2<string,string>::.ctor(object,
                                                                                           native int)
    IL_00d6:  stsfld     class [mscorlib]System.Func`2<string,string> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::'CS$<>9__CachedAnonymousMethodDelegate1'
    IL_00db:  ldsfld     class [mscorlib]System.Func`2<string,string> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::'CS$<>9__CachedAnonymousMethodDelegate1'
    IL_00e0:  call       class [mscorlib]System.Collections.Generic.IEnumerable`1<!!1> [System.Core]System.Linq.Enumerable::Select<string,string>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>,
                                                                                                                                                  class [mscorlib]System.Func`2<!!0,!!1>)
    IL_00e5:  call       string [mscorlib]System.String::Join(string,
                                                              class [mscorlib]System.Collections.Generic.IEnumerable`1<string>)
    IL_00ea:  stsfld     string Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_binPath
    IL_00ef:  ldsfld     string Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_binPath
    IL_00f4:  ret
  } // end of method PLMExtensionFactory::GetComponentNames

  .method private hidebysig specialname static 
          string[]  get__assemblyNames() cil managed
  {
    // 代码大小       152 (0x98)
    .maxstack  4
    .locals init (class [mscorlib]System.Collections.Generic.List`1<string> V_0,
             string V_1,
             string V_2,
             class [mscorlib]System.Collections.Generic.List`1<string> V_3,
             char[] V_4,
             string[] V_5,
             int32 V_6)
    IL_0000:  ldsfld     string[] Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_assemblynames
    IL_0005:  brtrue     IL_0092

    IL_000a:  newobj     instance void class [mscorlib]System.Collections.Generic.List`1<string>::.ctor()
    IL_000f:  stloc.3
    IL_0010:  ldloc.3
    IL_0011:  ldstr      "Kingdee.K3.PLM.STD.Common.BusinessEntity"
    IL_0016:  callvirt   instance void class [mscorlib]System.Collections.Generic.List`1<string>::Add(!0)
    IL_001b:  ldloc.3
    IL_001c:  ldstr      "Kingdee.K3.PLM.WF.Common.BusinessEntity"
    IL_0021:  callvirt   instance void class [mscorlib]System.Collections.Generic.List`1<string>::Add(!0)
    IL_0026:  ldloc.3
    IL_0027:  stloc.0
    IL_0028:  ldstr      "PLM_BusinessPlugins"
    IL_002d:  call       string [Kingdee.K3.PLM.Common.Framework]Kingdee.K3.PLM.Common.Framework.SystemConfig::GetCommonConfiguration(string)
    IL_0032:  stloc.1
    IL_0033:  ldloc.1
    IL_0034:  call       bool [mscorlib]System.String::IsNullOrWhiteSpace(string)
    IL_0039:  brfalse.s  IL_0041

    IL_003b:  call       string Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::GetComponentNames()
    IL_0040:  stloc.1
    IL_0041:  ldloc.1
    IL_0042:  call       bool [mscorlib]System.String::IsNullOrWhiteSpace(string)
    IL_0047:  brtrue.s   IL_0082

    IL_0049:  ldloc.1
    IL_004a:  ldc.i4.1
    IL_004b:  newarr     [mscorlib]System.Char
    IL_0050:  stloc.s    V_4
    IL_0052:  ldloc.s    V_4
    IL_0054:  ldc.i4.0
    IL_0055:  ldc.i4.s   59
    IL_0057:  stelem.i2
    IL_0058:  ldloc.s    V_4
    IL_005a:  ldc.i4.1
    IL_005b:  callvirt   instance string[] [mscorlib]System.String::Split(char[],
                                                                          valuetype [mscorlib]System.StringSplitOptions)
    IL_0060:  stloc.s    V_5
    IL_0062:  ldc.i4.0
    IL_0063:  stloc.s    V_6
    IL_0065:  br.s       IL_007a

    IL_0067:  ldloc.s    V_5
    IL_0069:  ldloc.s    V_6
    IL_006b:  ldelem.ref
    IL_006c:  stloc.2
    IL_006d:  ldloc.0
    IL_006e:  ldloc.2
    IL_006f:  callvirt   instance void class [mscorlib]System.Collections.Generic.List`1<string>::Add(!0)
    IL_0074:  ldloc.s    V_6
    IL_0076:  ldc.i4.1
    IL_0077:  add
    IL_0078:  stloc.s    V_6
    IL_007a:  ldloc.s    V_6
    IL_007c:  ldloc.s    V_5
    IL_007e:  ldlen
    IL_007f:  conv.i4
    IL_0080:  blt.s      IL_0067

    IL_0082:  ldloc.0
    IL_0083:  call       class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0> [System.Core]System.Linq.Enumerable::Distinct<string>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>)
    IL_0088:  call       !!0[] [System.Core]System.Linq.Enumerable::ToArray<string>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>)
    IL_008d:  stsfld     string[] Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_assemblynames
    IL_0092:  ldsfld     string[] Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_assemblynames
    IL_0097:  ret
  } // end of method PLMExtensionFactory::get__assemblyNames

  .method public hidebysig static !!T  Create<T>([opt] bool isLast) cil managed
  {
    .param [1] = bool(true)
    // 代码大小       105 (0x69)
    .maxstack  2
    .locals init (class [mscorlib]System.Type V_0,
             class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> V_1,
             class [mscorlib]System.Type V_2)
    IL_0000:  ldtoken    !!T
    IL_0005:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_000a:  stloc.0
    IL_000b:  call       class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::GetTypes()
    IL_0010:  stloc.1
    IL_0011:  ldloc.1
    IL_0012:  ldloc.0
    IL_0013:  callvirt   instance bool class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>>::ContainsKey(!0)
    IL_0018:  brfalse.s  IL_0029

    IL_001a:  ldloc.1
    IL_001b:  ldloc.0
    IL_001c:  callvirt   instance !1 class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>>::get_Item(!0)
    IL_0021:  callvirt   instance int32 class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>::get_Count()
    IL_0026:  ldc.i4.1
    IL_0027:  bge.s      IL_003f

    IL_0029:  ldstr      "can not construct a instance with interface:"
    IL_002e:  ldloc.0
    IL_002f:  callvirt   instance string [mscorlib]System.Reflection.MemberInfo::get_Name()
    IL_0034:  call       string [mscorlib]System.String::Concat(string,
                                                                string)
    IL_0039:  newobj     instance void [mscorlib]System.Exception::.ctor(string)
    IL_003e:  throw

    IL_003f:  ldarg.0
    IL_0040:  brtrue.s   IL_0050

    IL_0042:  ldloc.1
    IL_0043:  ldloc.0
    IL_0044:  callvirt   instance !1 class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>>::get_Item(!0)
    IL_0049:  call       !!0 [System.Core]System.Linq.Enumerable::First<class [mscorlib]System.Type>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>)
    IL_004e:  br.s       IL_005c

    IL_0050:  ldloc.1
    IL_0051:  ldloc.0
    IL_0052:  callvirt   instance !1 class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>>::get_Item(!0)
    IL_0057:  call       !!0 [System.Core]System.Linq.Enumerable::Last<class [mscorlib]System.Type>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>)
    IL_005c:  stloc.2
    IL_005d:  ldloc.2
    IL_005e:  call       object [Kingdee.K3.PLM.Common.Core]Kingdee.K3.PLM.Common.Core.Reflection.ILGenerator::GetObject(class [mscorlib]System.Type)
    IL_0063:  unbox.any  !!T
    IL_0068:  ret
  } // end of method PLMExtensionFactory::Create

  .method public hidebysig static class [mscorlib]System.Collections.Generic.List`1<!!T> 
          CreatePipe<T>() cil managed
  {
    // 代码大小       102 (0x66)
    .maxstack  2
    .locals init (class [mscorlib]System.Type V_0,
             class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> V_1,
             class [mscorlib]System.Collections.Generic.List`1<!!T> V_2,
             class [mscorlib]System.Type V_3,
             valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class [mscorlib]System.Type> V_4)
    IL_0000:  ldtoken    !!T
    IL_0005:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_000a:  stloc.0
    IL_000b:  call       class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::GetTypes()
    IL_0010:  stloc.1
    IL_0011:  newobj     instance void class [mscorlib]System.Collections.Generic.List`1<!!T>::.ctor()
    IL_0016:  stloc.2
    IL_0017:  ldloc.1
    IL_0018:  ldloc.0
    IL_0019:  callvirt   instance bool class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>>::ContainsKey(!0)
    IL_001e:  brtrue.s   IL_0022

    IL_0020:  ldloc.2
    IL_0021:  ret

    IL_0022:  ldloc.1
    IL_0023:  ldloc.0
    IL_0024:  callvirt   instance !1 class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>>::get_Item(!0)
    IL_0029:  callvirt   instance valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<!0> class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>::GetEnumerator()
    IL_002e:  stloc.s    V_4
    .try
    {
      IL_0030:  br.s       IL_004b

      IL_0032:  ldloca.s   V_4
      IL_0034:  call       instance !0 valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class [mscorlib]System.Type>::get_Current()
      IL_0039:  stloc.3
      IL_003a:  ldloc.2
      IL_003b:  ldloc.3
      IL_003c:  call       object [Kingdee.K3.PLM.Common.Core]Kingdee.K3.PLM.Common.Core.Reflection.ILGenerator::GetObject(class [mscorlib]System.Type)
      IL_0041:  unbox.any  !!T
      IL_0046:  callvirt   instance void class [mscorlib]System.Collections.Generic.List`1<!!T>::Add(!0)
      IL_004b:  ldloca.s   V_4
      IL_004d:  call       instance bool valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class [mscorlib]System.Type>::MoveNext()
      IL_0052:  brtrue.s   IL_0032

      IL_0054:  leave.s    IL_0064

    }  // end .try
    finally
    {
      IL_0056:  ldloca.s   V_4
      IL_0058:  constrained. valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class [mscorlib]System.Type>
      IL_005e:  callvirt   instance void [mscorlib]System.IDisposable::Dispose()
      IL_0063:  endfinally
    }  // end handler
    IL_0064:  ldloc.2
    IL_0065:  ret
  } // end of method PLMExtensionFactory::CreatePipe

  .method public hidebysig static class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> 
          GetTypes() cil managed
  {
    // 代码大小       348 (0x15c)
    .maxstack  3
    .locals init (class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> V_0,
             class [mscorlib]System.Type V_1,
             class [mscorlib]System.Type V_2,
             string V_3,
             class [mscorlib]System.Reflection.Assembly V_4,
             class [mscorlib]System.Type V_5,
             class [mscorlib]System.Type V_6,
             class [mscorlib]System.Exception V_7,
             bool V_8,
             class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> V_9,
             object V_10,
             class [mscorlib]System.Type[] V_11,
             int32 V_12,
             string[] V_13,
             int32 V_14,
             class [mscorlib]System.Type[] V_15,
             int32 V_16,
             class [mscorlib]System.Collections.Generic.IEnumerator`1<class [mscorlib]System.Type> V_17)
    IL_0000:  ldsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_interfaceTypes
    IL_0005:  brfalse.s  IL_000d

    IL_0007:  ldsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_interfaceTypes
    IL_000c:  ret

    IL_000d:  ldc.i4.0
    IL_000e:  stloc.s    V_8
    .try
    {
      IL_0010:  ldsfld     object Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_lockObject
      IL_0015:  dup
      IL_0016:  stloc.s    V_10
      IL_0018:  ldloca.s   V_8
      IL_001a:  call       void [mscorlib]System.Threading.Monitor::Enter(object,
                                                                          bool&)
      IL_001f:  ldsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_interfaceTypes
      IL_0024:  brfalse.s  IL_0032

      IL_0026:  ldsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_interfaceTypes
      IL_002b:  stloc.s    V_9
      IL_002d:  leave      IL_0159

      IL_0032:  newobj     instance void class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>>::.ctor()
      IL_0037:  stloc.0
      IL_0038:  ldsfld     class [mscorlib]System.Type[] Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::interfaces
      IL_003d:  stloc.s    V_11
      IL_003f:  ldc.i4.0
      IL_0040:  stloc.s    V_12
      IL_0042:  br.s       IL_005c

      IL_0044:  ldloc.s    V_11
      IL_0046:  ldloc.s    V_12
      IL_0048:  ldelem.ref
      IL_0049:  stloc.1
      IL_004a:  ldloc.0
      IL_004b:  ldloc.1
      IL_004c:  newobj     instance void class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>::.ctor()
      IL_0051:  callvirt   instance void class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>>::set_Item(!0,
                                                                                                                                                                                                                                    !1)
      IL_0056:  ldloc.s    V_12
      IL_0058:  ldc.i4.1
      IL_0059:  add
      IL_005a:  stloc.s    V_12
      IL_005c:  ldloc.s    V_12
      IL_005e:  ldloc.s    V_11
      IL_0060:  ldlen
      IL_0061:  conv.i4
      IL_0062:  blt.s      IL_0044

      IL_0064:  ldtoken    Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory
      IL_0069:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
      IL_006e:  stloc.2
      IL_006f:  call       string[] Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::get__assemblyNames()
      IL_0074:  stloc.s    V_13
      IL_0076:  ldc.i4.0
      IL_0077:  stloc.s    V_14
      IL_0079:  br         IL_0133

      IL_007e:  ldloc.s    V_13
      IL_0080:  ldloc.s    V_14
      IL_0082:  ldelem.ref
      IL_0083:  stloc.3
      IL_0084:  ldloc.3
      IL_0085:  call       class [mscorlib]System.Reflection.Assembly [mscorlib]System.Reflection.Assembly::Load(string)
      IL_008a:  stloc.s    V_4
      IL_008c:  ldloc.s    V_4
      IL_008e:  ldnull
      IL_008f:  call       bool [mscorlib]System.Reflection.Assembly::op_Equality(class [mscorlib]System.Reflection.Assembly,
                                                                                  class [mscorlib]System.Reflection.Assembly)
      IL_0094:  brtrue     IL_012d

      .try
      {
        IL_0099:  ldloc.s    V_4
        IL_009b:  callvirt   instance class [mscorlib]System.Type[] [mscorlib]System.Reflection.Assembly::GetTypes()
        IL_00a0:  stloc.s    V_15
        IL_00a2:  ldc.i4.0
        IL_00a3:  stloc.s    V_16
        IL_00a5:  br.s       IL_0107

        IL_00a7:  ldloc.s    V_15
        IL_00a9:  ldloc.s    V_16
        IL_00ab:  ldelem.ref
        IL_00ac:  stloc.s    V_5
        IL_00ae:  ldloc.s    V_5
        IL_00b0:  ldloc.2
        IL_00b1:  call       bool [mscorlib]System.Type::op_Equality(class [mscorlib]System.Type,
                                                                     class [mscorlib]System.Type)
        IL_00b6:  brtrue.s   IL_0101

        IL_00b8:  ldloc.0
        IL_00b9:  callvirt   instance class [mscorlib]System.Collections.Generic.ICollection`1<!0> class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>>::get_Keys()
        IL_00be:  callvirt   instance class [mscorlib]System.Collections.Generic.IEnumerator`1<!0> class [mscorlib]System.Collections.Generic.IEnumerable`1<class [mscorlib]System.Type>::GetEnumerator()
        IL_00c3:  stloc.s    V_17
        .try
        {
          IL_00c5:  br.s       IL_00ea

          IL_00c7:  ldloc.s    V_17
          IL_00c9:  callvirt   instance !0 class [mscorlib]System.Collections.Generic.IEnumerator`1<class [mscorlib]System.Type>::get_Current()
          IL_00ce:  stloc.s    V_6
          IL_00d0:  ldloc.s    V_6
          IL_00d2:  ldloc.s    V_5
          IL_00d4:  callvirt   instance bool [mscorlib]System.Type::IsAssignableFrom(class [mscorlib]System.Type)
          IL_00d9:  brfalse.s  IL_00ea

          IL_00db:  ldloc.0
          IL_00dc:  ldloc.s    V_6
          IL_00de:  callvirt   instance !1 class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>>::get_Item(!0)
          IL_00e3:  ldloc.s    V_5
          IL_00e5:  callvirt   instance void class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>::Add(!0)
          IL_00ea:  ldloc.s    V_17
          IL_00ec:  callvirt   instance bool [mscorlib]System.Collections.IEnumerator::MoveNext()
          IL_00f1:  brtrue.s   IL_00c7

          IL_00f3:  leave.s    IL_0101

        }  // end .try
        finally
        {
          IL_00f5:  ldloc.s    V_17
          IL_00f7:  brfalse.s  IL_0100

          IL_00f9:  ldloc.s    V_17
          IL_00fb:  callvirt   instance void [mscorlib]System.IDisposable::Dispose()
          IL_0100:  endfinally
        }  // end handler
        IL_0101:  ldloc.s    V_16
        IL_0103:  ldc.i4.1
        IL_0104:  add
        IL_0105:  stloc.s    V_16
        IL_0107:  ldloc.s    V_16
        IL_0109:  ldloc.s    V_15
        IL_010b:  ldlen
        IL_010c:  conv.i4
        IL_010d:  blt.s      IL_00a7

        IL_010f:  leave.s    IL_012d

      }  // end .try
      catch [mscorlib]System.Exception 
      {
        IL_0111:  stloc.s    V_7
        IL_0113:  ldstr      "{0}:{1}"
        IL_0118:  ldloc.3
        IL_0119:  ldloc.s    V_7
        IL_011b:  callvirt   instance string [mscorlib]System.Exception::get_Message()
        IL_0120:  call       string [mscorlib]System.String::Format(string,
                                                                    object,
                                                                    object)
        IL_0125:  ldloc.s    V_7
        IL_0127:  newobj     instance void [mscorlib]System.Exception::.ctor(string,
                                                                             class [mscorlib]System.Exception)
        IL_012c:  throw

      }  // end handler
      IL_012d:  ldloc.s    V_14
      IL_012f:  ldc.i4.1
      IL_0130:  add
      IL_0131:  stloc.s    V_14
      IL_0133:  ldloc.s    V_14
      IL_0135:  ldloc.s    V_13
      IL_0137:  ldlen
      IL_0138:  conv.i4
      IL_0139:  blt        IL_007e

      IL_013e:  ldloc.0
      IL_013f:  stsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_interfaceTypes
      IL_0144:  ldsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_interfaceTypes
      IL_0149:  stloc.s    V_9
      IL_014b:  leave.s    IL_0159

    }  // end .try
    finally
    {
      IL_014d:  ldloc.s    V_8
      IL_014f:  brfalse.s  IL_0158

      IL_0151:  ldloc.s    V_10
      IL_0153:  call       void [mscorlib]System.Threading.Monitor::Exit(object)
      IL_0158:  endfinally
    }  // end handler
    IL_0159:  ldloc.s    V_9
    IL_015b:  ret
  } // end of method PLMExtensionFactory::GetTypes

  .method public hidebysig static !!T  Instance<T>() cil managed
  {
    // 代码大小       78 (0x4e)
    .maxstack  3
    .locals init (class [mscorlib]System.Type V_0)
    IL_0000:  ldtoken    !!T
    IL_0005:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_000a:  stloc.0
    IL_000b:  ldsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_cacheInstance
    IL_0010:  ldloc.0
    IL_0011:  callvirt   instance string [mscorlib]System.Type::get_FullName()
    IL_0016:  callvirt   instance bool class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object>::ContainsKey(!0)
    IL_001b:  brtrue.s   IL_0038

    IL_001d:  ldsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_cacheInstance
    IL_0022:  ldloc.0
    IL_0023:  callvirt   instance string [mscorlib]System.Type::get_FullName()
    IL_0028:  ldc.i4.1
    IL_0029:  call       !!0 Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::Create<!!0>(bool)
    IL_002e:  box        !!T
    IL_0033:  callvirt   instance void class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object>::set_Item(!0,
                                                                                                                                     !1)
    IL_0038:  ldsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_cacheInstance
    IL_003d:  ldloc.0
    IL_003e:  callvirt   instance string [mscorlib]System.Type::get_FullName()
    IL_0043:  callvirt   instance !1 class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object>::get_Item(!0)
    IL_0048:  unbox.any  !!T
    IL_004d:  ret
  } // end of method PLMExtensionFactory::Instance

  .method public hidebysig static class [mscorlib]System.Collections.Generic.List`1<!!T> 
          Instances<T>() cil managed
  {
    // 代码大小       72 (0x48)
    .maxstack  3
    .locals init (class [mscorlib]System.Type V_0)
    IL_0000:  ldtoken    !!T
    IL_0005:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_000a:  stloc.0
    IL_000b:  ldsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_cacheInstance
    IL_0010:  ldloc.0
    IL_0011:  callvirt   instance string [mscorlib]System.Type::get_FullName()
    IL_0016:  callvirt   instance bool class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object>::ContainsKey(!0)
    IL_001b:  brtrue.s   IL_0032

    IL_001d:  ldsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_cacheInstance
    IL_0022:  ldloc.0
    IL_0023:  callvirt   instance string [mscorlib]System.Type::get_FullName()
    IL_0028:  call       class [mscorlib]System.Collections.Generic.List`1<!!0> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::CreatePipe<!!0>()
    IL_002d:  callvirt   instance void class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object>::set_Item(!0,
                                                                                                                                     !1)
    IL_0032:  ldsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_cacheInstance
    IL_0037:  ldloc.0
    IL_0038:  callvirt   instance string [mscorlib]System.Type::get_FullName()
    IL_003d:  callvirt   instance !1 class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object>::get_Item(!0)
    IL_0042:  castclass  class [mscorlib]System.Collections.Generic.List`1<!!T>
    IL_0047:  ret
  } // end of method PLMExtensionFactory::Instances

  .method public hidebysig specialname rtspecialname 
          instance void  .ctor() cil managed
  {
    // 代码大小       7 (0x7)
    .maxstack  8
    IL_0000:  ldarg.0
    IL_0001:  call       instance void [mscorlib]System.Object::.ctor()
    IL_0006:  ret
  } // end of method PLMExtensionFactory::.ctor

  .method private hidebysig static string 
          '<GetComponentNames>b__0'(string m) cil managed
  {
    .custom instance void [mscorlib]System.Runtime.CompilerServices.CompilerGeneratedAttribute::.ctor() = ( 01 00 00 00 ) 
    // 代码大小       7 (0x7)
    .maxstack  8
    IL_0000:  ldarg.0
    IL_0001:  call       string [mscorlib]System.IO.Path::GetFileNameWithoutExtension(string)
    IL_0006:  ret
  } // end of method PLMExtensionFactory::'<GetComponentNames>b__0'

  .method private hidebysig specialname rtspecialname static 
          void  .cctor() cil managed
  {
    // 代码大小       856 (0x358)
    .maxstack  3
    .locals init (class [mscorlib]System.Type[] V_0)
    IL_0000:  ldnull
    IL_0001:  stsfld     string[] Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_assemblynames
    IL_0006:  ldnull
    IL_0007:  stsfld     string Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_binPath
    IL_000c:  ldc.i4.s   58
    IL_000e:  newarr     [mscorlib]System.Type
    IL_0013:  stloc.0
    IL_0014:  ldloc.0
    IL_0015:  ldc.i4.0
    IL_0016:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Switchers.IControlStageSwitcher
    IL_001b:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0020:  stelem.ref
    IL_0021:  ldloc.0
    IL_0022:  ldc.i4.1
    IL_0023:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Base.IDeleteOperation
    IL_0028:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_002d:  stelem.ref
    IL_002e:  ldloc.0
    IL_002f:  ldc.i4.2
    IL_0030:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Base.IDirectSaveOperation
    IL_0035:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_003a:  stelem.ref
    IL_003b:  ldloc.0
    IL_003c:  ldc.i4.3
    IL_003d:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Common.IMessageToObjectRouter
    IL_0042:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0047:  stelem.ref
    IL_0048:  ldloc.0
    IL_0049:  ldc.i4.4
    IL_004a:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Base.IAllocateOperation
    IL_004f:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0054:  stelem.ref
    IL_0055:  ldloc.0
    IL_0056:  ldc.i4.5
    IL_0057:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Base.AbstractCategoryBusinessExtension
    IL_005c:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0061:  stelem.ref
    IL_0062:  ldloc.0
    IL_0063:  ldc.i4.6
    IL_0064:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.STD.Material.IMaterialSyncService
    IL_0069:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_006e:  stelem.ref
    IL_006f:  ldloc.0
    IL_0070:  ldc.i4.7
    IL_0071:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.STD.BOM.IBomSyncService
    IL_0076:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_007b:  stelem.ref
    IL_007c:  ldloc.0
    IL_007d:  ldc.i4.8
    IL_007e:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Base.AbstractBaseBillOperation
    IL_0083:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0088:  stelem.ref
    IL_0089:  ldloc.0
    IL_008a:  ldc.i4.s   9
    IL_008c:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Base.AbstractBaseListOperation
    IL_0091:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0096:  stelem.ref
    IL_0097:  ldloc.0
    IL_0098:  ldc.i4.s   10
    IL_009a:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.STD.EngineeringChange.ICreateTVersionService
    IL_009f:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_00a4:  stelem.ref
    IL_00a5:  ldloc.0
    IL_00a6:  ldc.i4.s   11
    IL_00a8:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.STD.EngineeringChange.ISetTVersionEffectiveService
    IL_00ad:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_00b2:  stelem.ref
    IL_00b3:  ldloc.0
    IL_00b4:  ldc.i4.s   12
    IL_00b6:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Common.IDigitPlaceholderTree
    IL_00bb:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_00c0:  stelem.ref
    IL_00c1:  ldloc.0
    IL_00c2:  ldc.i4.s   13
    IL_00c4:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.WF.IWFActivityManager
    IL_00c9:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_00ce:  stelem.ref
    IL_00cf:  ldloc.0
    IL_00d0:  ldc.i4.s   14
    IL_00d2:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.WF.IWFAssginManager
    IL_00d7:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_00dc:  stelem.ref
    IL_00dd:  ldloc.0
    IL_00de:  ldc.i4.s   15
    IL_00e0:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.WF.IWFInstanceManager
    IL_00e5:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_00ea:  stelem.ref
    IL_00eb:  ldloc.0
    IL_00ec:  ldc.i4.s   16
    IL_00ee:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.WF.IWFRecieverManager
    IL_00f3:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_00f8:  stelem.ref
    IL_00f9:  ldloc.0
    IL_00fa:  ldc.i4.s   17
    IL_00fc:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Version.IVersionSave
    IL_0101:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0106:  stelem.ref
    IL_0107:  ldloc.0
    IL_0108:  ldc.i4.s   18
    IL_010a:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Version.IVersionManagerEx
    IL_010f:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0114:  stelem.ref
    IL_0115:  ldloc.0
    IL_0116:  ldc.i4.s   19
    IL_0118:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Switchers.IStatusConvertManagerEx
    IL_011d:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0122:  stelem.ref
    IL_0123:  ldloc.0
    IL_0124:  ldc.i4.s   20
    IL_0126:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Factory.ICreateFactoryModelTempEx
    IL_012b:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0130:  stelem.ref
    IL_0131:  ldloc.0
    IL_0132:  ldc.i4.s   21
    IL_0134:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.STD.EngineeringChange.IECObjectEntityManagerEx
    IL_0139:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_013e:  stelem.ref
    IL_013f:  ldloc.0
    IL_0140:  ldc.i4.s   22
    IL_0142:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.STD.Project.IProjectSyncManagerEx
    IL_0147:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_014c:  stelem.ref
    IL_014d:  ldloc.0
    IL_014e:  ldc.i4.s   23
    IL_0150:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.CategoryStatus.ICategoryContractEx
    IL_0155:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_015a:  stelem.ref
    IL_015b:  ldloc.0
    IL_015c:  ldc.i4.s   24
    IL_015e:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.CategoryPlguIn.ICategoryConfigFormEx
    IL_0163:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0168:  stelem.ref
    IL_0169:  ldloc.0
    IL_016a:  ldc.i4.s   25
    IL_016c:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Bom.IBomBaseObjectBillEx
    IL_0171:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0176:  stelem.ref
    IL_0177:  ldloc.0
    IL_0178:  ldc.i4.s   26
    IL_017a:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.WF.IApplyObjectBillEx
    IL_017f:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0184:  stelem.ref
    IL_0185:  ldloc.0
    IL_0186:  ldc.i4.s   27
    IL_0188:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.WF.ICategoryFlowFormEx
    IL_018d:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0192:  stelem.ref
    IL_0193:  ldloc.0
    IL_0194:  ldc.i4.s   28
    IL_0196:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.CategoryPlguIn.ICategoryManagerEx
    IL_019b:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_01a0:  stelem.ref
    IL_01a1:  ldloc.0
    IL_01a2:  ldc.i4.s   29
    IL_01a4:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Switchers.IStatusConvertValidatorEx
    IL_01a9:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_01ae:  stelem.ref
    IL_01af:  ldloc.0
    IL_01b0:  ldc.i4.s   30
    IL_01b2:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.CategoryPlguIn.ICategoryBillEx
    IL_01b7:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_01bc:  stelem.ref
    IL_01bd:  ldloc.0
    IL_01be:  ldc.i4.s   31
    IL_01c0:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.STD.BOM.IBomManagerEx
    IL_01c5:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_01ca:  stelem.ref
    IL_01cb:  ldloc.0
    IL_01cc:  ldc.i4.s   32
    IL_01ce:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.STD.BOM.IBomFormViewEx
    IL_01d3:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_01d8:  stelem.ref
    IL_01d9:  ldloc.0
    IL_01da:  ldc.i4.s   33
    IL_01dc:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.CategoryPlguIn.ICategoryAllocationRuleFormEx
    IL_01e1:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_01e6:  stelem.ref
    IL_01e7:  ldloc.0
    IL_01e8:  ldc.i4.s   34
    IL_01ea:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.CategoryPlguIn.IFrameworkViewManagerEx
    IL_01ef:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_01f4:  stelem.ref
    IL_01f5:  ldloc.0
    IL_01f6:  ldc.i4.s   35
    IL_01f8:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.WF.ITakeMatrialEx
    IL_01fd:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0202:  stelem.ref
    IL_0203:  ldloc.0
    IL_0204:  ldc.i4.s   36
    IL_0206:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.WF.IWFOtherFLowTemplateEx
    IL_020b:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0210:  stelem.ref
    IL_0211:  ldloc.0
    IL_0212:  ldc.i4.s   37
    IL_0214:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.WF.IFlowNodeConfigPluginEx
    IL_0219:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_021e:  stelem.ref
    IL_021f:  ldloc.0
    IL_0220:  ldc.i4.s   38
    IL_0222:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Base.IPlatformTreeBillEx
    IL_0227:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_022c:  stelem.ref
    IL_022d:  ldloc.0
    IL_022e:  ldc.i4.s   39
    IL_0230:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Base.ILibarayObjectListEx
    IL_0235:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_023a:  stelem.ref
    IL_023b:  ldloc.0
    IL_023c:  ldc.i4.s   40
    IL_023e:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Base.IBaseObjectBillEx
    IL_0243:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0248:  stelem.ref
    IL_0249:  ldloc.0
    IL_024a:  ldc.i4.s   41
    IL_024c:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Base.IBaseObjectListEx
    IL_0251:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0256:  stelem.ref
    IL_0257:  ldloc.0
    IL_0258:  ldc.i4.s   42
    IL_025a:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Metadata.IFieldEntryManagerEx
    IL_025f:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0264:  stelem.ref
    IL_0265:  ldloc.0
    IL_0266:  ldc.i4.s   43
    IL_0268:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.CAD.ICADImportFormEx
    IL_026d:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0272:  stelem.ref
    IL_0273:  ldloc.0
    IL_0274:  ldc.i4.s   44
    IL_0276:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.LifeCycleStage.ILifeCycleStageDynamicFormEx
    IL_027b:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0280:  stelem.ref
    IL_0281:  ldloc.0
    IL_0282:  ldc.i4.s   45
    IL_0284:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.ModuleCFG.IRelatedObjectsListEx
    IL_0289:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_028e:  stelem.ref
    IL_028f:  ldloc.0
    IL_0290:  ldc.i4.s   46
    IL_0292:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.CategoryPlguIn.IRelatedObjectsBillEx
    IL_0297:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_029c:  stelem.ref
    IL_029d:  ldloc.0
    IL_029e:  ldc.i4.s   47
    IL_02a0:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.EngineeringChange.IECObjectEntityBillEx
    IL_02a5:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_02aa:  stelem.ref
    IL_02ab:  ldloc.0
    IL_02ac:  ldc.i4.s   48
    IL_02ae:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.STD.Project.IProjectObjectBillEx
    IL_02b3:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_02b8:  stelem.ref
    IL_02b9:  ldloc.0
    IL_02ba:  ldc.i4.s   49
    IL_02bc:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Bom.IERPBomConvertBillEx
    IL_02c1:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_02c6:  stelem.ref
    IL_02c7:  ldloc.0
    IL_02c8:  ldc.i4.s   50
    IL_02ca:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.CategoryPlguIn.IControlRuleCfgFormEx
    IL_02cf:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_02d4:  stelem.ref
    IL_02d5:  ldloc.0
    IL_02d6:  ldc.i4.s   51
    IL_02d8:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Bom.IBomModelEx
    IL_02dd:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_02e2:  stelem.ref
    IL_02e3:  ldloc.0
    IL_02e4:  ldc.i4.s   52
    IL_02e6:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.Bom.IPushDownFormEx
    IL_02eb:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_02f0:  stelem.ref
    IL_02f1:  ldloc.0
    IL_02f2:  ldc.i4.s   53
    IL_02f4:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.STD.Project.ITaskStageSwitcherEx
    IL_02f9:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_02fe:  stelem.ref
    IL_02ff:  ldloc.0
    IL_0300:  ldc.i4.s   54
    IL_0302:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.WF.IFlowOperationServiceEx
    IL_0307:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_030c:  stelem.ref
    IL_030d:  ldloc.0
    IL_030e:  ldc.i4.s   55
    IL_0310:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.WF.IWorkFlowMetaManagerEx
    IL_0315:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_031a:  stelem.ref
    IL_031b:  ldloc.0
    IL_031c:  ldc.i4.s   56
    IL_031e:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.EngineeringChange.IECNOperationService
    IL_0323:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0328:  stelem.ref
    IL_0329:  ldloc.0
    IL_032a:  ldc.i4.s   57
    IL_032c:  ldtoken    [Kingdee.K3.PLM.CFG.Common.Interface]Kingdee.K3.PLM.CFG.Common.Interface.CAD.Operation.IRelatedIndexMatValidatorEx
    IL_0331:  call       class [mscorlib]System.Type [mscorlib]System.Type::GetTypeFromHandle(valuetype [mscorlib]System.RuntimeTypeHandle)
    IL_0336:  stelem.ref
    IL_0337:  ldloc.0
    IL_0338:  stsfld     class [mscorlib]System.Type[] Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::interfaces
    IL_033d:  ldnull
    IL_033e:  stsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<class [mscorlib]System.Type,class [mscorlib]System.Collections.Generic.List`1<class [mscorlib]System.Type>> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_interfaceTypes
    IL_0343:  newobj     instance void [mscorlib]System.Object::.ctor()
    IL_0348:  stsfld     object Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_lockObject
    IL_034d:  newobj     instance void class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object>::.ctor()
    IL_0352:  stsfld     class [mscorlib]System.Collections.Concurrent.ConcurrentDictionary`2<string,object> Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::_cacheInstance
    IL_0357:  ret
  } // end of method PLMExtensionFactory::.cctor

  .property string[] _assemblyNames()
  {
    .get string[] Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory::get__assemblyNames()
  } // end of property PLMExtensionFactory::_assemblyNames
} // end of class Kingdee.K3.PLM.CFG.Common.BusinessEntity.Common.PLMExtensionFactory

// *********** 反汇编完成 ***********************
// 警告: 创建了 Win32 资源文件 E:\vs project\BD.Standard.桥田.OrderServicePlugIn\.temp\sandbox\ses_daa9186b3ffeUiKDD3pUels9vY\plm_ext_factory.res
