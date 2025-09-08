using System;

namespace Design_Patterns.Mememto_Pattern;

public class CareTaker
{
    private Stack<Mememto> States { get; set; } = [];
    public void SaveState(Mememto state)
    {
        States.Push(state);
    }
    public Mememto Undo()
    {
        States.Pop();
        if (States.TryPeek(out Mememto result)) return result;
        else throw new Exception("Cannot Undo Furhter");
    }
}
