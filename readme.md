
# 本机部署 Native AOT

## 1 精简自包含应用部署 - 代码剪裁

- 剪裁器使用静态分析 - 它只能了解编译时可见的代码路径。
- 反射中断静态分析 - 剪裁器无法预见反射在运行时的访问内容。
- `DynamicallyAccessedMembers` 定义协议 - 它指示修剪器需要保留哪些内容。
- 需求反向流动 - 从反射使用情况回到Type值的源头。
- `RequiresUnreferencedCode` 用于记录不兼容性 - 当无法进行代码分析时使用它。
- 属性不仅仅是提示 - 剪裁器会强制实施协定，并在无法满足它们时生成警告。

注意：

- `NET 6` 及更高版本完全支持剪裁。 剪裁在 `.NET Core 3.1` 和 `.NET 5` 中是一项实验性功能。
- 剪裁只能用于独立发布的应用程序。

### 1.1 启用部署剪裁

#### 1.1.1 修改项目文件方式

1. 在项目文件中添加配置

    ```xml
    <PropertyGroup>
        <PublishTrimmed>true</PublishTrimmed>
    </PropertyGroup>
    ```

2. 使用`dotnet publish`命令或visual studio发布项目

#### 1.1.2 使用Visual Studio发布方式

在要剪裁部署的项目上【右键】-->【属性】-->【生成】-->【发布】-->勾选【已剪裁发布】-->【保存】-->【发布】

#### 1.1.3 使用CLI命令方式

在项目文件中没有配置`<PublishTrimmed>true</PublishTrimmed>`时，也可以在命令行中使用以下命令启用部署剪裁：

```shell
dotnet publish -r win-x64 -p:PublishTrimmed=true
```

### 1.2 修复剪裁警告

1. 消除反射 - 如果可能，这始终是最佳选择。
2. 使用动态访问成员 - 如果已知类型，请使代码适应剪裁兼容。
3. 使用 `RequiresUnreferencedCode` -  如果确实为动态代码，请记录其不兼容性。
4. 将警告禁止为最后手段 -  仅当确定代码安全时。

#### 1.2.1 消除反射

##### 1.2.1.1 使用编译时泛型

```c#
// ❌ Before: Uses reflection
void CreateAndProcess(Type type)
{
    var instance = Activator.CreateInstance(type);    
}

// ✅ After: Uses generics
void CreateAndProcess<T>() where T : new()
{
    var instance = new T();    
}
```

##### 1.2.1.2 使用源生成器

###### 1.2.1.2.1 序列化

`NET 8使用`以上版本可以使用`System.Text.Json`代替`Newtonsoft.Json`

1. 默认源生成设置

    1. 创建一个从 `JsonSerializerContext` 派生的部分类。

    2. 通过将 `JsonSerializableAttribute` 应用于上下文派生类来指定要序列化或反序列化的类型。

    3. 调用 `JsonSerializer` 方法，该方法可以：

        - 采用 `JsonTypeInfo<T>` 实例，或

        - 采用 `JsonSerializerContext` 实例，或

        - 获取一个 `JsonSerializerOptions` 实例，并已将其 `JsonSerializerOptions.TypeInfoResolver` 属性设置为上下文类型的 `Default` 属性。

    ```c#

    using System.Text.Json;
    using System.Text.Json.Serialization;

    namespace BothModesNoOptions {
        public class WeatherForecast {
            public DateTime Date { get; set; }
            public int TemperatureCelsius { get; set; }
            public string? Summary { get; set; }
        }

        [JsonSourceGenerationOptions(WriteIndented = true)]
        [JsonSerializable(typeof(WeatherForecast))]
        internal partial class SourceGenerationContext : JsonSerializerContext { }

        public class Program {
            public static void Main() {
                string jsonString = """
                    {
                        "Date": "2019-08-01T00:00:00",
                        "TemperatureCelsius": 25,
                        "Summary": "Hot"
                    }
                    """;
                WeatherForecast? weatherForecast;

                weatherForecast = JsonSerializer.Deserialize(jsonString, SourceGenerationContext.Default.WeatherForecast);
                Console.WriteLine($"Date={weatherForecast?.Date}");
                // output:
                //Date=8/1/2019 12:00:00 AM

                weatherForecast = JsonSerializer.Deserialize(jsonString, typeof(WeatherForecast), SourceGenerationContext.Default) as WeatherForecast;
                Console.WriteLine($"Date={weatherForecast?.Date}");
                // output:
                //Date=8/1/2019 12:00:00 AM

                var sourceGenOptions = new JsonSerializerOptions {
                    TypeInfoResolver = SourceGenerationContext.Default
                };
                weatherForecast = JsonSerializer.Deserialize<WeatherForecast>(jsonString, sourceGenOptions);
                Console.WriteLine($"Date={weatherForecast?.Date}");
                // output:
                //Date=8/1/2019 12:00:00 AM

                jsonString = JsonSerializer.Serialize(weatherForecast!, SourceGenerationContext.Default.WeatherForecast);
                Console.WriteLine(jsonString);
                // output:
                //{"Date":"2019-08-01T00:00:00","TemperatureCelsius":25,"Summary":"Hot"}

                jsonString = JsonSerializer.Serialize(weatherForecast, typeof(WeatherForecast), SourceGenerationContext.Default);
                Console.WriteLine(jsonString);
                // output:
                //{"Date":"2019-08-01T00:00:00","TemperatureCelsius":25,"Summary":"Hot"}

                sourceGenOptions = new JsonSerializerOptions
                {
                    TypeInfoResolver = SourceGenerationContext.Default
                };

                jsonString = JsonSerializer.Serialize<WeatherForecast>(weatherForecast,sourceGenOptions);
                Console.WriteLine(jsonString);
                // output:
                //{"Date":"2019-08-01T00:00:00","TemperatureCelsius":25,"Summary":"Hot"}
            }
        }
    }
    ```

    声明为 `object` 的成员时，属性显式指定 `[JsonSerializable]` 成员的类型，其它类型成员不需要显示声明。

    ```c#
    public class WeatherForecast {
        public object? Data { get; set; }
        public List<object>? DataList { get; set; }
    }

    [JsonSerializable(typeof(WeatherForecast))]
    [JsonSerializable(typeof(bool))]
    [JsonSerializable(typeof(int))]
    public partial class WeatherForecastContext : JsonSerializerContext {}

    //可能具有 boolean 和 int 对象
    WeatherForecast wf = new() { Data = true, DataList = [true, 1] };
    ```

    ---

