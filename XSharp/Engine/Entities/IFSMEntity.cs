using System;

namespace XSharp.Engine.Entities;

public interface IFSMEntity<TState> where TState : struct, Enum
{
    public TState State
    {
        get;
        set;
    }
}

public interface IFSMEntity<TState, TSubState> : IFSMEntity<TState>
    where TState : struct, Enum
    where TSubState : struct, Enum
{
    public TSubState SubState
    {
        get;
        set;
    }
}
