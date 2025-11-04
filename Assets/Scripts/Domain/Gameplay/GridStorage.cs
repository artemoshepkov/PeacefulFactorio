using _Project.Scripts.Whisper_of_tea.Domain.Entities;
using Domain.ValueObjects;

namespace Application.GridVisualization
{
    public class GridStorage : IGridStorage
    {
        public readonly bool[,] Matrix; 
        
        public int Width => Matrix.GetLength(0);
        public int Height => Matrix.GetLength(1);

        public GridStorage(GridData gridData)
        {
            Matrix = new bool[gridData.GridSize.x, gridData.GridSize.y];
        }

        public bool IsCellEmpty(int row, int column) => Matrix[row, column];
        public void SetCellOccupied(int row, int column, bool isOccupied) => Matrix[row, column] = isOccupied;
    }
}