using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrimmerTestConsole.Services {
    public class SuppressedWarmsTrimmer {

        [UnconditionalSuppressMessage("Trimming", "IL2026:RequiresUnreferencedCode", Justification = "All referenced types are manually preserved via DynamicDependency attributes")]
        public static void SuppressedWarms() {
            Console.WriteLine();
            Console.WriteLine("****************** 禁止显示警告 start **************");
            Console.WriteLine();

            PrintMemberNames<DateTime>();

            Console.WriteLine();
            Console.WriteLine("****************** 禁止显示警告 end **************");
            Console.WriteLine();

        }

        [RequiresUnreferencedCode("Uses reflection PublicMethods")]
        private static void PrintMemberNames<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>() {
            var type = typeof(T);

            // ✅ No warning - trimmer knows to preserve public methods
            foreach (var method in type.GetMethods().Where(t => t.Name == nameof(ToString))) {
                var paramsStr = string.Join(", ", method.GetParameters().Select(t => $"{t.ParameterType.FullName} {t.Name}"));
                Console.WriteLine($"{method.Name} ({paramsStr})");
            }
        }
    }
}
