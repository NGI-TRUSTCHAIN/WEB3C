using Microsoft.AspNetCore.Components;

namespace WB3C.MigrationToolApp.Models.Interfaces
{
    public interface ITab
    {
        RenderFragment ChildContent { get; }
    }
}
