using System;

namespace Design_Patterns.Mememto_Pattern;


public class Originator
{
    private string Title { get; set; }
    private string Content { get; set; }

    public void Print()
    {
        Console.WriteLine(this.Title, this.Content);
    }
    public Mememto CreateState(string title, string content)
    {
        this.Title = title;
        this.Content = content;
        return new Mememto(this.Title, this.Content);
    }

    public void Restore(Mememto o)
    {
        this.Content = o.GetCurrentContent();
        this.Title = o.GetCurrentTitle();
    }

}
