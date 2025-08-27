namespace ImagePr
{
    public class Matrix
    {
        bool[,] data;

        public Matrix(int x, int y)
        {
            data = new bool[x, y];
        }

        public bool[,] GetData()
        {
            return data;
        }

        public void Add(int i, int j, bool val)
        {
            data[i, j] = val;
        }
    }
}