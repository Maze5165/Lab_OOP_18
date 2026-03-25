using System;
using System.Linq;
using System.Windows.Forms;

namespace Lab_OOP_18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            rtbOutput.Clear();

            try
            {
                double[] arr1 = txtArray1D.Text.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                                               .Select(double.Parse).ToArray();

                double minVal = arr1[0];
                for (int i = 1; i < arr1.Length; i++)
                {
                    if (arr1[i] < minVal) minVal = arr1[i];
                }

                int firstPos = -1;
                int secondPos = -1;
                for (int i = 0; i < arr1.Length; i++)
                {
                    if (arr1[i] > 0)
                    {
                        if (firstPos == -1) firstPos = i;
                        else if (secondPos == -1) { secondPos = i; break; }
                    }
                }

                double sum = 0;
                if (firstPos != -1 && secondPos != -1 && secondPos - firstPos > 1)
                {
                    for (int i = firstPos + 1; i < secondPos; i++)
                    {
                        sum += arr1[i];
                    }
                }

                double[] zeros = arr1.Where(x => x == 0).ToArray();
                double[] others = arr1.Where(x => x != 0).ToArray();
                double[] transformedArr = zeros.Concat(others).ToArray();

                rtbOutput.AppendText($"Мiнiмальний елемент: {minVal}\n");
                rtbOutput.AppendText($"Сума мiж 1-м та 2-м додатними: {sum}\n");
                rtbOutput.AppendText($"Перетворений масив: {string.Join(" ", transformedArr)}\n\n");

                string[] rows = txtArray2D.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                                               .Where(line => !string.IsNullOrWhiteSpace(line))
                                               .ToArray();

                int r = rows.Length;
                int c = rows[0].Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
                double[,] arr2 = new double[r, c];

                for (int i = 0; i < r; i++)
                {
                    string[] cols = rows[i].Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int j = 0; j < c; j++)
                    {
                        arr2[i, j] = double.Parse(cols[j]);
                    }
                }

                double bottomLeft = arr2[r - 1, 0];
                double bottomRight = arr2[r - 1, c - 1];
                double topRight = arr2[0, c - 1];

                string res1 = bottomLeft < bottomRight ? "Лiвий нижнiй" : (bottomRight < bottomLeft ? "Правий нижнiй" : "Рiвнi");
                string res2 = topRight < bottomLeft ? "Правий верхнiй" : (bottomLeft < topRight ? "Лiвий нижнiй" : "Рiвнi");

                rtbOutput.AppendText("Двовимiрний масив:\n");
                for (int i = 0; i < r; i++)
                {
                    for (int j = 0; j < c; j++)
                    {
                        rtbOutput.AppendText($"{arr2[i, j]}\t");
                    }
                    rtbOutput.AppendText("\n");
                }
                rtbOutput.AppendText($"\nМенший (нижнiй правий чи нижнiй лiвий): {res1}\n");
                rtbOutput.AppendText($"Менший (верхнiй правий чи нижнiй лiвий): {res2}\n");
            }
            catch
            {
                MessageBox.Show("Помилка вводу даних. Перевiрте, чи немає зайвих літер замість цифр.");
            }
        }
    }
}


