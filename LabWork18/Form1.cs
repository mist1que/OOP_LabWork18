using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Lab18_Variant13
{
    public partial class Form1 : Form
    {
        private double[,] matrix;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSolveArray_Click(object sender, EventArgs e)
        {
            try
            {
                string input = txtArrayInput.Text.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    MessageBox.Show("Введіть елементи одновимірного масиву.");
                    return;
                }

                double[] arr = input
                    .Split(new char[] { ' ', ',', ';', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
                    .ToArray();

                if (arr.Length == 0)
                {
                    MessageBox.Show("Масив порожній.");
                    return;
                }

                double minAbsElement = arr[0];
                for (int i = 1; i < arr.Length; i++)
                {
                    if (Math.Abs(arr[i]) < Math.Abs(minAbsElement))
                        minAbsElement = arr[i];
                }

                int firstZeroIndex = -1;
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] == 0)
                    {
                        firstZeroIndex = i;
                        break;
                    }
                }

                double sumAbsAfterFirstZero = 0;
                if (firstZeroIndex != -1)
                {
                    for (int i = firstZeroIndex + 1; i < arr.Length; i++)
                    {
                        sumAbsAfterFirstZero += Math.Abs(arr[i]);
                    }
                }

                // Парні та непарні позиції: 1,2,3... (тобто індекс + 1)
                double[] evenPositions = arr.Where((x, index) => (index + 1) % 2 == 0).ToArray();
                double[] oddPositions = arr.Where((x, index) => (index + 1) % 2 != 0).ToArray();
                double[] transformed = evenPositions.Concat(oddPositions).ToArray();

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Початковий масив:");
                sb.AppendLine(string.Join(" ", arr.Select(x => x.ToString(CultureInfo.InvariantCulture))));
                sb.AppendLine();

                sb.AppendLine("Мінімальний за модулем елемент:");
                sb.AppendLine(minAbsElement.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine();

                sb.AppendLine("Сума модулів елементів після першого нуля:");
                sb.AppendLine(firstZeroIndex != -1
                    ? sumAbsAfterFirstZero.ToString(CultureInfo.InvariantCulture)
                    : "У масиві немає нуля");
                sb.AppendLine();

                sb.AppendLine("Перетворений масив:");
                sb.AppendLine(string.Join(" ", transformed.Select(x => x.ToString(CultureInfo.InvariantCulture))));

                txtArrayResult.Text = sb.ToString();
            }
            catch
            {
                MessageBox.Show("Помилка введення одновимірного масиву.");
            }
        }

        private void btnCreateMatrix_Click(object sender, EventArgs e)
        {
            try
            {
                int rows = int.Parse(txtRows.Text);
                int cols = int.Parse(txtCols.Text);

                if (rows <= 0 || cols <= 0)
                {
                    MessageBox.Show("Кількість рядків і стовпців повинна бути більшою за 0.");
                    return;
                }

                string input = txtMatrixInput.Text.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    MessageBox.Show("Введіть елементи двовимірного масиву.");
                    return;
                }

                double[] values = input
                    .Split(new char[] { ' ', ',', ';', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
                    .ToArray();

                if (values.Length != rows * cols)
                {
                    MessageBox.Show("Кількість введених елементів не відповідає розміру матриці.");
                    return;
                }

                matrix = new double[rows, cols];
                int k = 0;

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        matrix[i, j] = values[k++];
                    }
                }

                txtMatrixResult.Text = MatrixToString(matrix);
            }
            catch
            {
                MessageBox.Show("Помилка створення двовимірного масиву.");
            }
        }

        private void btnSumThirdColumn_Click(object sender, EventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Спочатку створіть двовимірний масив.");
                return;
            }

            if (matrix.GetLength(1) < 3)
            {
                MessageBox.Show("У масиві немає третього стовпця.");
                return;
            }

            try
            {
                int row1 = int.Parse(txtThirdColRow1.Text);
                int row2 = int.Parse(txtThirdColRow2.Text);

                if (row1 < 0 || row1 >= matrix.GetLength(0) ||
                    row2 < 0 || row2 >= matrix.GetLength(0))
                {
                    MessageBox.Show("Неправильні номери рядків.");
                    return;
                }

                double sum = matrix[row1, 2] + matrix[row2, 2];
                MessageBox.Show(
                    $"Сума елементів третього стовпця [{row1},2] і [{row2},2] = {sum.ToString(CultureInfo.InvariantCulture)}");
            }
            catch
            {
                MessageBox.Show("Помилка введення номерів рядків.");
            }
        }

        private void btnProductSecondRow_Click(object sender, EventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Спочатку створіть двовимірний масив.");
                return;
            }

            if (matrix.GetLength(0) < 2)
            {
                MessageBox.Show("У масиві немає другого рядка.");
                return;
            }

            try
            {
                int col1 = int.Parse(txtSecondRowCol1.Text);
                int col2 = int.Parse(txtSecondRowCol2.Text);

                if (col1 < 0 || col1 >= matrix.GetLength(1) ||
                    col2 < 0 || col2 >= matrix.GetLength(1))
                {
                    MessageBox.Show("Неправильні номери стовпців.");
                    return;
                }

                double product = matrix[1, col1] * matrix[1, col2];
                MessageBox.Show(
                    $"Добуток елементів другого рядка [1,{col1}] і [1,{col2}] = {product.ToString(CultureInfo.InvariantCulture)}");
            }
            catch
            {
                MessageBox.Show("Помилка введення номерів стовпців.");
            }
        }

        private string MatrixToString(double[,] arr)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Двовимірний масив:");

            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    sb.Append(arr[i, j].ToString(CultureInfo.InvariantCulture).PadRight(10));
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }
    }
}