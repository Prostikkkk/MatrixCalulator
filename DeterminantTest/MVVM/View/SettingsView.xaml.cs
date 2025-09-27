using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
using MathNet.Numerics.Differentiation;
using NCalc;
namespace DeterminantTest.MVVM.View
{
    /// <summary>
    /// Interaction logic for SettingsView.xaml
    /// </summary>
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();
        }

        static Func<double, double> TransformToString(string enter)
        {

            return x =>
            {
                try
                {
                    NCalc.Expression expression = new NCalc.Expression(enter);
                    expression.Parameters["x"] = x;
                    return Convert.ToDouble(expression.Evaluate());
                }

                catch
                {
                    MessageBox.Show("The equation isnt correct ");
                    return 0;
                }
            };
        }

        static string ReplacePower(string input)
        {
            string pattern = @"(\([^()]+\)|[a-zA-Z0-9]+)\^(\([^()]+\)|[0-9]+)";
            while (Regex.IsMatch(input, pattern))
            {
                input = Regex.Replace(input, pattern, "Pow($1,$2)");
            }
            return input;
        }
        private void bCalulate_Click(object sender, RoutedEventArgs e)
        {
            string enter = tbEquation.Text.ToString();

            enter = ReplacePower(enter);
            if (!int.TryParse(tbIteration.Text, out int maxiter))
            {
                MessageBox.Show("Please enter number of iteration correctly!");
                return;
            }
            if(!double.TryParse(tbEpsilon.Text, out double esp))
            {
                MessageBox.Show("Please enter epsillon correctly!");
                return;
            }
            if(!double.TryParse(tbAnswer.Text, out double ApproximateAnswer))
            {
                MessageBox.Show("Please enter the approximate answer correctly!");
                return;
            }


            Func<double, double> f = TransformToString(enter);

            
            double dfx;
            double dx = ApproximateAnswer;
            
            var diff = new MathNet.Numerics.Differentiation.NumericalDerivative();
            for (int i = 0; i < maxiter; i++)
            {
                double fx = f(dx);
                dfx = diff.EvaluateDerivative(f, dx, 1);

                if (Math.Abs(dfx) < 1e-9)
                {
                    MessageBox.Show("Derivate is zero");
                    return;
                }

                double xNew = dx - fx / dfx;
                if (Math.Abs(xNew-dx) < esp)
                {
                    MessageBox.Show($"The answer is {xNew}");
                    return;
                }
                dx = xNew;
            }
            MessageBox.Show($"The approximate answer is{dx}");
        }
    }
}
