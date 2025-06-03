using System.Runtime.Serialization;

namespace WB3C.MigrationToolApp.Models.Enums
{
    public enum BtnTypeEnum
    {
        [EnumMember(Value = "primary")]
        PRIMARY, //avanti
        [EnumMember(Value = "outlined")]
        OUTLINED, //indietro
        [EnumMember(Value = "cancel")]
        CANCEL //errore
    }
}
