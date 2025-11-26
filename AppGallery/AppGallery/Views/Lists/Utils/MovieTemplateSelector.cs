using AppGallery.Views.Lists.Models;

namespace AppGallery.Views.Lists.Utils;

public class MovieTemplateSelector : DataTemplateSelector
{
    public required  DataTemplate TemplateMovieDefault { get;  set; }

    public required  DataTemplate TemplateLongMovie { get;  set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        Movie? movie = item as Movie;
        return movie?.Duration.Hours > 1 ? TemplateLongMovie : TemplateMovieDefault;
    }
}