using System.Reflection;
using System.Runtime.Serialization;

namespace WB3C.MigrationToolApp.Utils
{
    public static class EnumUtils
    {
        public static List<T> GetEnumValues<T>() where T : struct, Enum
        {
            return Enum.GetValues(typeof(T)).OfType<T>().ToList();
        }

        public static string? GetEnumMemberValue<T>(Type enumType, T enumValue)
        {
            if (enumValue == null) return String.Empty;
            var memberInfos = enumType.GetMember(enumValue!.ToString()!);
            var enumValueMemberInfo = memberInfos.FirstOrDefault(m => m.DeclaringType == enumType);
            if (enumValueMemberInfo == null) return String.Empty;
            else
            {
                var valueAttributes = enumValueMemberInfo.GetCustomAttributes(typeof(EnumMemberAttribute), false);
                var description = ((EnumMemberAttribute)valueAttributes[0]).Value;
                return description ?? String.Empty;
            }

        }

        public static T ParseEnum<T>(string value) where T : struct, Enum
        {
            if (!Enum.TryParse<T>(value, out T result))
                throw new ArgumentException($"Invalid value '{value}' for enum type {typeof(T)}");

            return result;
        }

        public static List<string>? GetListEnumValues(Enum enumValue)
        {
            MemberInfo memberInfo = enumValue.GetType().GetMember(enumValue.ToString())[0];
            if (memberInfo == null) return null;
            EnumMemberAttribute? enumMemberAttribute = Attribute.GetCustomAttribute(memberInfo!, typeof(EnumMemberAttribute)) as EnumMemberAttribute;

            if (enumMemberAttribute != null && enumMemberAttribute.Value != null)
            {
                string[] extensions = enumMemberAttribute.Value.Split(',').Select(s => s.Trim(' ', '"')).ToArray();
                return new List<string>(extensions);
            }
            else return null;
        }
    }
}
