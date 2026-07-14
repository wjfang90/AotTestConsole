using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrimmerTestConsole.Services {
    /// <summary>
    /// 动态AccessedMembers 兼容
    /// 当需要反射并且类型在编译时已知时，可以使用 DynamicallyAccessedMembersAttribute 来使您的代码兼容剪裁。
    /// </summary>
    public class DynamicallyAccessedMembersTirmmer {


        public static void DynamicallyAccessedMembersComment() {
            Console.WriteLine();
            Console.WriteLine("************批注动态访问成员兼容剪裁 start ***************");
            Console.WriteLine();

            PrintMemberNames(typeof(int));

            Console.WriteLine();
            Console.WriteLine("************批注动态访问成员兼容剪裁 end ***************");
            Console.WriteLine();
        }

        public static void DynamicallyAccessedMembersCommentCaller() {
            Console.WriteLine();
            Console.WriteLine("************动态访问成员兼容剪裁 - 调用链传递批注 start ***************");
            Console.WriteLine();

            PrintMemberNames<long>();

            Console.WriteLine();
            Console.WriteLine("************动态访问成员兼容剪裁 - 调用链传递批注 end ***************");
            Console.WriteLine();
        }

        private static void PrintMemberNames([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type) {
            // ✅ No warning - trimmer knows to preserve public methods
            foreach (var method in type.GetMethods().Where(t => t.Name == nameof(ToString))) {
                var paramsStr = string.Join(", ", method.GetParameters().Select(t => $"{t.ParameterType.FullName} {t.Name}"));
                Console.WriteLine($"{method.Name} ({paramsStr})");
            }
        }

        private static void PrintMemberNames<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>() {
            var type = typeof(T);
            PrintMemberNames(type);
        }
    }
}
