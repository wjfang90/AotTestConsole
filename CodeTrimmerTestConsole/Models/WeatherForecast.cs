using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CodeTrimmerTestConsole.Models {
    public class WeatherForecast {
        public DateTime Date { get; set; }
        public int TemperatureCelsius { get; set; }
        public string? Summary { get; set; }
    }

    public class OrderInfo {
        public int Id { get; set; }
        public string? OrderName { get; set; }

        public DateTime CreateTime { get; set; }

        public decimal Amount { get; set; }
    }


    public class WeatherForecastSingleEnum : WeatherForecast {
        public PrecipitationSingle Precipitation { get; set; }
    }

    public class WeatherForecastMultiEnum : WeatherForecast {
        public PrecipitationMulti Precipitation { get; set; }
        public TemperatureSummary TemperatureSummary { get; set; }
    }

    /// <summary>
    /// 使用 JsonStringEnumConverter<TEnum> 特性，通过 JsonConverterAttribute 转换器对枚举类型进行批注：
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PrecipitationSingle>))]
    public enum PrecipitationSingle {
        Drizzle, Rain, Sleet, Hail, Snow
    }

    public enum PrecipitationMulti {
        Drizzle, Rain, Sleet, Hail, Snow
    }

    public enum TemperatureSummary {
        Cold, Comfortable, Warm, Hot
    }
}