2. 指定源生成模式

    可以为包含多个类型的整个上下文指定基于元数据的模式或序列化优化模式。 也可以为单个类型指定模式。 如果同时执行这两项操作，则类型的模式规范将优先。

    对于完整上下文，请使用 `JsonSourceGenerationOptionsAttribute.GenerationMode` 属性。
    对于单个类型，请使用 `JsonSerializableAttribute.GenerationMode` 属性。

    ---

    - 序列化优化（快速路径）模式

        ```c#
        using System.Text.Json;
        using System.Text.Json.Serialization;

        namespace SerializeOnlyNoOptions {
            public class WeatherForecast {
                public DateTime Date { get; set; }
                public int TemperatureCelsius { get; set; }
                public string? Summary { get; set; }
            }

            public class WeatherForecast2: WeatherForecast {
                public float TemperatureFahrenheit { get; set; }
            }

            //对于完整上下文
            [JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Serialization)]
            [JsonSerializable(typeof(WeatherForecast))]
            [JsonSerializable(typeof(WeatherForecast2))]
            internal partial class SerializeOnlyContext : JsonSerializerContext { }
            //对于单个类型
            [JsonSerializable(typeof(WeatherForecast), GenerationMode = JsonSourceGenerationMode.Serialization)]
            internal partial class SerializeOnlyWeatherForecastOnlyContext : JsonSerializerContext { }

            public class Program {
                public static void Main() {
                    string jsonString;
                    WeatherForecast weatherForecast = new() { 
                            Date = DateTime.Parse("2019-08-01"), 
                            TemperatureCelsius = 25, 
                            Summary = "Hot" 
                        };

                    // Use context that selects Serialization mode only for WeatherForecast.
                    jsonString = JsonSerializer.Serialize(weatherForecast, SerializeOnlyWeatherForecastOnlyContext.Default.WeatherForecast);
                    Console.WriteLine(jsonString);
                    // output:
                    //{"Date":"2019-08-01T00:00:00","TemperatureCelsius":25,"Summary":"Hot"}

                    // Use a context that selects Serialization mode.
                    jsonString = JsonSerializer.Serialize(weatherForecast, SerializeOnlyContext.Default.WeatherForecast);
                    Console.WriteLine(jsonString);
                    // output:
                    //{"Date":"2019-08-01T00:00:00","TemperatureCelsius":25,"Summary":"Hot"}
                }
            }
        }
        ```

    ---

    - 元数据模式

    ```c#
    using System.Text.Json;
    using System.Text.Json.Serialization;

    namespace MetadataOnlyNoOptions {
        public class WeatherForecast {
            public DateTime Date { get; set; }
            public int TemperatureCelsius { get; set; }
            public string? Summary { get; set; }
        }

        public class WeatherForecast2: WeatherForecast {
            public float TemperatureFahrenheit { get; set; }
        }
        
        //对于完整上下文
        [JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
        [JsonSerializable(typeof(WeatherForecast))]
        [JsonSerializable(typeof(WeatherForecast2))]
        internal partial class MetadataOnlyContext : JsonSerializerContext { }

        //对于单个类型
        [JsonSerializable(typeof(WeatherForecast), GenerationMode = JsonSourceGenerationMode.Metadata)]
        internal partial class MetadataOnlyWeatherForecastOnlyContext : JsonSerializerContext {}

        public class Program {
            public static void Main() {
                string jsonString = """
                    {
                    "Date": "2019-08-01T00:00:00",
                    "TemperatureCelsius": 25,
                    "Summary": "Hot"
                    }
                    """;
                WeatherForecast? weatherForecast;

                // Deserialize with context that selects metadata mode only for WeatherForecast only.
                weatherForecast = JsonSerializer.Deserialize<WeatherForecast>(
                    jsonString, MetadataOnlyWeatherForecastOnlyContext.Default.WeatherForecast);
                Console.WriteLine($"Date={weatherForecast?.Date}");
                // output:
                //Date=8/1/2019 12:00:00 AM

                // Serialize with context that selects metadata mode only for WeatherForecast only.
                jsonString = JsonSerializer.Serialize(
                    weatherForecast,
                    MetadataOnlyWeatherForecastOnlyContext.Default.WeatherForecast);
                Console.WriteLine(jsonString);
                // output:
                //{"Date":"2019-08-01T00:00:00","TemperatureCelsius":25,"Summary":"Hot"}

                // Deserialize with context that selects metadata mode only.
                weatherForecast = JsonSerializer.Deserialize<WeatherForecast>(
                    jsonString, MetadataOnlyContext.Default.WeatherForecast);
                Console.WriteLine($"Date={weatherForecast?.Date}");
                // output:
                //Date=8/1/2019 12:00:00 AM

                // Serialize with context that selects metadata mode only.
                jsonString = JsonSerializer.Serialize(
                    weatherForecast, MetadataOnlyContext.Default.WeatherForecast);
                Console.WriteLine(jsonString);
                // output:
                //{"Date":"2019-08-01T00:00:00","TemperatureCelsius":25,"Summary":"Hot"}
            }
        }
    }
    ```

    ---

