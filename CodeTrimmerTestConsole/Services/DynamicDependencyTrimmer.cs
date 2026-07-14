using CodeTrimmerTestConsole.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrimmerTestConsole.Services {
    public class DynamicDependencyMemberTrimmer {

        private const string _dynamicDependencyAssemblyName = "CodeTrimmerTestConsole";
        private const string _dynamicDependencyTypeName = "CodeTrimmerTestConsole.Models.DynamicDependencyHelper";
        private const string _dynamicDependencyGenericTypeName = "CodeTrimmerTestConsole.Models.DynamicDependencyGeneric`1";

        //[DynamicDependency("SayHello()")]//代码剪裁 ok        
        [DynamicDependency("SayHello()", typeof(DynamicDependencyHelper))]//代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods,typeof(DynamicDependencyHelper))]//代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok        
        //[DynamicDependency("SayHello()", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerNoParameterMethod() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 无参数方法 start **************");
            Console.WriteLine();

            try {

                var methodInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                         .GetType(_dynamicDependencyTypeName)
                                         ?.GetMethod("SayHello");
                //if (methodInfo is not null) 
                {
                    Console.WriteLine($"method name:{methodInfo?.Name}");
                    methodInfo!.Invoke(null, null);
                }
            }
            catch (Exception ex) {

                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace?.ToString());
            }
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 无参数方法 end **************");
            Console.WriteLine();
        }


        //[DynamicDependency("SayMessage(System.String,System.String)")]// 代码剪裁 ok
        //[DynamicDependency("SayMessage(System.String,System.String)", typeof(DynamicDependencyHelper))]//代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods,typeof(DynamicDependencyHelper))]//代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        [DynamicDependency("SayMessage(System.String,System.String)", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)] // 代码剪裁 ok
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerParametersMethod() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 多参数实例方法 start **************");
            Console.WriteLine();

            var methodInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                     .GetType(_dynamicDependencyTypeName)
                                     ?.GetMethod("SayMessage", [typeof(string), typeof(string)]);

            if (methodInfo is not null) {
                Console.WriteLine($"method name:{methodInfo?.Name}({string.Join(", ", methodInfo!.GetParameters().Select(t => $"{t.ParameterType} {t.Name}"))})");

                var instance = Activator.CreateInstance<DynamicDependencyHelper>();
                methodInfo!.Invoke(instance, ["fang", "你好呀"]);
            }

            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 多参数实例方法 end **************");
            Console.WriteLine();
        }

        //[DynamicDependency("SayMessage(CodeTrimmerTestConsole.Models.SayInputMessage)")] //代码剪裁 ok        
        [DynamicDependency("SayMessage(CodeTrimmerTestConsole.Models.SayInputMessage)", typeof(DynamicDependencyHelper))] //代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(DynamicDependencyHelper))]// 代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        //[DynamicDependency("SayMessage(CodeTrimmerTestConsole.Models.SayInputMessage)", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)] // 代码剪裁 ok
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerCustomTypeParameterMethod() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 自定义类型参数实例方法 start **************");
            Console.WriteLine();

            try {
                var methodInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                         .GetType(_dynamicDependencyTypeName)
                                         ?.GetMethod("SayMessage", [typeof(SayInputMessage)]);

                if (methodInfo is not null) {
                    Console.WriteLine($"method name:{methodInfo?.Name}({string.Join(", ", methodInfo!.GetParameters().Select(t => $"{t.ParameterType} {t.Name}"))})");

                    var instance = Activator.CreateInstance<DynamicDependencyHelper>();
                    methodInfo!.Invoke(instance, [new SayInputMessage() { Name = "fang", Language = "cn", Message = "你好呀" }]);                    
                }
            }
            catch (Exception ex) {

                Console.WriteLine(ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 自定义类型参数实例方法 end **************");
            Console.WriteLine();
        }

        //[DynamicDependency("SayMessage(System.Collections.Generic.List{CodeTrimmerTestConsole.Models.SayInputMessage})")] //代码剪裁 ok
        [DynamicDependency("SayMessage(System.Collections.Generic.List{CodeTrimmerTestConsole.Models.SayInputMessage})", typeof(DynamicDependencyHelper))] //代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(DynamicDependencyHelper))]// 代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        //[DynamicDependency("SayMessage(System.Collections.Generic.List{CodeTrimmerTestConsole.Models.SayInputMessage})", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)] // 代码剪裁 ok
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerCustomTypeListParameterMethod() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 自定义类型List参数实例方法 start **************");
            Console.WriteLine();

            try {
                var methodInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                         .GetType(_dynamicDependencyTypeName)
                                         ?.GetMethod("SayMessage", [typeof(List<SayInputMessage>)]);

                if (methodInfo is not null) {
                    Console.WriteLine($"method name:{methodInfo?.Name}({string.Join(", ", methodInfo!.GetParameters().Select(t => $"{t.ParameterType} {t.Name}"))})");

                    var instance = Activator.CreateInstance<DynamicDependencyHelper>();
                    var messages = Enumerable.Range(0, 3)
                                         .Select(t => new SayInputMessage() {
                                             Name = $"fang{t}",
                                             Language = "cn",
                                             Message = $"你好呀-{t}"
                                         })
                                         .ToList();

                    methodInfo!.Invoke(instance, [messages]);
                }
            }
            catch (Exception ex) {

                Console.WriteLine(ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 自定义类型List参数实例方法 end **************");
            Console.WriteLine();
        }


        //[DynamicDependency("Name")]//代码剪裁 ok
        [DynamicDependency("Name", typeof(DynamicDependencyHelper))]//代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(DynamicDependencyHelper))]//代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        //[DynamicDependency("Name", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerProperty() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 属性 start **************");
            Console.WriteLine();

            var propertyInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                     .GetType(_dynamicDependencyTypeName)
                                     ?.GetProperty("Name");

            if (propertyInfo is not null) {
                var instance = Activator.CreateInstance<DynamicDependencyHelper>();
                Console.WriteLine($"property name:{propertyInfo!.Name},property type:{propertyInfo!.PropertyType},property value:{instance.Name}");
            }

            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 属性 end **************");
            Console.WriteLine();
        }

        //[DynamicDependency(".ctor()")] //代码剪裁 ok
        //[DynamicDependency(".ctor()", typeof(DynamicDependencyHelper))] //代码剪裁 ok
        [DynamicDependency(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor, typeof(DynamicDependencyHelper))]// 代码剪裁 ok, 其它方式发布时会有警告
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor, _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        //[DynamicDependency(".ctor()", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)] // 代码剪裁 ok
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerNoParameterConstractorMethod() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 无参数构造方法 start **************");
            Console.WriteLine();

            var methodInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                     .GetType(_dynamicDependencyTypeName)
                                     ?.GetConstructor([]);            

            if (methodInfo is not null) {
                Console.WriteLine($"method name:{methodInfo?.Name}({string.Join(", ", methodInfo!.GetParameters().Select(t => $"{t.ParameterType} {t.Name}"))})");

                methodInfo!.Invoke(null);
            }

            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 无参数构造方法 end **************");
            Console.WriteLine();
        }

        //[DynamicDependency("PrintToStringMethodNames``1()")] // 代码剪裁 ok
        [DynamicDependency("PrintToStringMethodNames``1()", typeof(DynamicDependencyHelper))] //代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(DynamicDependencyHelper))]// 代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        //[DynamicDependency("PrintToStringMethodNames``1()", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)] // 代码剪裁 ok
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerGenericMethod() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 无参数泛型方法 start **************");
            Console.WriteLine();

            var methodInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                     .GetType(_dynamicDependencyTypeName)
                                     ?.GetMethod("PrintToStringMethodNames", []);

            if (methodInfo is not null) {

                var paramTypes = string.Join(", ", methodInfo!.GetGenericArguments().Select(t => $"{(t.FullName is null ? t.Name : t.DeclaringType)}"));

                Console.WriteLine($"method name:{methodInfo?.Name}<{paramTypes}>({methodInfo?.GetParameters().Length})");

                var instance = Activator.CreateInstance<DynamicDependencyHelper>();                
                instance.PrintToStringMethodNames<DynamicDependencyHelper>();
            }

            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 无参数泛型方法 end **************");
            Console.WriteLine();
        }


        //[DynamicDependency("PrintToStringMethodNames``1(`0,`1)")]// 代码剪裁 ok
        //[DynamicDependency("PrintToStringMethodNames``1(`0,`1)", typeof(DynamicDependencyHelper))]// 代码剪裁 ok        
        //[DynamicDependency("PrintToStringMethodNames``1(`0,`1)", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]// 代码剪裁 ok
        //[DynamicDependency("PrintToStringMethodNames``1(CodeTrimmerTestConsole.Models.SayInputMessage,System.Boolean)")]// 代码剪裁 ok
        [DynamicDependency("PrintToStringMethodNames``1(CodeTrimmerTestConsole.Models.SayInputMessage,System.Boolean)", typeof(DynamicDependencyHelper))]// 代码剪裁 ok
        //[DynamicDependency("PrintToStringMethodNames``1(CodeTrimmerTestConsole.Models.SayInputMessage,System.Boolean)", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]// 代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(DynamicDependencyHelper))]// 代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerGenericMethodWithParameters() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 多参数泛型方法 start **************");
            Console.WriteLine();

            var methodInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                     .GetType(_dynamicDependencyTypeName)
                                     ?.GetMethod("PrintToStringMethodNames", [typeof(SayInputMessage), typeof(bool)]);

            if (methodInfo is not null) {
                var paramTypes = string.Join(", ", methodInfo!.GetGenericArguments().Select(t => $"{(t.FullName is null ? t.Name : t.DeclaringType)}"));
                Console.WriteLine($"method name:{methodInfo?.Name}<{paramTypes}>({methodInfo?.GetParameters().Length})");

                var instance = Activator.CreateInstance<DynamicDependencyHelper>();                
                var message = new SayInputMessage() { Name = "fang", Language = "cn", Message = "你好呀" };                
                instance.PrintToStringMethodNames<DynamicDependencyHelper>(message, true);
            }

            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 多参数泛型方法 end **************");
            Console.WriteLine();
        }


        //[DynamicDependency("PrintToStringMethodNames``1(``0, `1, `2)")]// 代码剪裁 ok
        //[DynamicDependency("PrintToStringMethodNames``1(``0, `1, `2)", typeof(DynamicDependencyHelper))]// 代码剪裁 ok
        //[DynamicDependency("PrintToStringMethodNames``1(``0, `1, `2)", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]// 代码剪裁 ok
        //[DynamicDependency("PrintToStringMethodNames``1(``0, System.Collections.Generic.List{CodeTrimmerTestConsole.Models.SayInputMessage},System.Boolean)")]// 代码剪裁 ok
        //[DynamicDependency("PrintToStringMethodNames``1(``0, System.Collections.Generic.List{CodeTrimmerTestConsole.Models.SayInputMessage},System.Boolean)", typeof(DynamicDependencyHelper))] //代码剪裁 ok
        //[DynamicDependency("PrintToStringMethodNames``1(``0, System.Collections.Generic.List{CodeTrimmerTestConsole.Models.SayInputMessage},System.Boolean)", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)] // 代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(DynamicDependencyHelper))]// 代码剪裁 ok
        [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok ,其它方式发布时会有警告
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerGenericMethodWithGenericListParameters() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 泛型参数和List参数泛型方法 start **************");
            Console.WriteLine();

            var methodInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                     .GetType(_dynamicDependencyTypeName)
                                     ?.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                                     .FirstOrDefault(t => t.Name == "PrintToStringMethodNames" && t.IsGenericMethod && t.GetParameters().Length == 3 && t.GetGenericArguments().Length == 1);

            if (methodInfo is not null) {
                var paramTypes = string.Join(", ", methodInfo!.GetGenericArguments().Select(t => $"{(t.FullName is null ? t.Name : t.DeclaringType)}"));
                Console.WriteLine($"method name:{methodInfo?.Name}<{paramTypes}>({methodInfo?.GetParameters().Length})");

                var instance = Activator.CreateInstance<DynamicDependencyHelper>();
                var messages = Enumerable.Range(0, 3)
                                         .Select(t => new SayInputMessage() {
                                             Name = $"fang{t}",
                                             Language = "cn",
                                             Message = $"你好呀-{t}"
                                         })
                                         .ToList();

                instance.PrintToStringMethodNames<DynamicDependencyHelper>(instance, messages, true);
            }

            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 泛型参数和List参数泛型方法 end **************");
            Console.WriteLine();
        }

        //[DynamicDependency("PrintToStringMethodNames``2(``0,``1)")]// 代码剪裁 ok
        //[DynamicDependency("PrintToStringMethodNames``2(``0,``1)", typeof(DynamicDependencyHelper))] //代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(DynamicDependencyHelper))]// 代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        [DynamicDependency("PrintToStringMethodNames``2(``0,``1)", _dynamicDependencyTypeName, _dynamicDependencyAssemblyName)] // 代码剪裁 ok
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerGenericMethodWithGenericParameters() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 多泛型参数泛型方法 start **************");
            Console.WriteLine();

            var methodInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                     .GetType(_dynamicDependencyTypeName)
                                     ?.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                                     .FirstOrDefault(t => t.Name == "PrintToStringMethodNames" && t.IsGenericMethod && t.GetGenericArguments().Length == 2 && t.GetParameters().Length == 2);

            if (methodInfo is not null) {
                var paramTypes = string.Join(", ", methodInfo!.GetGenericArguments().Select(t => $"{(t.FullName is null ? t.Name : t.DeclaringType)}"));
                Console.WriteLine($"method name:{methodInfo?.Name}<{paramTypes}>({methodInfo?.GetParameters().Length})");

                var instance = Activator.CreateInstance<DynamicDependencyHelper>();
                var messages = Enumerable.Range(0, 3)
                                         .Select(t => new SayInputMessage() {
                                             Name = $"fang{t}",
                                             Language = "cn",
                                             Message = $"你好呀-{t}"
                                         })
                                         .ToList();

                instance.PrintToStringMethodNames<DynamicDependencyHelper,int>(instance, 2);
            }

            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 多泛型参数泛型方法 end **************");
            Console.WriteLine();
        }


        //[DynamicDependency("SayMessage(CodeTrimmerTestConsole.Models.SayInputMessage)")] //代码剪裁 error有同名方法，需要指定类型       
        [DynamicDependency("SayMessage(CodeTrimmerTestConsole.Models.SayInputMessage)", typeof(DynamicDependencyGeneric<>))] //代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(DynamicDependencyGeneric<>))]// 代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, _dynamicDependencyGenericTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        //[DynamicDependency("SayMessage(CodeTrimmerTestConsole.Models.SayInputMessage)", _dynamicDependencyGenericTypeName, _dynamicDependencyAssemblyName)] // 代码剪裁 ok
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerGerericClassCustomTypeParameterMethod() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 泛型类型的自定义类型参数实例方法 start **************");
            Console.WriteLine();

            try {
                var methodInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                         .GetType(_dynamicDependencyGenericTypeName)
                                         ?.GetMethod("SayMessage", [typeof(SayInputMessage)]);
                                         

                if (methodInfo is not null) {
                    Console.WriteLine($"method name:{methodInfo?.Name}({string.Join(", ", methodInfo!.GetParameters().Select(t => $"{t.ParameterType} {t.Name}"))})");

                    var instance = new DynamicDependencyGeneric<SayInputMessage>();
                    instance.SayMessage(new SayInputMessage() { Name = "fang", Language = "cn", Message = "你好呀" });
                }
            }
            catch (Exception ex) {

                Console.WriteLine(ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 泛型类型的自定义类型参数实例方法 end **************");
            Console.WriteLine();
        }

        //[DynamicDependency("PrintToStringMethodNames``2(``0,``1)")]// 代码剪裁  error有同名方法，需要指定类型
        [DynamicDependency("PrintToStringMethodNames``2(``0,``1)", typeof(DynamicDependencyGeneric<>))] //代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(DynamicDependencyGeneric<>))]// 代码剪裁 ok
        //[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, _dynamicDependencyGenericTypeName, _dynamicDependencyAssemblyName)]//代码剪裁 ok
        //[DynamicDependency("PrintToStringMethodNames``2(``0,``1)", _dynamicDependencyGenericTypeName, _dynamicDependencyAssemblyName)] // 代码剪裁 ok
        [RequiresUnreferencedCode("使用DynamicDependency兼容剪裁反射")]
        public static void TrimmerGenericClassGenericMethodWithGenericParameters() {
            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 泛型类型的多泛型参数泛型方法 start **************");
            Console.WriteLine();

            var methodInfo = Assembly.Load(_dynamicDependencyAssemblyName)
                                     .GetType(_dynamicDependencyGenericTypeName)
                                     ?.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                                     .FirstOrDefault(t => t.Name == "PrintToStringMethodNames" && t.IsGenericMethod && t.GetGenericArguments().Length == 2 && t.GetParameters().Length == 2);            

            if (methodInfo is not null) {
                var paramTypes = string.Join(", ", methodInfo!.GetGenericArguments().Select(t => $"{(t.FullName is null ? t.Name : t.DeclaringType)}"));
                Console.WriteLine($"method name:{methodInfo?.Name}<{paramTypes}>({methodInfo?.GetParameters().Length})");

                var instance = new DynamicDependencyGeneric<DynamicDependencyHelper>();
                var messages = Enumerable.Range(0, 3)
                                         .Select(t => new SayInputMessage() {
                                             Name = $"fang{t}",
                                             Language = "cn",
                                             Message = $"你好呀-{t}"
                                         })
                                         .ToList();

                instance.PrintToStringMethodNames<DynamicDependencyHelper, int>(new DynamicDependencyHelper(), 2);
            }

            Console.WriteLine();
            Console.WriteLine("****************** 动态依赖 - 泛型类型的多泛型参数泛型方法 end **************");
            Console.WriteLine();
        }
    }
}
