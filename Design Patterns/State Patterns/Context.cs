using System;

namespace Design_Patterns.Design_Patterns;

public class Context
{
    private State State { get; set; }
    public Context(State state)
    {
        this.State = state;
    }

    public void FinishAll()
    {
        State.Connect();
        State.ExchangeCode();
        State.Execute();
    }
}
