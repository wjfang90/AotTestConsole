using CodeTrimmerTestConsole.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrimmerTestConsole.Services {
    public class RequiresUnreferencedCodeCommentUnTrimmer {

        [RequiresUnreferencedCode("使用反射创建，不兼容剪裁")]
        public static void RequiresUnreferencedCodeComment() {
            Console.WriteLine();
            Console.WriteLine("************ 标记不兼容剪裁 start ****************");
            Console.WriteLine();

            LoadPluginByName(typeof(WeatherForecast).FullName!);//可以在当前方法上使用标注DynamicallyAccessedMemberTypes.PublicProperties 和 PublicConstructors

            Console.WriteLine();
            Console.WriteLine("************ 标记不兼容剪裁 end ****************");
            Console.WriteLine();
        }

        [RequiresUnreferencedCode("使用反射创建，不兼容剪裁")]
        public static void RequiresUnreferencedCodeCommentCaller() {
            Console.WriteLine();
            Console.WriteLine("************ 标记不兼容剪裁 - 标注传递 start ****************");
            Console.WriteLine();

            LoadPlugin<WeatherForecast>(); //可以在当前方法上使用标注DynamicallyAccessedMemberTypes.PublicProperties 和 PublicConstructors

            Console.WriteLine();
            Console.WriteLine("************ 标记不兼容剪裁 - 标注传递 end ****************");
            Console.WriteLine();
        }

        [RequiresUnreferencedCode("使用反射创建，不兼容剪裁")]
        private static void LoadPluginByName(string pluginName) {
            var pluginType = Type.GetType(pluginName);
            var plugin = Activator.CreateInstance(pluginType!);//可以在当前方法上使用标注DynamicallyAccessedMemberTypes.PublicConstructors

            Console.WriteLine(plugin != null);
        }

        [RequiresUnreferencedCode("使用反射创建，不兼容剪裁")]
        private static void LoadPlugin<T>() {
            var pluginType = typeof(T).FullName;//可以在当前方法上使用标注DynamicallyAccessedMemberTypes.PublicProperties 和 PublicConstructors
            LoadPluginByName(pluginType!);
        }
    }
}
