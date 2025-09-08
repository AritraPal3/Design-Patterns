using System;

namespace Design_Patterns.Mememto_Pattern;

public interface IMememtoBase
{
   public string Title { get; set; }
   public string Content { get; set; }
}

public class Mememto(string title, string content)
{
    private string Title { get; set; } = title;
    private string Content { get; set; } = content;

    public string GetCurrentTitle()
    {
        return this.Title;
    }
    public string GetCurrentContent()
    {
        return this.Content;
    }
}