3. 指定选项

    在 `.NET 8` 及更高版本中，大多数可以使用 `JsonSerializerOptions` 设置的选项也可以使用 `JsonSourceGenerationOptionsAttribute` 特性设置。 通过特性设置选项的优点是，配置在编译时指定，这可确保在设置所有相关选项的情况下预配置生成的 `MyContext.Default` 属性

    ```c#
    using System.Text.Json;
    using System.Text.Json.Serialization;

    namespace SerializeOnlyWithOptions {
        public class WeatherForecast {
            public DateTime Date { get; set; }
            public int TemperatureCelsius { get; set; }
            public string? Summary { get; set; }
        }

        [JsonSourceGenerationOptions(
            WriteIndented = true,
            PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
            GenerationMode = JsonSourceGenerationMode.Serialization)]
        [JsonSerializable(typeof(WeatherForecast))]
        internal partial class SerializationModeOptionsContext : JsonSerializerContext {}

        public class Program {
            public static void Main() {
                string jsonString;
                WeatherForecast weatherForecast = new() { 
                    Date = DateTime.Parse("2019-08-01"),
                    TemperatureCelsius = 25,
                    Summary = "Hot" 
                };

                // Serialize using TypeInfo<TValue> provided by the context
                // and options specified by [JsonSourceGenerationOptions].
                jsonString = JsonSerializer.Serialize(
                    weatherForecast, SerializationModeOptionsContext.Default.WeatherForecast);
                Console.WriteLine(jsonString);
                // output:
                //{
                //  "date": "2019-08-01T00:00:00",
                //  "temperatureCelsius": 0,
                //  "summary": "Hot"
                //}

                // Serialize using Default context
                // and options specified by [JsonSourceGenerationOptions].
                jsonString = JsonSerializer.Serialize(
                    weatherForecast, typeof(WeatherForecast), SerializationModeOptionsContext.Default);
                Console.WriteLine(jsonString);
                // output:
                //{
                //  "date": "2019-08-01T00:00:00",
                //  "temperatureCelsius": 0,
                //  "summary": "Hot"
                //}
            }
        }
    }
    ```

    ---

4. 合并源生成器

    可以在单个 `JsonSerializerOptions` 实例内合并来自多个源生成的上下文中的协定。 使用`JsonSerializerOptions.TypeInfoResolver`属性来链接通过`JsonTypeInfoResolver.Combine(IJsonTypeInfoResolver[])`方法组合的多个上下文

    ```c#
    var options = new JsonSerializerOptions {
        TypeInfoResolver = JsonTypeInfoResolver.Combine(ContextA.Default, ContextB.Default, ContextC.Default),
    };
    ```

    从 `.NET 8` 开始，如果以后想要前置或追加另一个上下文，可以使用该 `JsonSerializerOptions.TypeInfoResolverChain` 属性执行此操作。 链的排序非常重要：`JsonSerializerOptions` 按其指定顺序查询每个解析程序，并返回非 null 的第一个结果。

    ```c#
    var options = new JsonSerializerOptions();
    options.TypeInfoResolverChain.Add(ContextD.Default); // Append to the end of the list.
    options.TypeInfoResolverChain.Insert(0, ContextE.Default); // Insert at the beginning of the list.
    ```

    ---

5. 将枚举字段序列化为字符串

    默认情况下，枚举会序列化为数字。 若要在使用源生成时将特定枚举的字段序列化为字符串，请使用 `JsonStringEnumConverter<TEnum>` 转换器对其进行批注。

    ```c#
    public class WeatherForecastWithPrecipEnum {
        public DateTimeOffset Date { get; set; }
        public int TemperatureCelsius { get; set; }
        public Precipitation? Precipitation { get; set; }
    }

    //使用 JsonStringEnumConverter<TEnum> 特性，通过 JsonConverterAttribute 转换器对枚举类型进行批注：
    [JsonConverter(typeof(JsonStringEnumConverter<Precipitation>))]
    public enum Precipitation {
        Drizzle, Rain, Sleet, Hail, Snow
    }

    //创建 JsonSerializerContext 类，并使用 JsonSerializableAttribute 属性对其进行注释：
    [JsonSerializable(typeof(WeatherForecastWithPrecipEnum))]
    public partial class Context1 : JsonSerializerContext { }

    //序列化枚举名称，而不是数值
    var weatherForecast = new WeatherForecastWithPrecipEnum {
        Date = DateTime.Parse("2019-08-01"),
        TemperatureCelsius = 25,
        Precipitation = Precipitation.Sleet
    };

    var options = new JsonSerializerOptions {
        WriteIndented = true,
        TypeInfoResolver = Context1.Default,
    };
    string? jsonString = JsonSerializer.Serialize(weatherForecast, options);

    // output:
    /*
    {
    "Date": "2019-08-01T00:00:00-07:00",
    "TemperatureCelsius": 25,
    "Precipitation": "Sleet"
    }
    */
    ```

    不需要使用 `JsonStringEnumConverter<TEnum>` 类型，而可以使用 `JsonSourceGenerationOptionsAttribute`将枚举序列化为字符串

    ```c#
    public class WeatherForecast2WithPrecipEnum {
        public DateTimeOffset Date { get; set; }
        public int TemperatureCelsius { get; set; }
        public Precipitation2? Precipitation { get; set; }
    }

    public enum Precipitation2 {
        Drizzle, Rain, Sleet, Hail, Snow
    }

    //创建 JsonSerializerContext 类，并使用 JsonSerializableAttribute 和 JsonSourceGenerationOptionsAttribute 特性对其进行注释
    [JsonSourceGenerationOptions(UseStringEnumConverter = true)]
    [JsonSerializable(typeof(WeatherForecast2WithPrecipEnum))]
    public partial class Context2 : JsonSerializerContext { }

    //序列化枚举名称，而不是数值
    var weatherForecast = new WeatherForecastWithPrecipEnum {
        Date = DateTime.Parse("2019-08-01"),
        TemperatureCelsius = 25,
        Precipitation = Precipitation.Sleet
    };

    var options = new JsonSerializerOptions {
        WriteIndented = true,
        TypeInfoResolver = Context2.Default,
    };
    string? jsonString = JsonSerializer.Serialize(weatherForecast, options);

    // output:
    /*
    {
    "Date": "2019-08-01T00:00:00-07:00",
    "TemperatureCelsius": 25,
    "Precipitation": "Sleet"
    }
    */
    ```

    ---

