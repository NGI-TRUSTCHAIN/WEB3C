namespace WB3C.MigrationToolApp.Models.UI
{
    public class SelectOptionModel<TValue>
    {
        public required String Label { get; set; }
        public required TValue Value { get; set; }
        public Boolean IsSelected { get; set; }
        public Boolean IsDisabled { get; set; }
    }
}
