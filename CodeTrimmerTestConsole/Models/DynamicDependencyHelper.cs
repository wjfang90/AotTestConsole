using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CodeTrimmerTestConsole.Models {
    public class DynamicDependencyHelper {

        public string Name => "helper by fang";


        public DynamicDependencyHelper() {
            Console.WriteLine($"构造函数DynamicDepedencyHelper()");
        }


        public static void SayHello() {
            Console.WriteLine($"hello fang");
        }      

        public void SayMessage(string name, string message) {
            Console.WriteLine($"{name} said {message}");
        }

        public void SayMessage(SayInputMessage inputMessage) {

            switch (inputMessage.Language) {
                case "cn":
                default:
                    Console.WriteLine($"{inputMessage.Name} 说 {inputMessage.Message}");
                    break;
                case "en":
                    Console.WriteLine($"{inputMessage.Name} say {inputMessage.Message}");
                    break;
            }
        }

        public void SayMessage(List<SayInputMessage> inputMessages) {

            foreach (var message in inputMessages) {
                SayMessage(message);
            }
        }

        public void PrintToStringMethodNames<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>() {
            var type = typeof(T);
            
            Console.WriteLine($"T:{type.Name}");
            foreach (var method in type.GetMethods().Where(t => t.Name == nameof(ToString))) {
                var paramsStr = string.Join(", ", method.GetParameters().Select(t => $"{t.ParameterType.FullName} {t.Name}"));
                Console.WriteLine($"{method.Name} ({paramsStr})");
            }
        }

        public void PrintToStringMethodNames<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(SayInputMessage inputMessage, bool printLanguage) {

            if (printLanguage)
                SayMessage(inputMessage);
            else
                Console.WriteLine($"{inputMessage?.Name} - {inputMessage?.Message}");

            Console.WriteLine();

            Console.WriteLine($"T:{typeof(T).Name}");
            foreach (var method in typeof(T).GetMethods().Where(t => t.Name == nameof(ToString))) {
                var paramsStr = string.Join(", ", method.GetParameters().Select(t => $"{t.ParameterType.FullName} {t.Name}"));
                Console.WriteLine($"{method.Name} ({paramsStr})");
            }
        }

        public void PrintToStringMethodNames<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(T obj, List<SayInputMessage> inputMessages, bool printLanguage) {

            if (printLanguage)
                foreach (var message in inputMessages) {
                    SayMessage(message);            
                }
            else
                foreach (var message in inputMessages) {
                    Console.WriteLine($"{message?.Name} - {message?.Message}");
                }

            Console.WriteLine();

            Console.WriteLine($"T:{typeof(T).Name}");
            foreach (var method in typeof(T).GetMethods().Where(t => t.Name == nameof(ToString))) {
                var paramsStr = string.Join(", ", method.GetParameters().Select(t => $"{t.ParameterType.FullName} {t.Name}"));
                Console.WriteLine($"{method.Name} ({paramsStr})");
            }
        }

        public void PrintToStringMethodNames<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T1, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T2>(T1 obj1, T2 obj2) {

            Console.WriteLine($"T1:{typeof(T1).Name}");
            foreach (var method in typeof(T1).GetMethods().Where(t => t.Name == nameof(ToString))) {
                var paramsStr = string.Join(", ", method.GetParameters().Select(t => $"{t.ParameterType.FullName} {t.Name}"));
                Console.WriteLine($"{method.Name} ({paramsStr})");
            }

            Console.WriteLine();
            Console.WriteLine($"T2:{typeof(T2).Name}");
            foreach (var method in typeof(T2).GetMethods().Where(t => t.Name == nameof(ToString))) {
                var paramsStr = string.Join(", ", method.GetParameters().Select(t => $"{t.ParameterType.FullName} {t.Name}"));
                Console.WriteLine($"{method.Name} ({paramsStr})");
            }
        }

        public string ToString(string name) {

            return $"{Name} *** {name}";
        }
    }


    public class DynamicDependencyGeneric<T> {       

        public void SayMessage(SayInputMessage inputMessage) {

            switch (inputMessage.Language) {
                case "cn":
                default:
                    Console.WriteLine($"{inputMessage.Name} 说 {inputMessage.Message}");
                    break;
                case "en":
                    Console.WriteLine($"{inputMessage.Name} say {inputMessage.Message}");
                    break;
            }
        }

        public void PrintToStringMethodNames<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T1, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T2>(T1 obj1, T2 obj2) {

            Console.WriteLine($"T1:{typeof(T1).Name}");
            foreach (var method in typeof(T1).GetMethods().Where(t => t.Name == nameof(ToString))) {
                var paramsStr = string.Join(", ", method.GetParameters().Select(t => $"{t.ParameterType.FullName} {t.Name}"));
                Console.WriteLine($"{method.Name} ({paramsStr})");
            }

            Console.WriteLine();
            Console.WriteLine($"T2:{typeof(T2).Name}");
            foreach (var method in typeof(T2).GetMethods().Where(t => t.Name == nameof(ToString))) {
                var paramsStr = string.Join(", ", method.GetParameters().Select(t => $"{t.ParameterType.FullName} {t.Name}"));
                Console.WriteLine($"{method.Name} ({paramsStr})");
            }
        }
    }

    public class SayInputMessage {
        public string? Name { get; set; }
        public string? Language { get; set; }
        public string? Message { get; set; }
    }
}
