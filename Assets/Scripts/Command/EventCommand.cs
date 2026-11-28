using System.Collections.Generic;

namespace Command
{
    public abstract class Command<TIn, TOut> : Undoable
    {
        public abstract void Execute(TIn value);

        public abstract TOut GetOutgoingValue();
    }

    public abstract class Undoable
    {
        public List<Undoable> NextCommands { private get; set; }

        public void Undo()
        {
            foreach (var nextCommand in NextCommands)
                nextCommand.Undo();
            OnUndo();
        }

        protected abstract void OnUndo();
    }

    public class SuperCommandInvoker<TCommand, TIn, TOut> where TCommand : Command<TIn, TOut>, new()
    {
        private readonly List<CommandInvoker> _nextCommandInvokers = new List<CommandInvoker>();

        public Undoable Invoke(TIn input)
        {
            var command = new TCommand();
            command.Execute(input);
            command.NextCommands = InvokeNextCommands(command.GetOutgoingValue());
            return command;
        }

        public void Subscribe(CommandInvoker nextCommandInvoker)
        {
            _nextCommandInvokers.Add(nextCommandInvoker);
        }

        private List<Undoable> InvokeNextCommands(TOut value)
        {
            var nextCommands = new List<Undoable>();
            foreach (var nextCommandInvoker in _nextCommandInvokers)
                nextCommands.Add(nextCommandInvoker.Invoke(value));
            return nextCommands;
        }
    }
    
    
}

//    public abstract class EventCommand<TIn, TOut> : IIncomingEvent<TIn>, IOutgoingEvent<TOut>
//    {
//        
//        protected abstract void OnExecute();
//        protected abstract void OnUndo();
//        
//        public void Execute()
//        {
//            OnExecute();
//            foreach (var subscriber in _subscribers)
//            {
//                
//            }
//        }
//
//        public void Undo()
//        {
//            OnUndo();
//        }
//
//        public void Subscribe(IOutgoingEvent<TOut> next)
//        {
//            _subscribers.Add(next);
//        }
//    }
//
//    public interface IIncomingEvent<T>
//    {
//    }
//
//    public interface IOutgoingEvent<T>
//    {
//    }