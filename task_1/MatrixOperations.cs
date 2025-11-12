namespace task_1
{

    public partial class MyMatrix
    {
        //додавання матриць
        public static MyMatrix operator +(MyMatrix A, MyMatrix B)
        {
            if (A.Height != B.Height || A.Width != B.Width)
                throw new ArgumentException("Matrix dimensions must match for addition");

            double[,] result = new double[A.Height, A.Width];
            for (int i = 0; i < A.Height; i++)
                for (int j = 0; j < A.Width; j++)
                    result[i, j] = A.data[i, j] + B.data[i, j];

            return new MyMatrix(result);
        }

        // множення матриць 
        public static MyMatrix operator *(MyMatrix A, MyMatrix B)
        {
            if (A.Width != B.Height)
                throw new ArgumentException("Matrix dimensions are incompatible for multiplication");

            double[,] result = new double[A.Height, B.Width];

            for (int i = 0; i < A.Height; i++)
            {
                for (int j = 0; j < B.Width; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < A.Width; k++)
                    {
                        sum += A.data[i, k] * B.data[k, j];
                    }
                    result[i, j] = sum;
                }
            }

            return new MyMatrix(result);
        }

        //транспонований масив
        private double[,] GetTransponedArray()
        {
            double[,] transposed = new double[Width, Height];
            for (int i = 0; i < Height; i++)
                for (int j = 0; j < Width; j++)
                    transposed[j, i] = data[i, j];
            return transposed;
        }

        // повертає нову матрицю транспоновану копію
        public MyMatrix GetTransponedCopy()
        {
            return new MyMatrix(GetTransponedArray());
        }

        // замінює поточну матрицю на транспоновану
        public void TransponeMe()
        {
            data = GetTransponedArray();
            InvalidateDeterminantCache();
        }

        // ДОДАТКОВЕ ЗАВДАННЯ

        private double? _cachedDeterminant = null; // null означає, що ще не обчислено

        // скидання кешу після змін
        private void InvalidateDeterminantCache() => _cachedDeterminant = null;

        // обчислення детермінанта 
        public double CalcDeterminant()
        {
            if (Height != Width)
                throw new InvalidOperationException("Determinant can only be calculated for square matrices");

            if (_cachedDeterminant.HasValue)
                return _cachedDeterminant.Value;

            double[,] temp = (double[,])data.Clone();
            int n = Height;
            double det = 1;

            // метод Гауса
            for (int i = 0; i < n; i++)
            {
                int pivot = i;
                for (int r = i + 1; r < n; r++)
                    if (Math.Abs(temp[r, i]) > Math.Abs(temp[pivot, i]))
                        pivot = r;

                if (Math.Abs(temp[pivot, i]) < 1e-12)
                {
                    _cachedDeterminant = 0;
                    return 0;
                }

                if (pivot != i)
                {
                    for (int j = 0; j < n; j++)
                    {
                        double t = temp[i, j];
                        temp[i, j] = temp[pivot, j];
                        temp[pivot, j] = t;
                    }
                    det = -det; 
                }

                det *= temp[i, i];

                double diag = temp[i, i];
                for (int j = i + 1; j < n; j++)
                    temp[i, j] /= diag;

                for (int r = i + 1; r < n; r++)
                {
                    double factor = temp[r, i];
                    for (int j = i + 1; j < n; j++)
                        temp[r, j] -= factor * temp[i, j];
                }
            }

            _cachedDeterminant = det;
            return det;
        }

        

        
    }

}