6. `ASP.NET Core` 中的源生成支持

    从 `.NET 8` 开始，你还可以使用接受源生成上下文或 `HttpClientJsonExtensions.GetFromJsonAsAsyncEnumerable` 的 `TypeInfo<TValue>` 扩展方法的重载。

    在 `Razor Pages`、`MVC`、`SignalR` 和 `Web API` 应用中，使用 `JsonSerializerOptions.TypeInfoResolver` 属性指定上下文。

    ```c#
    [JsonSerializable(typeof(WeatherForecast[]))]
    internal partial class MyJsonContext : JsonSerializerContext { }

    var serializerOptions = new JsonSerializerOptions {
        TypeInfoResolver = MyJsonContext.Default
    };

    services.AddControllers().AddJsonOptions(
        static options => options.JsonSerializerOptions.TypeInfoResolverChain.Add(MyJsonContext.Default));
    ```

    **注意**：`JsonSourceGenerationMode.Serialization`不支持用于异步序列化的 快速路径 序列化。

    ---

7. 禁用序列化反射默认值

    `System.Text.Json`可以通过使用 `JsonSerializer.IsReflectionEnabledByDefault` 属性，以编程方式检查反射是否被禁用。

    ```xml
    <PropertyGroup>
      <JsonSerializerIsReflectionEnabledByDefault>false</JsonSerializerIsReflectionEnabledByDefault>
    </PropertyGroup>
    ```

    如果未指定此属性，并且 已启用 `PublishTrimmed`，则自动禁用基于反射的序列化。

###### 1.2.1.2.2 配置绑定源生成器

`NET 8` 引入了一个源生成器，启用生成器时，编译器会优先选择生成的方法而不是已有的基于反射的框架实现。代码不变，只添加下面的配置即可：

```xml
<PropertyGroup>
    <EnableConfigurationBindingGenerator>true</EnableConfigurationBindingGenerator>
</PropertyGroup>
```

#### 1.2.2 使代码剪裁与动态`AccessedMembers` 兼容

当需要反射并且类型在编译时已知时，可以使用 `DynamicallyAccessedMembersAttribute` 来使您的代码兼容剪裁。

| 成员类型 | 何时使用 |
| --- | --- |
| `PublicConstructors` | 使用 `Activator.CreateInstance()` 或 `GetConstructor()` |
| `PublicMethods` | 使用 `GetMethod()` 或 `GetMethods()` |
| `PublicFields` | 使用 `GetField()` 或 `GetFields()` |
| `PublicProperties` | 使用 `GetProperty()` 或 `GetProperties()` （序列化） |
| `PublicEvents` | 使用 `GetEvent()` 或 `GetEvents()` |

##### 1.2.2.1 批注反射用法

步骤 1：确定执行了什么反射操作

代码调用 `GetMethods()`，并要求保留 `PublicMethods`。

```c#
void PrintMethodNames(Type type)
{
    // ⚠️ IL2070: 'this' argument does not satisfy 'DynamicallyAccessedMemberTypes.PublicMethods'
    foreach (var method in type.GetMethods())
    {
        Console.WriteLine(method.Name);
    }
}
```

步骤 2：批注参数

添加 `DynamicallyAccessedMembers` 以告知剪裁器需要什么

``` c#
void PrintMethodNames(
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type)
{
    // ✅ No warning - trimmer knows to preserve public methods
    foreach (var method in type.GetMethods())
    {
        Console.WriteLine(method.Name);
    }
}
```

步骤 3：确保呼叫方满足要求

使用已知类型调用此方法时，`typeof`会自动满足要求

```c#
// ✅ OK - DateTime's public methods will be preserved
PrintMethodNames(typeof(DateTime));
```

##### 1.2.2.2 通过调用链传播要求

当类型流经多个方法时，需要传递需求：

```c#
void Method1()
{
    Method2<DateTime>();  // ⚠️ Warning: Generic parameter needs annotation
}

void Method2<T>()
{
    Type t = typeof(T);
    Method3(t);  // ⚠️ Warning: Argument doesn't satisfy requirements
}

void Method3(Type type)
{
    var methods = type.GetMethods();  // ⚠️ Warning: Reflection usage
}
```

步骤 1：从反射用法开始

批注实际使用反射的位置：

```c#
void Method3(
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type)
{
    var methods = type.GetMethods();  // ✅ Fixed
}
```

步骤 2：向上传递调用链

通过调用链向后工作：

``` c#
void Method2<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>()
{
    Type t = typeof(T);
    Method3(t);  // ✅ Fixed - T is annotated
}
```

步骤 3：在调用点进行验证

