using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LinearSystemSolver
{
    // Class to represent fractions
    public class Fraction
    {
        public long Numerator { get; private set; }
        public long Denominator { get; private set; }

        public Fraction(long numerator, long denominator = 1)
        {
            if (denominator == 0)
                throw new ArgumentException("Denominator cannot be zero");

            // Simplify the fraction
            long gcd = GCD(Math.Abs(numerator), Math.Abs(denominator));
            Numerator = numerator / gcd;
            Denominator = denominator / gcd;

            // Always keep denominator positive
            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
        }

        // Create fraction from decimal number
        public static Fraction FromDouble(double value, long maxDenominator = 10000)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return new Fraction(0, 1);

            // Handle whole numbers
            if (Math.Abs(value - Math.Round(value)) < 1e-10)
                return new Fraction((long)Math.Round(value), 1);

            // Continued fraction algorithm
            bool negative = value < 0;
            value = Math.Abs(value);

            long wholePart = (long)value;
            double fractionalPart = value - wholePart;

            long numerator = 0;
            long denominator = 1;
            long previousNumerator = 1;
            long previousDenominator = 0;

            while (fractionalPart > 1e-10 && denominator < maxDenominator)
            {
                fractionalPart = 1.0 / fractionalPart;
                long digit = (long)fractionalPart;
                fractionalPart = fractionalPart - digit;

                long tempNumerator = numerator;
                long tempDenominator = denominator;

                numerator = digit * numerator + previousNumerator;
                denominator = digit * denominator + previousDenominator;

                previousNumerator = tempNumerator;
                previousDenominator = tempDenominator;

                if (denominator > maxDenominator)
                {
                    numerator = previousNumerator;
                    denominator = previousDenominator;
                    break;
                }
            }

            numerator += wholePart * denominator;
            if (negative) numerator = -numerator;

            return new Fraction(numerator, denominator);
        }

        // Calculate Greatest Common Divisor
        private static long GCD(long a, long b)
        {
            while (b != 0)
            {
                long temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // Fraction operations
        public static Fraction operator +(Fraction a, Fraction b)
        {
            return new Fraction(
                a.Numerator * b.Denominator + b.Numerator * a.Denominator,
                a.Denominator * b.Denominator
            );
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            return new Fraction(
                a.Numerator * b.Denominator - b.Numerator * a.Denominator,
                a.Denominator * b.Denominator
            );
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(
                a.Numerator * b.Numerator,
                a.Denominator * b.Denominator
            );
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            return new Fraction(
                a.Numerator * b.Denominator,
                a.Denominator * b.Numerator
            );
        }

        public static Fraction operator -(Fraction a)
        {
            return new Fraction(-a.Numerator, a.Denominator);
        }

        public double ToDouble()
        {
            return (double)Numerator / Denominator;
        }

        public override string ToString()
        {
            if (Denominator == 1)
                return Numerator.ToString();
            return $"{Numerator}/{Denominator}";
        }
    }

    public class Form1 : Form
    {
        private NumericUpDown numEquations;
        private NumericUpDown numVariables;
        private DataGridView coefficientsGrid;
        private TextBox resultsTextBox;
        private Button solveButton;
        private Button clearButton;
        private RadioButton rbGaussian;
        private RadioButton rbGaussJordan;
        private GroupBox methodGroup;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Linear System Solver - Fraction Mode";
            this.Size = new Size(900, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblEquations = new Label
            {
                Text = "Number of Equations:",
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblEquations);

            numEquations = new NumericUpDown
            {
                Location = new Point(180, 18),
                Minimum = 1,
                Maximum = 999,
                Value = 3,
                Width = 60
            };
            numEquations.ValueChanged += NumEquations_ValueChanged;
            this.Controls.Add(numEquations);

            Label lblVariables = new Label
            {
                Text = "Number of Variables:",
                Location = new Point(260, 20),
                AutoSize = true
            };
            this.Controls.Add(lblVariables);

            numVariables = new NumericUpDown
            {
                Location = new Point(420, 18),
                Minimum = 1,
                Maximum = 999,
                Value = 3,
                Width = 60
            };
            numVariables.ValueChanged += NumVariables_ValueChanged;
            this.Controls.Add(numVariables);

            methodGroup = new GroupBox
            {
                Text = "Solution Method",
                Location = new Point(20, 50),
                Size = new Size(450, 50)
            };

            rbGaussian = new RadioButton
            {
                Text = "Gaussian Elimination",
                Location = new Point(10, 20),
                AutoSize = true,
                Checked = true
            };
            methodGroup.Controls.Add(rbGaussian);

            rbGaussJordan = new RadioButton
            {
                Text = "Gaussian-Jordan Elimination",
                Location = new Point(200, 20),
                AutoSize = true
            };
            methodGroup.Controls.Add(rbGaussJordan);

            this.Controls.Add(methodGroup);

            Label lblInstructions = new Label
            {
                Text = "Enter coefficients and constants (last column is the constant term b):",
                Location = new Point(20, 110),
                AutoSize = true,
                Width = 500
            };
            this.Controls.Add(lblInstructions);

            coefficientsGrid = new DataGridView
            {
                Location = new Point(20, 140),
                Size = new Size(640, 200),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersWidth = 80
            };
            this.Controls.Add(coefficientsGrid);

            solveButton = new Button
            {
                Text = "Solve System",
                Location = new Point(20, 360),
                Size = new Size(120, 30),
                BackColor = Color.LightGreen
            };
            solveButton.Click += SolveButton_Click;
            this.Controls.Add(solveButton);

            clearButton = new Button
            {
                Text = "Clear",
                Location = new Point(150, 360),
                Size = new Size(120, 30),
                BackColor = Color.LightCoral
            };
            clearButton.Click += ClearButton_Click;
            this.Controls.Add(clearButton);

            Label lblResults = new Label
            {
                Text = "Solution Steps:",
                Location = new Point(20, 400),
                AutoSize = true
            };
            this.Controls.Add(lblResults);

            resultsTextBox = new TextBox
            {
                Location = new Point(120, 430),
                Size = new Size(1080, 600),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 15),
                ReadOnly = true
            };
            this.Controls.Add(resultsTextBox);

            SetupGrid();
        }

        private void NumEquations_ValueChanged(object sender, EventArgs e)
        {
            SetupGrid();
        }

        private void NumVariables_ValueChanged(object sender, EventArgs e)
        {
            SetupGrid();
        }

        private void SetupGrid()
        {
            int equations = (int)numEquations.Value;
            int variables = (int)numVariables.Value;
            coefficientsGrid.Columns.Clear();
            coefficientsGrid.Rows.Clear();

            for (int i = 0; i < variables; i++)
            {
                coefficientsGrid.Columns.Add($"x{i + 1}", $"x{i + 1}");
                coefficientsGrid.Columns[i].Width = 60;
            }

            coefficientsGrid.Columns.Add("b", "= b");
            coefficientsGrid.Columns[variables].Width = 60;

            for (int i = 0; i < equations; i++)
            {
                coefficientsGrid.Rows.Add();
                coefficientsGrid.Rows[i].HeaderCell.Value = $"Eq{i + 1}";
            }

            if (equations == 3 && variables == 3)
            {
                coefficientsGrid.Rows[0].SetValues(2, 1, -1, 8);
                coefficientsGrid.Rows[1].SetValues(-3, -1, 2, -11);
                coefficientsGrid.Rows[2].SetValues(-2, 1, 2, -3);
            }
        }

        private void SolveButton_Click(object sender, EventArgs e)
        {
            try
            {
                int m = (int)numEquations.Value;
                int n = (int)numVariables.Value;
                Fraction[,] augmented = new Fraction[m, n + 1];

                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j <= n; j++)
                    {
                        var cellValue = coefficientsGrid.Rows[i].Cells[j].Value;
                        if (cellValue == null || !double.TryParse(cellValue.ToString(), out double val))
                        {
                            MessageBox.Show($"Invalid value at row {i + 1}, column {j + 1}");
                            return;
                        }
                        augmented[i, j] = Fraction.FromDouble(val);
                    }
                }

                StringBuilder steps = new StringBuilder();
                ShowEquations(augmented, m, n, steps);

                Fraction[] solution;
                if (rbGaussian.Checked)
                {
                    solution = GaussianEliminationWithSteps(augmented, m, n, steps);
                }
                else
                {
                    solution = GaussJordanWithSteps(augmented, m, n, steps);
                }

                resultsTextBox.Text = steps.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            resultsTextBox.Clear();
            SetupGrid();
        }

        private void ShowEquations(Fraction[,] matrix, int m, int n, StringBuilder steps)
        {
            steps.AppendLine(new string('=', 60));
            steps.AppendLine("SYSTEM OF LINEAR EQUATIONS:");
            steps.AppendLine(new string('=', 60));

            for (int i = 0; i < m; i++)
            {
                StringBuilder equation = new StringBuilder();
                bool firstTerm = true;

                for (int j = 0; j < n; j++)
                {
                    Fraction coeff = matrix[i, j];
                    if (coeff.Numerator == 0) continue;

                    if (!firstTerm)
                    {
                        equation.Append(coeff.Numerator >= 0 ? " + " : " - ");
                        coeff = new Fraction(Math.Abs(coeff.Numerator), coeff.Denominator);
                    }
                    else if (coeff.Numerator < 0)
                    {
                        equation.Append("-");
                        coeff = new Fraction(Math.Abs(coeff.Numerator), coeff.Denominator);
                    }

                    if (coeff.Numerator != coeff.Denominator)
                    {
                        equation.Append(coeff);
                    }

                    equation.Append($"x{j + 1}");
                    firstTerm = false;
                }

                equation.Append($" = {matrix[i, n]}");
                steps.AppendLine($"Equation {i + 1}: {equation}");
            }
            steps.AppendLine();
        }

        private int FindBestPivot(Fraction[,] matrix, int col, int startRow, int m, int n)
        {
            int bestRow = -1;

            for (int i = startRow; i < m; i++)
            {
                if (matrix[i, col].Numerator == matrix[i, col].Denominator && matrix[i, col].Numerator != 0)
                {
                    bestRow = i;
                    break;
                }
            }

            if (bestRow == -1)
            {
                for (int i = startRow; i < m; i++)
                {
                    if (matrix[i, col].Numerator != 0)
                    {
                        bestRow = i;
                        break;
                    }
                }
            }

            return bestRow;
        }

        private void ShowRowOperation(Fraction[,] matrix, int targetRow, int pivotRow, Fraction factor, int n, StringBuilder steps)
        {
            steps.AppendLine($"\n   Calculating: R{targetRow + 1} = R{targetRow + 1} - ({factor}) × R{pivotRow + 1}");
            steps.AppendLine("   ────────────────────────────────────────────────────");

            StringBuilder oldRow = new StringBuilder($"   Old R{targetRow + 1}: [ ");
            for (int j = 0; j <= n; j++)
            {
                oldRow.Append($"{matrix[targetRow, j],10} ");
            }
            oldRow.Append("]");
            steps.AppendLine(oldRow.ToString());

            StringBuilder multiplyRow = new StringBuilder($"   ({factor})×R{pivotRow + 1}: [ ");
            for (int j = 0; j <= n; j++)
            {
                multiplyRow.Append($"{factor * matrix[pivotRow, j],10} ");
            }
            multiplyRow.Append("]");
            steps.AppendLine(multiplyRow.ToString());

            Fraction[] newValues = new Fraction[n + 1];
            for (int j = 0; j <= n; j++)
            {
                newValues[j] = matrix[targetRow, j] - factor * matrix[pivotRow, j];
            }

            StringBuilder newRow = new StringBuilder($"   New R{targetRow + 1}: [ ");
            for (int j = 0; j <= n; j++)
            {
                newRow.Append($"{newValues[j],10} ");
            }
            newRow.Append("]");
            steps.AppendLine(newRow.ToString());

            for (int j = 0; j <= n; j++)
            {
                matrix[targetRow, j] = newValues[j];
            }
        }

        private void ShowRowDivision(Fraction[,] matrix, int row, Fraction divisor, int n, StringBuilder steps)
        {
            steps.AppendLine($"\n   Calculating: R{row + 1} = R{row + 1} ÷ {divisor}");
            steps.AppendLine("   ────────────────────────────────────────────────────");

            StringBuilder oldRow = new StringBuilder($"   Old R{row + 1}: [ ");
            for (int j = 0; j <= n; j++)
            {
                oldRow.Append($"{matrix[row, j],10} ");
            }
            oldRow.Append("]");
            steps.AppendLine(oldRow.ToString());

            Fraction[] newValues = new Fraction[n + 1];
            for (int j = 0; j <= n; j++)
            {
                newValues[j] = matrix[row, j] / divisor;
            }

            StringBuilder newRow = new StringBuilder($"   New R{row + 1}: [ ");
            for (int j = 0; j <= n; j++)
            {
                newRow.Append($"{newValues[j],10} ");
            }
            newRow.Append("]");
            steps.AppendLine(newRow.ToString());

            for (int j = 0; j <= n; j++)
            {
                matrix[row, j] = newValues[j];
            }
        }

        private Fraction[] GaussianEliminationWithSteps(Fraction[,] matrix, int m, int n, StringBuilder steps)
        {
            steps.AppendLine(new string('=', 60));
            steps.AppendLine("METHOD: GAUSSIAN ELIMINATION");
            steps.AppendLine(new string('=', 60));
            PrintMatrix(matrix, m, n, "Initial Augmented Matrix [A|b]:", steps);

            steps.AppendLine("\n" + new string('=', 60));
            steps.AppendLine("FORWARD ELIMINATION");
            steps.AppendLine(new string('=', 60));

            int currentRow = 0;
            for (int col = 0; col < n && currentRow < m; col++)
            {
                steps.AppendLine($"\n>>> Working on Column {col + 1} <<<");

                int pivotRow = FindBestPivot(matrix, col, currentRow, m, n);

                if (pivotRow == -1)
                {
                    steps.AppendLine($"No pivot found in column {col + 1}, skipping.");
                    continue;
                }

                if (pivotRow != currentRow)
                {
                    for (int k = 0; k <= n; k++)
                    {
                        Fraction temp = matrix[currentRow, k];
                        matrix[currentRow, k] = matrix[pivotRow, k];
                        matrix[pivotRow, k] = temp;
                    }
                    PrintMatrix(matrix, m, n, $"Step: Swapped row {currentRow + 1} with row {pivotRow + 1}", steps);
                }

                Fraction pivot = matrix[currentRow, col];
                steps.AppendLine($"Pivot element: {pivot} at position ({currentRow + 1}, {col + 1})");

                if (pivot.Numerator != pivot.Denominator)
                {
                    ShowRowDivision(matrix, currentRow, pivot, n, steps);
                    PrintMatrix(matrix, m, n, $"Result after dividing row {currentRow + 1}:", steps);
                }

                for (int row = currentRow + 1; row < m; row++)
                {
                    if (matrix[row, col].Numerator != 0)
                    {
                        Fraction factor = matrix[row, col];
                        ShowRowOperation(matrix, row, currentRow, factor, n, steps);
                        PrintMatrix(matrix, m, n, $"Result after eliminating position ({row + 1}, {col + 1}):", steps);
                    }
                }

                currentRow++;
            }

            return CheckConsistency(matrix, m, n, steps);
        }

        private Fraction[] GaussJordanWithSteps(Fraction[,] matrix, int m, int n, StringBuilder steps)
        {
            steps.AppendLine(new string('=', 60));
            steps.AppendLine("METHOD: GAUSS-JORDAN ELIMINATION");
            steps.AppendLine(new string('=', 60));
            PrintMatrix(matrix, m, n, "Initial Augmented Matrix [A|b]:", steps);

            steps.AppendLine("\n" + new string('=', 60));
            steps.AppendLine("CREATING REDUCED ROW ECHELON FORM (RREF)");
            steps.AppendLine(new string('=', 60));

            int currentRow = 0;
            for (int col = 0; col < n && currentRow < m; col++)
            {
                steps.AppendLine($"\n>>> Working on Column {col + 1} <<<");

                int pivotRow = FindBestPivot(matrix, col, currentRow, m, n);

                if (pivotRow == -1)
                {
                    steps.AppendLine($"No pivot found in column {col + 1}, skipping.");
                    continue;
                }

                if (pivotRow != currentRow)
                {
                    for (int k = 0; k <= n; k++)
                    {
                        Fraction temp = matrix[currentRow, k];
                        matrix[currentRow, k] = matrix[pivotRow, k];
                        matrix[pivotRow, k] = temp;
                    }
                    PrintMatrix(matrix, m, n, $"Step: Swapped row {currentRow + 1} with row {pivotRow + 1}", steps);
                }

                Fraction pivot = matrix[currentRow, col];
                steps.AppendLine($"Pivot element: {pivot} at position ({currentRow + 1}, {col + 1})");

                if (pivot.Numerator != pivot.Denominator)
                {
                    ShowRowDivision(matrix, currentRow, pivot, n, steps);
                    PrintMatrix(matrix, m, n, $"Result after dividing row {currentRow + 1}:", steps);
                }

                for (int row = 0; row < m; row++)
                {
                    if (row != currentRow && matrix[row, col].Numerator != 0)
                    {
                        Fraction factor = matrix[row, col];
                        ShowRowOperation(matrix, row, currentRow, factor, n, steps);
                        PrintMatrix(matrix, m, n, $"Result after eliminating position ({row + 1}, {col + 1}):", steps);
                    }
                }

                currentRow++;
            }

            return CheckConsistency(matrix, m, n, steps);
        }

        private Fraction[] CheckConsistency(Fraction[,] matrix, int m, int n, StringBuilder steps)
        {
            for (int i = 0; i < m; i++)
            {
                bool allZero = true;
                for (int j = 0; j < n; j++)
                {
                    if (matrix[i, j].Numerator != 0)
                    {
                        allZero = false;
                        break;
                    }
                }

                if (allZero && matrix[i, n].Numerator != 0)
                {
                    ShowCurrentEquations(matrix, m, n, steps);
                    steps.AppendLine("\n" + new string('=', 60));
                    steps.AppendLine("RESULT: NO SOLUTION");
                    steps.AppendLine(new string('=', 60));
                    steps.AppendLine($"Row {i + 1} represents: 0 = {matrix[i, n]}");
                    steps.AppendLine("This is a CONTRADICTION!");
                    steps.AppendLine("The system is INCONSISTENT and has NO SOLUTION.");
                    return null;
                }
            }

            int rank = 0;
            for (int i = 0; i < m; i++)
            {
                bool hasNonZero = false;
                for (int j = 0; j < n; j++)
                {
                    if (matrix[i, j].Numerator != 0)
                    {
                        hasNonZero = true;
                        break;
                    }
                }
                if (hasNonZero) rank++;
            }

            if (rank < n)
            {
                ShowCurrentEquations(matrix, m, n, steps);
                steps.AppendLine("\n" + new string('=', 60));
                steps.AppendLine("RESULT: INFINITE SOLUTIONS");
                steps.AppendLine(new string('=', 60));
                steps.AppendLine($"The system has rank {rank} but {n} variables.");
                steps.AppendLine($"There are {n - rank} free variable(s).");
                steps.AppendLine("The system has INFINITELY MANY SOLUTIONS.");
                return null;
            }

            ShowCurrentEquations(matrix, m, n, steps);

            if (rbGaussJordan.Checked)
            {
                Fraction[] x = new Fraction[n];
                for (int i = 0; i < n; i++)
                {
                    x[i] = matrix[i, n];
                }

                steps.AppendLine("\n" + new string('=', 60));
                steps.AppendLine("FINAL SOLUTION:");
                steps.AppendLine(new string('=', 60));
                for (int i = 0; i < n; i++)
                {
                    steps.AppendLine($"x{i + 1} = {x[i]}");
                }
                return x;
            }
            else
            {
                return BackSubstitution(matrix, m, n, steps);
            }
        }

        private Fraction[] BackSubstitution(Fraction[,] matrix, int m, int n, StringBuilder steps)
        {
            steps.AppendLine("\n" + new string('=', 60));
            steps.AppendLine("BACK SUBSTITUTION");
            steps.AppendLine(new string('=', 60));

            Fraction[] x = new Fraction[n];
            for (int i = n - 1; i >= 0; i--)
            {
                x[i] = matrix[i, n];
                for (int j = i + 1; j < n; j++)
                {
                    x[i] = x[i] - matrix[i, j] * x[j];
                }

                steps.AppendLine($"\nSolving for x{i + 1}:");
                steps.AppendLine($"  x{i + 1} = {x[i]}");
            }

            steps.AppendLine("\n" + new string('=', 60));
            steps.AppendLine("FINAL SOLUTION:");
            steps.AppendLine(new string('=', 60));
            for (int i = 0; i < n; i++)
            {
                steps.AppendLine($"x{i + 1} = {x[i]}");
            }

            return x;
        }

        private void ShowCurrentEquations(Fraction[,] matrix, int m, int n, StringBuilder steps)
        {
            steps.AppendLine("\n" + new string('=', 60));
            steps.AppendLine("CURRENT SYSTEM OF EQUATIONS:");
            steps.AppendLine(new string('=', 60));

            for (int i = 0; i < m; i++)
            {
                StringBuilder equation = new StringBuilder();
                bool firstTerm = true;

                for (int j = 0; j < n; j++)
                {
                    Fraction coeff = matrix[i, j];
                    if (coeff.Numerator == 0) continue;

                    if (!firstTerm)
                    {
                        equation.Append(coeff.Numerator >= 0 ? " + " : " - ");
                        coeff = new Fraction(Math.Abs(coeff.Numerator), coeff.Denominator);
                    }
                    else if (coeff.Numerator < 0)
                    {
                        equation.Append("-");
                        coeff = new Fraction(Math.Abs(coeff.Numerator), coeff.Denominator);
                    }

                    if (coeff.Numerator != coeff.Denominator)
                    {
                        equation.Append(coeff);
                    }

                    equation.Append($"x{j + 1}");
                    firstTerm = false;
                }

                if (firstTerm)
                {
                    equation.Append("0");
                }

                equation.Append($" = {matrix[i, n]}");
                steps.AppendLine($"  {equation}");
            }
        }

        private void PrintMatrix(Fraction[,] matrix, int m, int n, string description, StringBuilder steps)
        {
            steps.AppendLine($"\n{description}");
            steps.AppendLine(new string('-', 60));
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j <= n; j++)
                {
                    steps.Append($"{matrix[i, j],10}");
                }
                steps.AppendLine();
            }
        }
    }
}