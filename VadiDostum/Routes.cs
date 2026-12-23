namespace VadiDostum;

/// <summary>Page addresses used with Shell navigation.</summary>
public static class Routes
{
    // "//" replaces the open page. The player cannot go "back" from a main page.
    public const string Create = "//create";
    public const string Valley = "//valley";
    public const string Games = "//games";
    public const string Album = "//album";
    public const string Character = "//character";

    // Without "//" the page opens on top of the current one.
    public const string Cottage = "cottage";
    public const string Diary = "diary";
    public const string River = "river";
    public const string Memory = "memory";
    public const string Sort = "sort";
}
