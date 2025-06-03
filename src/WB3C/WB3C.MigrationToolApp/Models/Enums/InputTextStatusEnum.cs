using System.Runtime.Serialization;

namespace WB3C.MigrationToolApp.Models.Enums
{
    public enum InputTextStatusEnum
    {
        [EnumMember(Value = "neutral")]
        NEUTRAL,
        [EnumMember(Value = "success")]
        SUCCESS,
        [EnumMember(Value = "error")]
        ERROR
    }
}
