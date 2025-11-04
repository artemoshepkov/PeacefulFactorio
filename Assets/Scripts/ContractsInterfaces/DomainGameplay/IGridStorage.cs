namespace _Project.Scripts.Whisper_of_tea.Domain.Entities
{
    public interface IGridStorage
    {
        bool IsCellEmpty(int row, int column);
        void SetCellOccupied(int row, int column, bool isOccupied);
        
        int Width { get; }
        int Height { get; }
    }
}