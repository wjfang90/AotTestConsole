using CodeTrimmerTestConsole.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace CodeTrimmerTestConsole.Services {
    public class SerializeTrimmer {

        [RequiresUnreferencedCode("使用源生成器兼容代码剪裁")]
        [RequiresDynamicCode("使用源生成器兼容代码剪裁")]
        public static void JsonSourceGeneratorDefaultSetting() {

            Console.WriteLine();
            Console.WriteLine("****************默认源生成设置 start *******************");
            Console.WriteLine();

            string jsonString = """
                                {
                                    "Date": "2019-08-01T00:00:00",
                                    "TemperatureCelsius": 25,
                                    "Summary": "温度：Hot"
                                }
                                """;

            Console.WriteLine("JsonTypeInfo<TValue>：");

            var weatherForecast1 = JsonSerializer.Deserialize(jsonString, SourceGeneratorDefaultSerializer.Default.WeatherForecast);
            Console.WriteLine($"date={weatherForecast1?.Date},TemperatureCelsius={weatherForecast1?.TemperatureCelsius},Summary={weatherForecast1?.Summary}");

            var json1 = JsonSerializer.Serialize(weatherForecast1!, SourceGeneratorDefaultSerializer.Default.WeatherForecast);
            Console.WriteLine(json1);


            Console.WriteLine("JsonSerializerContext：");
            var weatherForecast2 = JsonSerializer.Deserialize(jsonString, typeof(WeatherForecast), SourceGeneratorDefaultSerializer.Default) as WeatherForecast;
            Console.WriteLine($"date={weatherForecast2?.Date},TemperatureCelsius={weatherForecast2?.TemperatureCelsius},Summary={weatherForecast2?.Summary}");

            var json2 = JsonSerializer.Serialize(weatherForecast2!, typeof(WeatherForecast), SourceGeneratorDefaultSerializer.Default);
            Console.WriteLine(json2);


            Console.WriteLine("JsonSerializerOptions：");

            var jsonSerializeOptions = new JsonSerializerOptions() {
                TypeInfoResolver = SourceGeneratorDefaultSerializer.Default,
            };
            var weatherForecast3 = JsonSerializer.Deserialize<WeatherForecast>(jsonString, jsonSerializeOptions);
            Console.WriteLine($"date={weatherForecast3?.Date},TemperatureCelsius={weatherForecast3?.TemperatureCelsius},Summary={weatherForecast3?.Summary}");

            var json3 = JsonSerializer.Serialize(weatherForecast3!, jsonSerializeOptions);
            Console.WriteLine(json3);


            Console.WriteLine();
            Console.WriteLine("****************默认源生成设置 end *******************");
        }

        [RequiresUnreferencedCode("使用源生成器兼容代码剪裁")]
        [RequiresDynamicCode("使用源生成器兼容代码剪裁")]
        public static void JsonSourceGeneratorSerializeCn() {
            Console.WriteLine();
            Console.WriteLine("****************源生成设置 - 序列化显示中文 start *******************");
            Console.WriteLine();

            WeatherForecast weatherForecast = new() {
                Date = DateTime.Parse("2019-08-01"),
                TemperatureCelsius = 25,
                Summary = "温度：Hot"
            };

            var jsonSerializeOptions = new JsonSerializerOptions() {
                TypeInfoResolver = SourceGeneratorDefaultSerializer.Default,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping //放宽对 HTML/特殊字符的转义，可能在将 JSON 文本直接嵌入HTML时带来 XSS 风险
            };

            var json1 = JsonSerializer.Serialize(weatherForecast!, jsonSerializeOptions);

            Console.WriteLine($"JsonSerializerOptions：{json1}");

            var weatherForecast1 = JsonSerializer.Deserialize<WeatherForecast>(json1!, jsonSerializeOptions);
            Console.WriteLine($"date={weatherForecast1?.Date},TemperatureCelsius={weatherForecast1?.TemperatureCelsius},Summary={weatherForecast1?.Summary}");

            Console.WriteLine();

            var writerOption = new JsonWriterOptions() {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.CjkUnifiedIdeographs, UnicodeRanges.HalfwidthandFullwidthForms)//显示中文，只显示特定的unicode区段
            };

            using var stream = new MemoryStream();
            using Utf8JsonWriter writer = new(stream, writerOption);
            JsonSerializer.Serialize(writer, weatherForecast, SourceGeneratorDefaultSerializer.Default.WeatherForecast);
            writer.Flush();

            var json2 = Encoding.UTF8.GetString(stream.ToArray());

            Console.WriteLine($"Utf8JsonWriter - JsonWriterOptions - {json2}");

            Console.WriteLine();
            Console.WriteLine("****************源生成设置 - 序列化显示中文 end *******************");
        }

        public static void JsonSourceGeneratorSerializeMode() {
            Console.WriteLine();
            Console.WriteLine("****************源生成指定模式 - 序列化模式 start *******************");
            Console.WriteLine();

            WeatherForecast weatherForecast = new() {
                Date = DateTime.Parse("2019-08-01"),
                TemperatureCelsius = 25,
                Summary = "温度：Hot"
            };

            var orderInfo = new OrderInfo() {
                Id = 1,
                OrderName = "话费充值",
                Amount = 30,
                CreateTime = DateTime.Now
            };

            var weatherForecastJson1 = JsonSerializer.Serialize(weatherForecast, SourceGeneratorModeSerializeOnlyContext.Default.WeatherForecast);
            Console.WriteLine($"完整上下文- {weatherForecastJson1}");

            var orderJson1 = JsonSerializer.Serialize(orderInfo, typeof(OrderInfo), SourceGeneratorModeSerializeOnlyContext.Default);
            Console.WriteLine($"完整上下文- {orderJson1}");


            var weatherForecastJson2 = JsonSerializer.Serialize(weatherForecast, SourceGeneratorModeSerializeWeatherForecaseOnlyContext.Default.WeatherForecast);
            Console.WriteLine($"单个类型 - {weatherForecastJson2}");

            Console.WriteLine();
            Console.WriteLine("****************源生成指定模式 - 序列化模式 end *******************");
        }

        public static void JsonSourceGeneratorMetadataMode() {
            Console.WriteLine();
            Console.WriteLine("****************源生成指定模式 - 元数据模式 start *******************");
            Console.WriteLine();

            WeatherForecast weatherForecast = new() {
                Date = DateTime.Parse("2019-08-01"),
                TemperatureCelsius = 25,
                Summary = "温度：Hot"
            };

            var orderInfo = new OrderInfo() {
                Id = 1,
                OrderName = "话费充值",
                Amount = 30,
                CreateTime = DateTime.Now
            };

            var weatherForecastJson1 = JsonSerializer.Serialize(weatherForecast, SourceGeneratorModeMetadataOnlyContext.Default.WeatherForecast);
            Console.WriteLine($"完整上下文- {weatherForecastJson1}");

            var orderJson1 = JsonSerializer.Serialize(orderInfo, typeof(OrderInfo), SourceGeneratorModeMetadataOnlyContext.Default);
            Console.WriteLine($"完整上下文- {orderJson1}");

            var weatherForecastJson2 = JsonSerializer.Serialize(weatherForecast, SourceGeneratorModeMetadataWeatherForecastOnlyContext.Default.WeatherForecast);
            Console.WriteLine($"单个类型 - {weatherForecastJson2}");


            Console.WriteLine();
            Console.WriteLine("****************源生成指定模式 - 元数据模式 end *******************");
        }

        [RequiresUnreferencedCode("使用源生成器兼容代码剪裁")]
        [RequiresDynamicCode("使用源生成器兼容代码剪裁")]
        public static void JsonSourceGeneratorSerializeResolverCombine() {
            Console.WriteLine();
            Console.WriteLine("****************源生成合并 start *******************");
            Console.WriteLine();

            var config = new ConfigSettings() {
                AesSettings = new AesSettings() {
                    Key = "test",
                    Iv = "test",
                    Mode = AesMode.CBC,
                    Padding = AesPadding.Pkcs7,
                    OutPut = AesOutput.Base64,
                    Encoding = AesEncoding.UTF8
                }
            };

            WeatherForecast weatherForecast = new() {
                Date = DateTime.Parse("2019-08-01"),
                TemperatureCelsius = 25,
                Summary = "温度：Hot"
            };

            var serializeOptions1 = new JsonSerializerOptions() {
                TypeInfoResolver = JsonTypeInfoResolver.Combine(SourceGeneratorResolverCombineWeatherForecastOnlyContext.Default, SourceGeneratorResolverCombineGlobalContext.Default)//context上下文的顺序很重要
            };

            var serializeOptions2 = new JsonSerializerOptions();
            serializeOptions2.TypeInfoResolverChain.Add(SourceGeneratorResolverCombineGlobalContext.Default);
            serializeOptions2.TypeInfoResolverChain.Insert(0, SourceGeneratorResolverCombineWeatherForecastOnlyContext.Default);
            //serializeOptions2.TypeInfoResolverChain.Add(new DefaultJsonTypeInfoResolver());// 作为 fallback，最后放，默认使用反射机制，会影响剪裁和Native AOT


            var json1 = JsonSerializer.Serialize(config, serializeOptions1);

            Console.WriteLine(json1);
            Console.WriteLine();

            var json2 = JsonSerializer.Serialize(weatherForecast, serializeOptions2);
            Console.WriteLine(json2);


            Console.WriteLine();
            Console.WriteLine("****************源生成合并 end *******************");
            Console.WriteLine();
        }

        public static void JsonSourceGeneratorSerializeSingleEnumString() {

            Console.WriteLine();
            Console.WriteLine("****************源生成枚举字段序列化为字符串 - 单个枚举类型 start *******************");
            Console.WriteLine();


            WeatherForecastSingleEnum weatherForecast = new() {
                Date = DateTime.Parse("2019-08-01"),
                TemperatureCelsius = 25,
                Summary = "温度：Hot",
                Precipitation = PrecipitationSingle.Snow
            };

            var json1 = JsonSerializer.Serialize(weatherForecast, SourceGeneratorSerializeSingleEnumToStringContext.Default.WeatherForecastSingleEnum);
            Console.WriteLine(json1);

            Console.WriteLine();
            Console.WriteLine("****************源生成枚举字段序列化为字符串 - 单个枚举类型 end *******************");
            Console.WriteLine();
        }

        public static void JsonSourceGeneratorSerializeBatchEnumString() {

            Console.WriteLine();
            Console.WriteLine("****************源生成枚举字段序列化为字符串 - 多个枚举类型 start *******************");
            Console.WriteLine();


            WeatherForecastMultiEnum weatherForecast = new() {
                Date = DateTime.Parse("2019-08-01"),
                TemperatureCelsius = -25,
                Summary = "温度：Cold",
                Precipitation = PrecipitationMulti.Snow,
                TemperatureSummary = TemperatureSummary.Cold
            };

            var json1 = JsonSerializer.Serialize(weatherForecast, SourceGeneratorSerializeBatchEnumToStringContext.Default.WeatherForecastMultiEnum);
            Console.WriteLine(json1);

            Console.WriteLine();
            Console.WriteLine("****************源生成枚举字段序列化为字符串 - 多个枚举类型 end *******************");
            Console.WriteLine();
        }

        public static void JsonSourceGeneratorConfigurationBinder() {
            Console.WriteLine();
            Console.WriteLine("****************源生成配置绑定 start *******************");
            Console.WriteLine();

            var aesSettings = new ConfigurationBuilder()
                                    .SetBasePath(Directory.GetCurrentDirectory())
                                    .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"))
                                    .Build()
                                    .GetSection("Aes")
                                    .Get<AesSettings>();//源生成配置绑定，在项目文件中添加配置项<EnableConfigurationBindingGenerator>true</EnableConfigurationBindingGenerator>

            Console.WriteLine($"aes config: key={aesSettings?.Key},IV={aesSettings?.Iv},mode={aesSettings?.Mode},padding={aesSettings?.Padding},encoding={aesSettings?.Encoding},output={aesSettings?.OutPut}");

            Console.WriteLine();
            Console.WriteLine("****************源生成配置绑定 end *******************");
            Console.WriteLine();
        }
    }

    /// <summary>
    /// 默认源生成设置
    /// </summary>
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(WeatherForecast))]
    public partial class SourceGeneratorDefaultSerializer : JsonSerializerContext { }

    /// <summary>
    /// 序列化（快速路径）模式 - 完整上下文
    /// </summary>
    [JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Serialization)]
    [JsonSerializable(typeof(WeatherForecast))]
    [JsonSerializable(typeof(OrderInfo))]
    public partial class SourceGeneratorModeSerializeOnlyContext : JsonSerializerContext { }

    /// <summary>
    /// 序列化（快速路径）模式 - 单个类型
    /// </summary>
    [JsonSerializable(typeof(WeatherForecast), GenerationMode = JsonSourceGenerationMode.Serialization)]
    public partial class SourceGeneratorModeSerializeWeatherForecaseOnlyContext : JsonSerializerContext { }

    /// <summary>
    /// 元数据模式 - 完整上下文
    /// </summary>
    [JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
    [JsonSerializable(typeof(WeatherForecast))]
    [JsonSerializable(typeof(OrderInfo))]
    public partial class SourceGeneratorModeMetadataOnlyContext : JsonSerializerContext { }

    /// <summary>
    /// 元数据模式 - 单个类型
    /// </summary>
    [JsonSerializable(typeof(WeatherForecast), GenerationMode = JsonSourceGenerationMode.Metadata)]
    public partial class SourceGeneratorModeMetadataWeatherForecastOnlyContext : JsonSerializerContext { }

    /// <summary>
    /// 源生成合并 - 全局上下文
    /// </summary>
    [JsonSourceGenerationOptions]
    [JsonSerializable(typeof(ConfigSettings))]
    public partial class SourceGeneratorResolverCombineGlobalContext : JsonSerializerContext { }

    /// <summary>
    /// 源生成合并 - 单个类型
    /// </summary>
    [JsonSerializable(typeof(WeatherForecast))]
    public partial class SourceGeneratorResolverCombineWeatherForecastOnlyContext : JsonSerializerContext { }

    /// <summary>
    /// 源生成 - 单个枚举类型字段转换为字符串
    /// </summary>
    [JsonSerializable(typeof(WeatherForecastSingleEnum))]
    public partial class SourceGeneratorSerializeSingleEnumToStringContext : JsonSerializerContext { }

    /// <summary>
    /// 源生成 - 批量枚举类型字段转换为字符串
    /// </summary>
    [JsonSourceGenerationOptions(UseStringEnumConverter = true)]
    [JsonSerializable(typeof(WeatherForecastMultiEnum))]
    public partial class SourceGeneratorSerializeBatchEnumToStringContext : JsonSerializerContext { }
}