``` c#
void Method1()
{
    Method2<DateTime>();  // ✅ Fixed - DateTime's public methods preserved
}
```

#### 1.2.3 将代码标记为与 `RequiresUnreferencedCode` 不兼容

当代码根本无法进行分析时，请使用 `RequiresUnreferencedCodeAttribute` 来记录不兼容性

以下情况下使用属性`RequiresUnreferencedCode`：

- 类型是动态加载的：与运行时确定的字符串一起使用 `GetType()` 。
- 程序集在运行时加载：使用 `LoadFrom(String)`。
- 复杂反射模式：反射使用过于复杂，无法批注。
- 运行时代码生成：使用 `System.Reflection.Emit` 或 `dynamic` 关键字。

步骤 1：识别真正不兼容的代码

```c#
void LoadPluginByName(string pluginName)
{
    // Type name comes from runtime input - trimmer cannot know what types are needed
    Type pluginType = Type.GetType(pluginName);
    var plugin = Activator.CreateInstance(pluginType);
    // Use plugin...
}
```

步骤 2：添加 `RequiresUnreferencedCode` 属性

```c#
[RequiresUnreferencedCode("Plugin loading by name is not compatible with trimming. Consider using compile-time plugin registration instead.")]
void LoadPluginByName(string pluginName)
{
    Type pluginType = Type.GetType(pluginName);
    var plugin = Activator.CreateInstance(pluginType);
    // ✅ No warnings inside this method - it's marked as incompatible
}

步骤 3：调用者收到警告
void InitializePlugins()
{
    // ⚠️ IL2026: Using member 'LoadPluginByName' which has 'RequiresUnreferencedCodeAttribute'
    // can break functionality when trimming application code. Plugin loading by name is not
    // compatible with trimming. Consider using compile-time plugin registration instead.
    LoadPluginByName("MyPlugin");
}
```

传播 `RequiresUnreferencedCode`

当方法调用标记 `RequiresUnreferencedCode`的另一个方法时，通常需要传播属性

```c#
class PluginSystem
{
    // Use a constant for consistent messaging
    const string PluginMessage = "Plugin system is not compatible with trimming. Use compile-time registration instead.";

    [RequiresUnreferencedCode(PluginMessage)]
    private void LoadPluginImplementation(string name)
    {
        // Low-level plugin loading
    }

    [RequiresUnreferencedCode(PluginMessage)]
    public void LoadPlugin(string name)
    {
        LoadPluginImplementation(name);  // ✅ No warning - method is also marked
    }
}
```

**常见模式**：

- 使用 `Activator.CreateInstance` 的工厂方法

    ```c#
    // ❌ Before: Produces warning
    object CreateInstance(Type type)
    {
        return Activator.CreateInstance(type);
    }

    // ✅ After: Trim-compatible
    object CreateInstance(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type type)
    {
        return Activator.CreateInstance(type);
    }
    ```

- 插件系统加载程序集

    ```c#
    // This pattern is fundamentally incompatible with trimming
    [RequiresUnreferencedCode("Plugin loading is not compatible with trimming. Consider compile-time plugin registration using source generators.")]
    void LoadPluginsFromDirectory(string directory)
    {
        foreach (var dll in Directory.GetFiles(directory, "*.dll"))
        {
            Assembly.LoadFrom(dll);
        }
    }
    ```

- 依赖注入容器

    ```c#
    // Complex DI containers are often incompatible
    class Container
    {
        [RequiresUnreferencedCode("Service resolution uses complex reflection. Consider using source-generated DI or registering services explicitly.")]
        public object Resolve(Type serviceType)
        {
            // Complex reflection to resolve dependencies
        }
    }
    ```

#### 1.2.4 将警告作为最后手段取消

**注意**：绝对确定代码安全时，才屏蔽修剪警告。 不正确的抑制操作可能导致裁剪后出现运行时失败。

验证代码是裁剪安全的，但代码裁剪器无法静态证明它时使用 `UnconditionalSuppressMessageAttribute`

**仅在抑制警告的情况下**：

- 你已手动确保保留所有必需的代码（通过 `DynamicDependency` 或其他机制）。
- 代码路径在裁剪场景中永远不会被执行。
- 你已彻底测试过精简版应用程序。

```c#
[RequiresUnreferencedCode("Uses reflection")]
void MethodWithReflection() { /* ... */ }

[UnconditionalSuppressMessage("Trimming", "IL2026:RequiresUnreferencedCode",
    Justification = "All referenced types are manually preserved via DynamicDependency attributes")]
void CallerMethod()
{
    MethodWithReflection();  // Warning suppressed
}
```

最小化抑制范围

将抑制应用于可能的最小范围。 将有问题的调用提取到本地函数中

```c#
void ProcessData() {

    InitializeData();
    CallReflectionMethod();  // Only this call is suppressed
    ProcessResults();

    [UnconditionalSuppressMessage("Trimming", "IL2026:RequiresUnreferencedCode",
        Justification = "Types are preserved via DynamicDependency on ProcessData method")]
    void CallReflectionMethod() {
        MethodWithReflection();
    }
}
```

`UnconditionalSuppressMessage` 类似于 `SuppressMessage`，但它可以被 `publish` 和其他后期构建工具识别。

`SuppressMessage` 和 `#pragma` 指令仅存在于源代码中，因此它们不能用于抑制构建时的警告。

## 2 库剪裁

`.NET SDK` 让用户可以通过剪裁来减小自包含应用的大小。 剪裁会从应用及其依赖项中移除未使用的代码。 并非所有代码都与剪裁功能兼容。

### 2.1 先决条件

`NET 8`及以上版本

### 2.2 启用剪裁警告

