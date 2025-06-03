using System.Runtime.Serialization;

namespace WB3C.MigrationToolApp.Models.Enums
{
    public enum BtnHTMLTypeEnum
    {
        [EnumMember(Value = "button")]
        BUTTON,
        [EnumMember(Value = "submit")]
        SUBMIT,
        [EnumMember(Value = "reset")]
        RESET
    }
}
