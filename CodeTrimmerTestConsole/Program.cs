using CodeTrimmerTestConsole.Models;
using CodeTrimmerTestConsole.Services;
using System.Diagnostics.CodeAnalysis;

namespace CodeTrimmerTestConsole {
    internal class Program {
        [RequiresUnreferencedCode("兼容代码剪裁")]
        [RequiresDynamicCode("兼容代码剪裁")]
        static void Main(string[] args) {
            //Native AOT 默认会启用代码剪裁

            /*
             使用代码剪裁时，消除警告的顺序执行以下步骤：

            1.消除反射 - 如果可能，这始终是最佳选择。
            2.使用动态访问成员 - 如果已知类型，请使代码适应剪裁兼容。
            3.使用 RequiresUnreferencedCode - 如果确实为动态代码，请记录其不兼容性。
            4.将警告禁止为最后手段 - 仅当确定代码安全时。
             */

            Console.WriteLine("Hello, Code Trimmer!");

            //CompileGenericTrimmer();

            //JsonSerializeTrimmer();

            //DynamicallyAccessedMembersCompatibleTirmmer();

            //RequiresUnreferencedCodeCommentUnCompatibleTrimmer();

            //UnconditionalSuppressMessageTrimmer();

            DynamicDependencyTrimmer();

            Console.ReadKey();
        }

        [UnconditionalSuppressMessage("Trimming", "IL2026:RequiresUnreferencedCode", Justification = "使用源生成器兼容代码剪裁")]
        [RequiresDynamicCode("使用源生成器兼容代码剪裁")]
        static void JsonSerializeTrimmer() {
            SerializeTrimmer.JsonSourceGeneratorDefaultSetting();

            SerializeTrimmer.JsonSourceGeneratorSerializeCn();

            SerializeTrimmer.JsonSourceGeneratorSerializeMode();

            SerializeTrimmer.JsonSourceGeneratorMetadataMode();

            SerializeTrimmer.JsonSourceGeneratorSerializeResolverCombine();

            SerializeTrimmer.JsonSourceGeneratorSerializeSingleEnumString();

            SerializeTrimmer.JsonSourceGeneratorSerializeBatchEnumString();

            SerializeTrimmer.JsonSourceGeneratorConfigurationBinder();
        }

        static void CompileGenericTrimmer() {

            CompileGenericTypeTrimmer.CreateInstanceTest();
        }

        static void DynamicallyAccessedMembersCompatibleTirmmer() {

            DynamicallyAccessedMembersTirmmer.DynamicallyAccessedMembersComment();

            DynamicallyAccessedMembersTirmmer.DynamicallyAccessedMembersCommentCaller();
        }

        [RequiresUnreferencedCode("使用反射创建，不兼容剪裁")]
        static void RequiresUnreferencedCodeCommentUnCompatibleTrimmer() {
            RequiresUnreferencedCodeCommentUnTrimmer.RequiresUnreferencedCodeComment();

            RequiresUnreferencedCodeCommentUnTrimmer.RequiresUnreferencedCodeCommentCaller();
        }

        static void UnconditionalSuppressMessageTrimmer() {
            SuppressedWarmsTrimmer.SuppressedWarms();
        }

        [UnconditionalSuppressMessage("Trimming", "IL2026:RequiresUnreferencedCode", Justification = "使用DynamicDependency兼容剪裁反射")]
        static void DynamicDependencyTrimmer() {
            DynamicDependencyMemberTrimmer.TrimmerNoParameterMethod();

            DynamicDependencyMemberTrimmer.TrimmerParametersMethod();

            DynamicDependencyMemberTrimmer.TrimmerCustomTypeParameterMethod();

            DynamicDependencyMemberTrimmer.TrimmerCustomTypeListParameterMethod();

            DynamicDependencyMemberTrimmer.TrimmerProperty();

            DynamicDependencyMemberTrimmer.TrimmerNoParameterConstractorMethod();

            DynamicDependencyMemberTrimmer.TrimmerGenericMethod();

            DynamicDependencyMemberTrimmer.TrimmerGenericMethodWithParameters();

            DynamicDependencyMemberTrimmer.TrimmerGenericMethodWithGenericListParameters();

            DynamicDependencyMemberTrimmer.TrimmerGenericMethodWithGenericParameters();

            DynamicDependencyMemberTrimmer.TrimmerGerericClassCustomTypeParameterMethod();

            DynamicDependencyMemberTrimmer.TrimmerGenericClassGenericMethodWithGenericParameters();
        }
    }
}