针对特定项目的剪裁操作简便，可以显示一个项目的剪裁警告，但需要依赖标记为剪裁兼容的引用来查看所有警告。 精简测试应用虽然增加了工作量，但会显示所有警告。

启用项目特定的修剪

```xml
<PropertyGroup>
    <IsTrimmable>true</IsTrimmable>
</PropertyGroup>
```

若要在不将项目标记为剪裁兼容的情况下生成剪裁警告，请使用 `<EnableTrimAnalyzer>true</EnableTrimAnalyzer>`

**验证引用的程序集是否与剪裁兼容**：

当为库启用裁剪分析时，可以选择启用验证，以确保所有引用的程序集也已注释为与裁剪兼容，这是通过将`VerifyReferenceTrimCompatibility`属性设置为`true`来实现的。

```xml
<PropertyGroup>
  <IsTrimmable>true</IsTrimmable>
  <VerifyReferenceTrimCompatibility>true</VerifyReferenceTrimCompatibility>
</PropertyGroup>
```

### 2.3 目标框架要求

准备库进行修整时，请以最新支持的 TFM 为目标。 至少将目标设为 `net6.0` 或更高版本。
如果您的库还面向早于 `net6.0` 的框架（例如 `netstandard2.0` 或 `net472`），那么需要多目标以包含 `net6.0`。 这可确保面向 net6.0 或更高版本的应用获取支持剪裁分析的库版本。

使用 `IsTargetFrameworkCompatible` MSBuild 函数有条件地为 `IsTrimmable` 及以后的版本启用 `net6.0`。

```xml
<PropertyGroup>
  <TargetFrameworks>netstandard2.0;net6.0;net10.0</TargetFrameworks>
  <IsTrimmable Condition="$([MSBuild]::IsTargetFrameworkCompatible('$(TargetFramework)', 'net6.0'))">true</IsTrimmable>
</PropertyGroup>
```

### 2.4 消除剪裁警告

- 避免使用反射
  - 编译泛型类型替换运行时类型
  - 在支持源生成器时，使用源生成器代替反射机制
- 动态访问成员使用`DynamicallyAccessedMembers`标注
- 不兼容剪裁的代码使用`RequiresUnreferencedCode`标注
- 避免以静态分析无法理解的方式使用反射代码。 例如，应避免静态构造函数中的反射。 若在静态构造中使用静态方式无法分析的反射，将导致警告传播到类的所有成员
- 避免批注虚拟方法或接口方法。 若对虚拟方法或接口方法进行注释，则要求所有替代都具有匹配的注释

### 2.5 消除有关不可分析的模式的警告

最好使用 `[RequiresUnreferencedCode]` 和 `DynamicallyAccessedMembers`来表达代码意图，以消除警告。消除剪裁分析警告的一些高级方法。

`UnconditionalSuppressMessageAttribute`抑制警告

需要强调的是，仅当存在注释或代码可确保被反射的成员是可见的反射目标时，抑制警告才是有效的。

```c#
class TypeCollection
{
    Type[] types;

    // Ensure that only types with preserved constructors are stored in the array
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
    public Type this[int i]
    {
        [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2063", Justification = "The list only contains types stored through the annotated setter.")]
        get => types[i];
        set => types[i] = value;
    }
}

class TypeCreator
{
    TypeCollection types;

    public void CreateType(int i)
    {
        types[i] = typeof(TypeWithConstructor);
        Activator.CreateInstance(types[i]); // No warning!
    }
}

class TypeWithConstructor {}
```

以下非反射可见目标的属性，抑制警告无效：

```c#
// Invalid justification and suppression: property being non-reflectively
// used by the app doesn't guarantee that the property will be available
// for reflection. Properties that are not visible targets of reflection
// are already optimized away with Native AOT trimming and may be
// optimized away for non-native deployment in the future as well.
[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2063",
    Justification = "*INVALID* Only need to serialize properties that are used by the app. *INVALID*")]
public string Serialize(object o)
{
    StringBuilder sb = new StringBuilder();
    foreach (var property in o.GetType().GetProperties())
    {
        AppendProperty(sb, property, o);
    }
    return sb.ToString();
}
```

**动态依赖**：

`[DynamicDependency]` 属性可用于指示某个成员动态依赖于其他成员。 这会导致每次保留具有该属性的成员时都会保留被引用的成员，但不会自行消除警告。 与向剪裁分析功能告知代码反射行为的其他属性不同，`[DynamicDependency]` 仅保留其他成员。 可将此属性与 `[UnconditionalSuppressMessage]` 一起使用，以修复某些分析警告。

**注意**：
仅当其他方法都不可行时，才使用 `[DynamicDependency]` 特性作为最终手段。 最好使用 `[RequiresUnreferencedCode]` 或 `[DynamicallyAccessedMembers]` 来表达反射行为。

```c#
//确保 Helper 不会被剪裁
[DynamicDependency("Helper", "MyType", "MyAssembly")]
static void RunHelper()
{
    var helper = Assembly.Load("MyAssembly").GetType("MyType").GetMethod("Helper");
    helper.Invoke(null, null);
}
```

该属性指定要用 `string` 或 `DynamicallyAccessedMemberTypes` 保留的成员。 类型和程序集可以隐含在属性上下文中，也可以在属性中显式指定（通过`Type`来指定，或通过`string`来分别表示类型和程序集名称）。

类型和成员字符串使用 `C#` 文档注释 ID 字符串格式的变体，不带成员前缀。 成员字符串不应包含声明类型的名称，并且可能会省略参数以保留指定名称的所有成员。

