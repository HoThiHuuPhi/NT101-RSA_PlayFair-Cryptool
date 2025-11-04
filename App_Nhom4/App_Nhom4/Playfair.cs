using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App_Nhom4
{
    public partial class Playfair : Form
    {
        public Playfair()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private string key;
        private char[,] matrix = new char[5, 5];
        private int matrixSize = 5;
        public void PlayfairCipher(string key)
        {
            this.key = key;
            matrixSize = key.Any(char.IsDigit) ? 6 : 5;
            GenerateMatrix();
        }
        public void GenerateMatrix()
        {
            string alphabet = (matrixSize == 6)
                ? "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
                : "ABCDEFGHIKLMNOPQRSTUVWXYZ";

            string keyString = new string(
                key.ToUpper()
                .Replace("J", matrixSize == 5 ? "I" : "J")
                .Where(char.IsLetterOrDigit)
                .ToArray()
            );

            StringBuilder combined = new StringBuilder();

            foreach (char c in keyString + alphabet)
            {
                if (!combined.ToString().Contains(c))
                {
                    combined.Append(c);
                }
            }

            matrix = new char[matrixSize, matrixSize];
            for (int i = 0; i < matrixSize * matrixSize; i++)
            {
                matrix[i / matrixSize, i % matrixSize] = combined[i];
            }
        }
        private (int row, int col) FindPosition(char ch)
        {
            for (int i = 0; i < matrixSize; i++)
                for (int j = 0; j < matrixSize; j++)
                    if (matrix[i, j] == ch)
                        return (i, j);
            return (-1, -1);
        }

        private string ProcessText(string input)
        {
            input = input.ToUpper().Replace("J", matrixSize == 5 ? "I" : "J");
            input = new string(input.Where(char.IsLetterOrDigit).ToArray());

            StringBuilder sb = new StringBuilder();
            int i = 0;
            while (i < input.Length)
            {
                char a = input[i];
                char b = (i + 1 < input.Length) ? input[i + 1] : 'X';

                if (a == b)
                {
                    sb.Append(a).Append('X');
                    i++;
                }
                else
                {
                    sb.Append(a).Append(b);
                    i += 2;
                }
            }

            if (sb.Length % 2 != 0)
                sb.Append('X');

            return sb.ToString();
        }
        public string Encrypt(string input)
        {
            StringBuilder result = new StringBuilder();
            string processedInput = ProcessText(input);

            for (int i = 0; i < processedInput.Length; i += 2)
            {
                char a = processedInput[i];
                char b = processedInput[i + 1];

                var (rowA, colA) = FindPosition(a);
                var (rowB, colB) = FindPosition(b);

                if (rowA == rowB)
                {
                    result.Append(matrix[rowA, (colA + 1) % matrixSize]);
                    result.Append(matrix[rowB, (colB + 1) % matrixSize]);
                }
                else if (colA == colB)
                {
                    result.Append(matrix[(rowA + 1) % matrixSize, colA]);
                    result.Append(matrix[(rowB + 1) % matrixSize, colB]);
                }
                else
                {
                    result.Append(matrix[rowA, colB]);
                    result.Append(matrix[rowB, colA]);
                }
            }

            return result.ToString();
        }

        public string Decrypt(string input)
        {
            StringBuilder result = new StringBuilder();
            input = input.ToUpper().Replace(" ","").Replace("J", matrixSize == 5 ? "I" : "J");
            if (input.Length % 2 != 0)
                input += 'X';
            for (int i = 0; i < input.Length; i += 2)
            {
                var (row1, col1) = FindPosition(input[i]);
                var (row2, col2) = FindPosition(input[i + 1]);

                if (row1 == -1 || row2 == -1)
                    throw new Exception("Ký tự không hợp lệ trong chuỗi mã hóa!");

                if (row1 == row2)
                {
                    result.Append(matrix[row1, (col1 + matrixSize - 1) % matrixSize]);
                    result.Append(matrix[row2, (col2 + matrixSize - 1) % matrixSize]);
                }
                else if (col1 == col2)
                {
                    result.Append(matrix[(row1 + matrixSize - 1) % matrixSize, col1]);
                    result.Append(matrix[(row2 + matrixSize - 1) % matrixSize, col2]);
                }
                else
                {
                    result.Append(matrix[row1, col2]);
                    result.Append(matrix[row2, col1]);
                }
            }

            string decrypted = result.ToString();
            return decrypted;
        }
        

        
        private void ShowMatrix(string fullKey)
        {
            txt_keybox.SelectAll();
            txt_keybox.SelectionAlignment = HorizontalAlignment.Center;
            txt_keybox.Clear();
            for (int i = 0; i < matrixSize; i++)
            {
                string line = "";
                for (int j = 0; j < matrixSize; j++)
                {
                    line += fullKey[i * matrixSize + j] + " ";
                }
                txt_keybox.AppendText(line.Trim() + Environment.NewLine);
            }
        }
        

        private void btn_read_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                try
                {
                    string fileContent = System.IO.File.ReadAllText(filePath);
                    rtb_input.Text = fileContent;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error reading file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_write_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;
                try
                {
                    System.IO.File.WriteAllText(filePath, rtb_output.Text);
                    MessageBox.Show("File saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txt_key_TextChanged_1(object sender, EventArgs e)
        {
            string key = txt_key.Text.ToUpper();
            matrixSize = key.Any(char.IsDigit) ? 6 : 5;

            string alphabet = (matrixSize == 6)
                ? "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
                : "ABCDEFGHIKLMNOPQRSTUVWXYZ";

            string fullKey = "";

            foreach (char c in key)
            {
                char ch = (matrixSize == 5 && c == 'J') ? 'I' : c;
                if (char.IsLetterOrDigit(ch) && !fullKey.Contains(ch))
                    fullKey += ch;
            }

            foreach (char c in alphabet)
            {
                if (!fullKey.Contains(c))
                    fullKey += c;
            }

            ShowMatrix(fullKey);
        }
        string FormatPairs(string text)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < text.Length; i += 2)
            {
                if (i + 1 < text.Length)
                    sb.Append(text[i]).Append(text[i + 1]).Append(" ");
                else
                    sb.Append(text[i]);
            }
            return sb.ToString().Trim();
        }
        private void btn_enc_Click_1(object sender, EventArgs e)
        {
            PlayfairCipher(txt_key.Text);
            string input = rtb_input.Text;
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Input is empty!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string encryptedText = Encrypt(input);
            rtb_output.Text = FormatPairs(encryptedText);
        }

        private void btn_dec_Click_1(object sender, EventArgs e)
        {
            PlayfairCipher(txt_key.Text);
            string input = rtb_input.Text;
            string decryptedText = Decrypt(input);
            rtb_output.Text = decryptedText;
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            rtb_input.Clear();
            rtb_output.Clear();
            txt_key.Clear();
            txt_keybox.Clear();
        }
    }
}
