using System.Runtime.Serialization;

namespace WB3C.MigrationToolApp.Models.Enums
{
    public enum LinkBtnReferrerPolicyEnum
    {
        [EnumMember(Value = "no-referrer")]
        NO_REFERRER,
        [EnumMember(Value = "no-referrer-when-downgrade")]
        NO_REFERRER_WHEN_DOWNGRADE,
        [EnumMember(Value = "origin")]
        ORIGIN,
        [EnumMember(Value = "origin-when-cross-origin")]
        ORIGIN_WHEN_CROSS_ORIGIN,
        [EnumMember(Value = "same-origin")]
        SAME_ORIGIN,
        [EnumMember(Value = "strict-origin-when-cross-origin")]
        STRICT_ORIGIN_WHEN_CROSS_ORIGIN,
        [EnumMember(Value = "unsafe-url")]
        UNSAFE_URL
    }
}
