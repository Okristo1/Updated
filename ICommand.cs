 namespace BoardGameFramework.Commands
{
   
    /// Represents a reversible action in the Command Pattern.
    /// All game actions that support Undo/Redo must implement this interface.
  
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}

