using CodeTrimmerTestConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrimmerTestConsole.Services {

    /// <summary>
    /// 编译泛型替换运行时类型
    /// </summary>
    public class CompileGenericTypeTrimmer {


        /// <summary>
        /// 运行时类型创建实例，剪裁不能用
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        //public static object CreateInstanceByRuntime(Type type) {

        //    return Activator.CreateInstance(type);
        //}

        /// <summary>
        /// 编译泛型创建实例
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="instance"></param>
        /// <returns></returns>
        public static T CreateIntance<T>() where T: new()   {
            return new T();
        }

        public static void CreateInstanceTest() {

            Console.WriteLine();
            Console.WriteLine("****************编译泛型类型替换运行时类型 start *******************");
            Console.WriteLine();

            var weatherForecast = CreateIntance<WeatherForecast>();
            weatherForecast.Date = DateTime.Now;
            weatherForecast.Summary = "温度：hot";
            weatherForecast.TemperatureCelsius = 33;

            Console.WriteLine($"{weatherForecast != null}");
            Console.WriteLine($"summary = {weatherForecast?.Summary}");

            Console.WriteLine();
            Console.WriteLine("****************编译泛型类型替换运行时类型 end *******************");
            Console.WriteLine();
        }
    }


}
