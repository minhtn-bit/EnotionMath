namespace FunSlot.App.Settings
{
    public sealed class AppSettings
    {
        public const string SectionName = "App";

        public string DataFile { get; set; } = "data.json";
    }
}
