using System.Runtime.Serialization;

namespace WB3C.MigrationToolApp.Models.Enums
{
    public enum LinkBtnTargetEnum
    {
        [EnumMember(Value = "_blank")]
        BLANK,
        [EnumMember(Value = "_self")]
        SELF,
        [EnumMember(Value = "_parent")]
        PARENT,
        [EnumMember(Value = "_top")]
        TOP
    }
}