```c#
//无参数方法
[DynamicDependency("MyMethod()")]

//有参数方法，签名为 (System.Boolean, System.String) 的重载方法
[DynamicDependency("MyMethod(System,Boolean,System.String)")]

//指定类型为ContainingType中的 MethodOnDifferentType 的无参方法
[DynamicDependency("MethodOnDifferentType()", typeof(ContainingType))]

//尽量对方法用 MemberName(...) 明确参数类型；若是属性或字段，写 MemberName 即可
[DynamicDependency("MemberName")]

//依赖于名为 MemberOnUnreferencedAssembly 的成员，其中 ContainingType 是成员所在的类型，UnreferencedAssembly 是包含该成员的程序集
[DynamicDependency("MemberOnUnreferencedAssembly", "ContainingType", "UnreferencedAssembly")]

//依赖于名为 MemberOnGenericType 的成员，Namespace.ContainingType.NestedType指定了成员所属的完整类型路径，包括命名空间和嵌套类型，Assembly是包含该成员的程序集
[DynamicDependency("MemberName", "Namespace.ContainingType.NestedType", "Assembly")]

//.ctor()表示无参构造函数，指定类型为ContainingType
[DynamicDependency(".ctor()",typeof(ContainingType))]

// generics

//依赖于名为 GenericMethodName<T> 的泛型方法，其中 ``1 表示该方法有一个类型参数
[DynamicDependency("GenericMethodName``1")] 

//依赖于名为 GenericMethod<T1, T2>(T1, T2) 的泛型方法，其中 0 和 1 分别表示该方法的两个类型参数
[DynamicDependency("GenericMethod``2(``0,``1)")]

//依赖于一个接受 List<string> 作为参数的方法
[DynamicDependency("MethodWithGenericParameterTypes(System.Collections.Generic.List{System.String})")]

//依赖于在 GenericType<T> 上的方法，其中 ``0 是类型参数，`1 是泛型类型的类型参数，依赖于一个未被引用的程序集
[DynamicDependency("MethodOnGenericType(`0)", "GenericType`1", "UnreferencedAssembly")]

//依赖于在 GenericType上的方法，使用typeof(GenericType<>)` 来指示该泛型类型
[DynamicDependency("MethodOnGenericType(`0)", typeof(GenericType<>))]
```

## 3 剪裁选项

**启用剪裁**：

`.NET Core 3.0` 中引入了 `PublishTrimmed`剪裁。 `.NET 5` 及更高版本中提供了其他选项

```xml
<PublishTrimmed>true</PublishTrimmed>
```

**Roslyn 分析器**:

 `.NET 6+`中可以设置分析器选项

```xml
<EnableTrimAnalyzer>true</EnableTrimAnalyzer>
```

**禁止显示警告**:

```xml
<NoWarn>false</NoWarn>
<WarningsAsErrors>false</WarningsAsErrors>
<WarningsNotAsErrors >false</WarningsNotAsErrors >
<TreatWarningsAsErrors>false</TreatWarningsAsErrors>
<!--独立控制 ILLink 警告错误行为-->
<ILLinkTreatWarningsAsErrors>false</ILLinkTreatWarningsAsErrors>
```

**显示详细警告**:

`.NET 6+`剪裁分析为每个来自 `PackageReference` 的程序集生成最多一条警告，指示程序集的内部组件与剪裁不兼容

```xml
<!--显示所有程序集的各个警告-->
<TrimmerSingleWarn>false</TrimmerSingleWarn>
```

**删除符号**：

通常会对符号进行剪裁，以匹配剪裁的程序集。 还可以删除所有符号：

```xml
<TrimmerRemoveSymbols>true</TrimmerRemoveSymbols>
```

**剪裁时禁用的框架功能**:

- `<BuiltInComInteropSupport>`:内置的 COM 支持已禁用。
- `<CustomResourceTypesSupport>`:不支持使用自定义资源类型。 剪裁使用自定义资源类型的反射的 ResourceManager 代码路径。
- `<EnableCppCLIHostActivation>`:C++/CLI 主机激活已禁用
- `<EnableUnsafeBinaryFormatterInDesigntimeLicenseContextSerialization>`:禁止 `DesigntimeLicenseContextSerializer` 使用 `BinaryFormatter` 序列化
- `<StartupHookSupport>`: 不支持之前`MainDOTNET_STARTUP_HOOKS`运行代码。

## 4 已知裁剪不兼容

**反射式序列化器**：

- `Newtonsoft.Json`:使用`System.Text.Json`的源生成器代替
- `System.Configuration.ConfigurationManager`:使用配置绑定源生成器代替
- `System.Runtime.Serialization.Formatters.Binary.BinaryFormatter`：由于 `BinaryFormatter` 存在安全性和可靠性问题，请避免使用 `BinaryFormatter` 进行序列化

通过 `JIT` 生成运行时代码：使用 `System.Reflection.Emit` 通过 `JIT` 进行的运行时代码生成与剪裁不兼容

动态程序集加载和执行:裁剪和程序集的动态加载是支持插件或扩展的系统中常见的问题，通常通过诸如`LoadFrom(String)`之类的 API 实现。

**Windows 平台不兼容**:

- 使用 `C++/CLI` 进行 `NET` 编程
- 内置 `COM` 封送:`COM` 包装器代替
- `WPF`
- `WinForms`

## 5 本机 `AOT` 部署模型

### 5.1 本机 `AOT` 部署

应用发布为 本机 `AOT` 会生成一个 自包含 且已预先编译为本机代码的应用。 本机 `AOT` 应用具有更快的启动时间和更小的内存占用量。

本机 `AOT` 部署模型使用预先编译器在发布时将 `IL` 编译为本机代码。 `AOT` 原生应用在运行时不使用即时编译器（`JIT`）。

 `.NET 8`添加了对本机`AOT`的`ASP.NET Core`支持

**先决条件**：

- windows: `Visual Studio 2022` 或更高版本，包括 具有所有 默认组件的`C++`工作负载的桌面开发
- linux-apline:
  - `.NET` 运行时依赖的库的编译器工具链和开发者套件
  - `Alpine` （3.15+）
- linux-feedora:
  - `.NET` 运行时依赖的库的编译器工具链和开发者套件
  - `Fedora` （39+）
- linux-rhel:
  - `.NET` 运行时依赖的库的编译器工具链和开发者套件
  - `Red Hat Enterprise Linux` （8+）
- linux-ubuntu:
  - `.NET` 运行时依赖的库的编译器工具链和开发者套件
  - `Ubuntu` （18.04+）
- macos: 适用于 `XCode` 的最新命令行工具。 `.NET 8` 及更高版本支持  

**使用 `CLI` 发布本地原生 `AOT`**:

此属性在发布期间启用本机 AOT 编译。 它还可在生成和编辑期间启用动态代码使用情况分析。 最好在项目文件中放置此设置，而不是在命令行上传递此设置，因为它控制发布外部的行为。

项目文件添加配置项

```xml
<PropertyGroup>
    <PublishAot>true</PublishAot>
