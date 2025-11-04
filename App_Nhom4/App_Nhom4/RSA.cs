using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Numerics;
using System.IO;


namespace App_Nhom4
{
    public partial class RSA : Form
    {
        private BigInteger n, d, publicExponent;
        private BigInteger phi;
        private BigInteger p, q;
        public RSA()
        {
            InitializeComponent();
        }

        private void RSA_Load(object sender, EventArgs e)
        {

        }
        private void btn_encrypt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_messageInput.Text))
            {
                MessageBox.Show("Vui lòng nhập thông điệp cần mã hóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                StringBuilder encryptedMessage = new StringBuilder();

                // 1. Chuyển đổi thông điệp thành các mã ASCII
                foreach (char c in tb_messageInput.Text)
                {
                    BigInteger messageNumber = (BigInteger)c;  // Mã hóa ký tự thành số (ASCII)

                    // 2. Mã hóa số bằng RSA
                    BigInteger encryptedNumber = ModPow(messageNumber, publicExponent, n);

                    // Thêm vào chuỗi kết quả
                    encryptedMessage.Append(encryptedNumber.ToString() + " ");
                }

                // 3. Hiển thị kết quả mã hóa
                tb_ouputResult.Text = encryptedMessage.ToString();
                MessageBox.Show("Mã hóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mã hóa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Decrypt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_messageInput.Text))
            {
                MessageBox.Show("Vui lòng nhập thông điệp cần giải mã!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                StringBuilder decryptedMessage = new StringBuilder();
                string[] encryptedNumbers = tb_messageInput.Text.Trim().Split(' ');

                foreach (string encryptedNumberStr in encryptedNumbers)
                {
                    if (BigInteger.TryParse(encryptedNumberStr, out BigInteger encryptedNumber))
                    {
                        // 4. Giải mã số bằng RSA
                        BigInteger decryptedNumber = ModPow(encryptedNumber, d, n);

                        // Chuyển lại thành ký tự từ mã ASCII
                        decryptedMessage.Append((char)decryptedNumber);
                    }
                    else
                    {
                        MessageBox.Show("Dữ liệu nhập không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // 5. Hiển thị thông điệp đã giải mã
                tb_ouputResult.Text = decryptedMessage.ToString();
                MessageBox.Show("Giải mã thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi giải mã: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tb_inputp_TextChanged(object sender, EventArgs e)
        {

        }
        private void btn_calculateN_Click(object sender, EventArgs e)
        {
            if (!TryGetPQ()) return;

            n = p * q;
            tb_resultN.Text = n.ToString();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btn_find0_Click(object sender, EventArgs e)
        {
            if (!TryGetPQ()) return;

            phi = (p - 1) * (q - 1);
            tb_EulerResult.Text = phi.ToString();
            // Tạo danh sách tất cả các giá trị e hợp lệ
            List<BigInteger> possibleE = new List<BigInteger>();
            BigInteger res = 0;
            for (BigInteger i = 2; i < phi; i++)
            {
                if (GCD(i, phi) == 1)
                {
                    possibleE.Add(i);
                    res = i;
                }
            }
            // Chuyển danh sách các giá trị e thành chuỗi và hiển thị
            //   tb_ValuesOfE.Text = string.Join(", ", possibleE.Select(publicExponent => publicExponent.ToString()).ToArray());
            tb_ValuesOfE.Text = res.ToString();
        }

        private void btn_key_Click(object sender, EventArgs e)
        {
            if (!TryGetPQ()) return;
            // Kiểm tra giá trị e từ input
            if (!BigInteger.TryParse(txt_E.Text, out publicExponent) || publicExponent <= 1 || publicExponent >= phi)
            {
                MessageBox.Show("Giá trị e không hợp lệ! Phải thỏa mãn 1 < e < φ(n).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra GCD(e, φ(n)) = 1, nếu không thì không hợp lệ
            if (GCD(publicExponent, phi) != 1)
            {
                MessageBox.Show("Giá trị e không hợp lệ! Phải thỏa mãn GCD(e, φ(n)) = 1.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tính d từ e và φ(n) bằng nghịch đảo mô-đun
            d = ModInverse(publicExponent, phi);
            txt_d.Text = d.ToString();

            // Hiển thị khóa công khai và khóa riêng
            tb_ResultPuK.Text = $"({publicExponent}, {n})";
            tb_ResultPrK.Text = $"({d}, {n})";
        }
      
        private void btn_calculateD_Click(object sender, EventArgs e)
        {
            if (!TryGetPQ()) return;

            // Tính n và φ(n)
            n = p * q;
            BigInteger phi = (p - 1) * (q - 1);
            tb_EulerResult.Text = phi.ToString();

            // Kiểm tra giá trị e từ input và đảm bảo 1 < e < φ(n)
            if (!BigInteger.TryParse(txt_E.Text, out publicExponent) || publicExponent <= 1 || publicExponent >= phi)
            {
                MessageBox.Show("Giá trị e không hợp lệ! Phải thỏa mãn 1 < e < φ(n).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra GCD(e, φ(n)) = 1, nếu không thì không hợp lệ
            if (GCD(publicExponent, phi) != 1)
            {
                MessageBox.Show("Giá trị e không hợp lệ! Phải thỏa mãn GCD(e, φ(n)) = 1.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tính d từ e và φ(n) bằng nghịch đảo mô-đun
            d = ModInverse(publicExponent, phi);
            txt_d.Text = d.ToString();

            // Hiển thị khóa công khai và khóa riêng
            tb_ResultPuK.Text = $"({publicExponent}, {n})";
            tb_ResultPrK.Text = $"({d}, {n})";

           

        }
        private BigInteger ModPow(BigInteger baseVal, BigInteger exp, BigInteger mod)
        {
            BigInteger result = 1;
            baseVal = baseVal % mod; // Làm giảm baseVal nếu nó lớn hơn mod

            while (exp > 0)
            {
                if ((exp & 1) == 1)
                    result = (result * baseVal) % mod;

                exp >>= 1;
                baseVal = (baseVal * baseVal) % mod;
            }

            return result;
        }
        private bool IsPrime(BigInteger number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (BigInteger i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        private void Random_Click(object sender, EventArgs e)
        {
            Random rand = new Random();

            // Tạo các giá trị p và q là các số nguyên tố ngẫu nhiên
            p = GenerateRandomPrime(rand);
            q = GenerateRandomPrime(rand);

            // Tính n và φ(n)
            n = p * q;
            phi = (p - 1) * (q - 1);

            // Hiển thị các giá trị
            tb_inputp.Text = p.ToString();
            tb_inputq.Text = q.ToString();
            tb_resultN.Text = n.ToString();
            tb_EulerResult.Text = phi.ToString();

            // Tạo giá trị e ngẫu nhiên hợp lệ
            publicExponent = GenerateRandomE(phi);
            txt_E.Text = publicExponent.ToString();

            // Tính khóa riêng d
            d = ModInverse(publicExponent, phi);
            txt_d.Text = d.ToString();

            // Hiển thị khóa công khai và khóa riêng
            tb_ResultPuK.Text = $"({publicExponent}, {n})";
            tb_ResultPrK.Text = $"({d}, {n})";
        }

        private bool TryGetPQ()
        {
            if (string.IsNullOrWhiteSpace(tb_inputp.Text) || string.IsNullOrWhiteSpace(tb_inputq.Text))
            {
                MessageBox.Show("Vui lòng nhập giá trị p và q!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!BigInteger.TryParse(tb_inputp.Text, out p) || !BigInteger.TryParse(tb_inputq.Text, out q))
            {
                MessageBox.Show("Giá trị p và q phải là số nguyên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsPrime(p) || !IsPrime(q))
            {
                MessageBox.Show("Giá trị p và q phải là số nguyên tố!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private BigInteger GCD(BigInteger a, BigInteger b)
        {
            while (b != 0)
            {
                BigInteger temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        private void Reset_Click(object sender, EventArgs e)
        {
            tb_inputp.Clear();
            tb_inputq.Clear();
            tb_resultN.Clear();
            tb_EulerResult.Clear();
            tb_ValuesOfE.Clear();
            txt_E.Clear();
            txt_d.Clear();
            tb_ResultPuK.Clear();
            tb_ResultPrK.Clear();
            tb_ouputResult.Clear();
            p = q = n = phi = d = publicExponent = 0;
        }

        private void Import_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    if (File.Exists(filePath))  // Check if the file exists
                    {
                        try
                        {
                            // Đọc nội dung từ file
                            string fileContent = File.ReadAllText(filePath);
                            tb_messageInput.Text = fileContent;
                            MessageBox.Show("Đã nhập dữ liệu từ file!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Lỗi khi đọc file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("File không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Export_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string savePath = saveFileDialog.FileName;
                    if (!string.IsNullOrEmpty(savePath))  // Check if file path is not empty
                    {
                        try
                        {
                            // Lưu kết quả mã hóa vào file
                            string result = tb_ouputResult.Text;
                            File.WriteAllText(savePath, result);
                            MessageBox.Show("Đã xuất dữ liệu ra file!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Lỗi khi xuất file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Không chọn đường dẫn lưu file.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void tb_ValuesOfE_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private BigInteger ModInverse(BigInteger a, BigInteger m)
        {
            BigInteger m0 = m, t, q;
            BigInteger x0 = 0, x1 = 1;

            if (m == 1)
                return 0;

            while (a > 1)
            {
                q = a / m;
                t = m;
                m = a % m;
                a = t;
                t = x0;
                x0 = x1 - q * x0;
                x1 = t;
            }

            if (x1 < 0)
                x1 += m0;

            return x1;
        }
        private BigInteger GenerateRandomPrime(Random rand)
        {
            BigInteger prime;
            do
            {
                prime = rand.Next(100, 1000);  // Chọn ngẫu nhiên trong khoảng từ 100 đến 1000
            } while (!IsPrime(prime));

            return prime;
        }
        private BigInteger GenerateRandomE(BigInteger phi)
        {
            Random rand = new Random();
            BigInteger e;

            do
            {
                e = rand.Next(2, (int)phi); // Chọn ngẫu nhiên trong khoảng 2 đến phi
            } while (GCD(e, phi) != 1);

            return e;
        }
    }
}
