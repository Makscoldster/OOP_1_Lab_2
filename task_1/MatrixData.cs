using System.Globalization;
using System.Text;

namespace task_1
{

    public partial class MyMatrix
    {
        private double[,] data;

        // властивості
        public int Height => data.GetLength(0);
        public int Width => data.GetLength(1);

        // гетери 
        public int getHeight() => Height;
        public int getWidth() => Width;

        // індексатор 
        public double this[int i, int j]
        {
            get
            {
                if (i < 0 || i >= Height || j < 0 || j >= Width)
                    throw new IndexOutOfRangeException("Invalid matrix index");
                return data[i, j];
            }
            set
            {
                if (i < 0 || i >= Height || j < 0 || j >= Width)
                    throw new IndexOutOfRangeException("Invalid matrix index");

                data[i, j] = value;
                InvalidateDeterminantCache();// (для додаткового завдання)
            }
        }
        // гетери і сетери
        public double getElement(int i, int j) => this[i, j];
        public void setElement(int i, int j, double value) => this[i, j] = value;

        // конструктори
        public MyMatrix()
        {
            data = new double[1, 1];
            data[0, 0] = 0.0;
        }
        public MyMatrix(MyMatrix other)
        {
            data = (double[,])other.data.Clone();
        }

        public MyMatrix(double[,] array)
        {
            data = (double[,])array.Clone();
        }

        public MyMatrix(double[][] jagged)
        {
            if (jagged.Length == 0)
                throw new ArgumentException("Empty array");

            int cols = jagged[0].Length;
            if (jagged.Any(row => row.Length != cols))
                throw new ArgumentException("Jagged array is not rectangular");

            data = new double[jagged.Length, cols];
            for (int i = 0; i < jagged.Length; i++)
                for (int j = 0; j < cols; j++)
                    data[i, j] = jagged[i][j];
        }

        public MyMatrix(string[] rows)
        {
            var parsed = rows
                .Select(r => r.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                              .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
                              .ToArray())
                .ToArray();

            int cols = parsed[0].Length;
            if (parsed.Any(r => r.Length != cols))
                throw new ArgumentException("Rows have different lengths");

            data = new double[parsed.Length, cols];
            for (int i = 0; i < parsed.Length; i++)
                for (int j = 0; j < cols; j++)
                    data[i, j] = parsed[i][j];
        }

        public MyMatrix(string input)
        {
            var rows = input.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(r => r.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                                          .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
                                          .ToArray())
                            .ToArray();

            int cols = rows[0].Length;
            if (rows.Any(r => r.Length != cols))
                throw new ArgumentException("Non-rectangular data");

            data = new double[rows.Length, cols];
            for (int i = 0; i < rows.Length; i++)
                for (int j = 0; j < cols; j++)
                    data[i, j] = rows[i][j];
        }
        public static MyMatrix FromConsole()
        {
            Console.WriteLine("Введіть матрицю (порожній рядок — кінець вводу):");

            List<string> rows = new List<string>();
            while (true)
            {
                string? line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) break;
                rows.Add(line);
            }

            return new MyMatrix(rows.ToArray());
        }


        public override string ToString()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    sb.Append(data[i, j].ToString(CultureInfo.InvariantCulture));
                    if (j < Width - 1)
                        sb.Append('\t');
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }

}
