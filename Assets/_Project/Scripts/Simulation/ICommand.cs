namespace TrenOyunu.Simulation
{
    /// <summary>An action that can be done and undone. Finished commands wait in a stack for the undo button.</summary>
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}