</PropertyGroup>
```

使用 dotnet publish -r `<RID>` 发布应用程序以配合特定的运行时标识符

``` net cli
dotnet publish --configuration Release --framework net8.0 --runtime win-x64 --self-contained true --property:publishAot=true --output /publish
dotnet publish -c Release -f net8.0 -r win-x64 --sc true -p:publishAot=true -o /publish
```

**`AOT`兼容性分析器**:

用于指示库是否与本机 `AOT` 兼容。 考虑库何时将 `IsAotCompatible` 属性设置为 `true`

```xml
<PropertyGroup>
    <IsAotCompatible>true</IsAotCompatible>
</PropertyGroup>
```

配置将默认 `true` 分配给以下属性：

- `IsTrimmable`
- `EnableTrimAnalyzer`
- `EnableSingleFileAnalyzer`
- `EnableAotAnalyzer`

**目标框架要求**:

至少将目标设为 `net8.0` 或更高版本。 `AOT` 分析警告需要此版本。面向早于 `net8.0` 的框架（例如 `netstandard2.0` 或 `net472`），那么需要多目标以包含 `net8.0`。

使用 `IsTargetFrameworkCompatible` `MSBuild` 函数有条件地为 `IsAotCompatible` 及以后的版本启用 `net8.0`。

```xml
<PropertyGroup>
  <TargetFrameworks>netstandard2.0;net8.0;net10.0</TargetFrameworks>
  <IsAotCompatible Condition="$([MSBuild]::IsTargetFrameworkCompatible('$(TargetFramework)', 'net8.0'))">true</IsAotCompatible>
</PropertyGroup>
```

**验证引用的程序集是否兼容 AOT**:

`.NET 10` 中引入了`IsAotCompatible`程序集元数据。

为库启用 `AOT` 分析时，您可以选择通过将 `VerifyReferenceAotCompatibility` 属性设置为 `true` 来启用验证，以确保所有引用的程序集也已注释为 `AOT` 兼容。启用此属性后，分析器会针对没有`IsAotCompatible` 元数据的引用程序集发出警告。

```xml
<PropertyGroup>
  <IsAotCompatible>true</IsAotCompatible>
  <VerifyReferenceAotCompatibility>true</VerifyReferenceAotCompatibility>
</PropertyGroup>
```

**本机调试信息**:

默认情况下，`Native AOT` 发布会在一个单独的文件中生成调试信息。

- linux: .pbd
- windows: .pdb
- macos: .dSYM 文件夹

 在类 `Unix` 平台上，将 `StripSymbols` 属性设置为 `false`，以在本地二进制文件中包含调试信息。

```xml
<PropertyGroup>
    <StripSymbols>false</StripSymbols>
</PropertyGroup>
```

### 5.2 优化 `AOT` 部署

在编译过程中，发布过程在生成理论上最快的可执行文件和可执行文件的大小之间做出决策和权衡。 默认情况下，编译器选择混合方法：生成快速代码，但请注意应用程序的大小。

`<OptimizationPreference>` `MSBuild` 属性可用于传达一般优化目标，而不是混合默认方法：

针对大小或速度进行优化

将 `OptimizationPreference` 设置为 `Size` 指示发布过程优先考虑可执行文件的大小，而不是其他性能指标。 应用大小预计会更小，但其他性能指标可能会受到影响。

```xml
<OptimizationPreference>Size</OptimizationPreference>
```

由于原生 `AOT` 部署意味着使用修剪，其它优化大小的[剪裁选项](#3-剪裁选项)和[剪裁库](https://learn.microsoft.com/zh-cn/dotnet/core/deploying/trimming/trimming-options#trim-framework-library-features)

将 `OptimizationPreference` 设置为 `Speed` 指示发布过程优先考虑代码执行速度。 应用的峰值吞吐量预计会更高，但其他性能指标可能会受到影响。

```xml
<OptimizationPreference>Speed</OptimizationPreference>
```

### 5.3 跨平台编译

本机 `AOT` 不支持跨操作系统的编译。 使用本地化 `AOT` 进行跨操作系统编译需要某种形式的仿真，例如虚拟机或 `Windows WSL`。

本机 `AOT` 对 跨体系结构 编译的支持有限。 只要安装了必要的本机工具链，就可以在 `Windows`、`Mac` 或 `Linux` 上的体系结构之间`x64` `arm64`交叉编译
