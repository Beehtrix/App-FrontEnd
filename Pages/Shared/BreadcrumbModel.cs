namespace App_FrontEnd.Pages.Shared
{
    public class BreadcrumbModel
    {
        public List<BreadcrumbItem> Items { get; set; } = new();
        public string ContainerClass { get; set; }
        public string AriaLabel { get; set; }
    }

    public class BreadcrumbItem
    {
        public string Text { get; set; }
        public string Url { get; set; }
        public bool IsActive { get; set; }
    }
}
