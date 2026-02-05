using System;
using System.Collections.Generic;
using System.Text;

namespace MediatorTask
{
    public interface IMediator
    {
        void Register<TCommand, T, TResult>(IHandler<TCommand, T, TResult> handler)
              where TCommand : ICommand<T, TResult>;
        TResult Send<T, TResult>(ICommand<T, TResult> command, T param);
    }
}
