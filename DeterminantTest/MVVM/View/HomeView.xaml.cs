using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DeterminantTest.MVVM.View
{
    /// <summary>
    /// Interaction logic for HomeView.xaml
    /// </summary>
    public partial class HomeView : UserControl
    {
        public HomeView()
        {
            InitializeComponent();
        }
        private int matrixSize;
        private Grid matrixGrid;

        private void MatrixCreateButton(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(MatrixSizeContainer.Text, out matrixSize) || matrixSize <= 0)
            {
                MessageBox.Show("Inncoret Matrix Size");
                return;
            }


            if (matrixSize > 9)
            {
                MessageBox.Show("Too hight matrix size");

                return;
            }
            MatrixContainer.Children.Clear();
            matrixGrid = new Grid();

            for (int i = 0; i < matrixSize; i++)
            {
                matrixGrid.RowDefinitions.Add(new RowDefinition());
                matrixGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            for (int i = 0; i < matrixSize; i++)
            {
                for (int j = 0; j < matrixSize; j++)
                {
                    TextBox tb = new TextBox
                    {
                        Width = 60,
                        Height = 30,
                        Margin = new Thickness(2),
                        TextAlignment = TextAlignment.Center,
                        FontSize = 14,

                    };

                    Grid.SetRow(tb, i);
                    Grid.SetColumn(tb, j);
                    matrixGrid.Children.Add(tb);
                }
            }
            MatrixContainer.Children.Add(matrixGrid);
            ButtonCalculate.Visibility = Visibility.Visible;
        }

        private void ClickCalculateButton(object sender, RoutedEventArgs e)
        {
            double[,] matrix = new double[matrixSize, matrixSize];
            if (matrixSize == 0)
            {
                MessageBox.Show("Please enter the size of matrix");
                return;
            }
            foreach (var child in matrixGrid.Children)
            {
                if (child is TextBox tb)
                {
                    int row = Grid.GetRow(tb);
                    int column = Grid.GetColumn(tb);
                    if (string.IsNullOrEmpty(tb.Text))
                    {
                        tb.Text = "0";
                    }
                    if (!double.TryParse(tb.Text, out double value))
                    {
                        MessageBox.Show($"Not correct number in {row + 1} row , {column + 1} column ");
                        return;
                    }

                    matrix[row, column] = value;
                }
            }

            double answer = CalculateDeterminante(matrix);
            tbAnswer.Text = $"Answer: {answer}";
            tbAnswer.Visibility = Visibility.Visible;
        }


        private double CalculateDeterminante(double[,] matrix)
        {

            int n = matrix.GetLength(0);


            if (n == 1)
            {
                return matrix[0, 0];
            }

            if (n == 2)
            {
                return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];
            }

            double answer = 0;

            for (int i = 0; i < n; i++)
            {
                double[,] tempMatrix = new double[n - 1, n - 1];

                for (int j = 1; j < n; j++)
                {
                    int tempColumn = 0;
                    for (int k = 0; k < n; k++)
                    {
                        if (i == k) continue;
                        tempMatrix[j - 1, tempColumn] = matrix[j, k];
                        tempColumn++;
                    }
                }

                answer += Math.Pow(-1, i) * matrix[0, i] * CalculateDeterminante(tempMatrix);
            }
            return answer;
        }
    }
}
