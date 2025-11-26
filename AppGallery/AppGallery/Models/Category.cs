namespace AppGallery.Models;

internal class Category
{
    public string? Name { get; set; }
    public required List<Component> Components { get; set; }
}