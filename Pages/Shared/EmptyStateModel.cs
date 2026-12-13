using Microsoft.AspNetCore.Html;

namespace App_FrontEnd.Pages.Shared
{
    public class EmptyStateModel
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public string Icon { get; set; } = "—";
        public string ActionText { get; set; }
        public string ActionUrl { get; set; }
        public string ContainerClass { get; set; }
        public string IconClass { get; set; }
        public string TitleClass { get; set; }
        public string MessageClass { get; set; }
        public string ActionClass { get; set; }
        public IHtmlContent CustomContent { get; set; }
    }
}
