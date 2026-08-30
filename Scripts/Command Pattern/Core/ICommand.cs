namespace HippoLib.CommandPattern
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}
