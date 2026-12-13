using Microsoft.AspNetCore.Html;

namespace App_FrontEnd.Pages.Shared
{
    public class SearchFormModel
    {
        public string SearchQuery { get; set; }
        public string Placeholder { get; set; }
        public string SearchUrl { get; set; }
        public string ClearUrl { get; set; }
        public string Id { get; set; } = "q";
        public string Name { get; set; } = "q";
        public string FormClass { get; set; }
        public string InputClass { get; set; }
        public string SearchBtnClass { get; set; }
        public string ClearBtnClass { get; set; }
        public string LabelText { get; set; }
        public string SearchBtnText { get; set; }
        public string ClearBtnText { get; set; }
        public List<IHtmlContent> AdditionalFields { get; set; }
    }
}
