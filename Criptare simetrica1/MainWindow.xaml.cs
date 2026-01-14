using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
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

namespace Criptare_simetrica1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
            private string selectedFile;

            public MainWindow()
            {
                InitializeComponent();

                AlgorithmComboBox.ItemsSource = new string[]
                {
                "AES", "DES", "TripleDES", "Rijndael", "RC2"
                };
                AlgorithmComboBox.SelectedIndex = 0;

                CipherModeComboBox.ItemsSource = Enum.GetValues(typeof(CipherMode));
                CipherModeComboBox.SelectedItem = CipherMode.CBC;

                PaddingModeComboBox.ItemsSource = Enum.GetValues(typeof(PaddingMode));
                PaddingModeComboBox.SelectedItem = PaddingMode.PKCS7;
            }

            private void SelectFile_Click(object sender, RoutedEventArgs e)
            {
                OpenFileDialog dialog = new OpenFileDialog();
                if (dialog.ShowDialog() == true)
                {
                    selectedFile = dialog.FileName;
                    MessageBox.Show("Fișier selectat!");
                }
            }

            private async void Encrypt_Click(object sender, RoutedEventArgs e)
            {
                if (selectedFile == null) return;
                await ProcessFileAsync(true);
            }

            private async void Decrypt_Click(object sender, RoutedEventArgs e)
            {
                if (selectedFile == null) return;
                await ProcessFileAsync(false);
            }

            private async Task ProcessFileAsync(bool encrypt)
            {
                await Task.Run(() =>
                {
                    SymmetricAlgorithm algorithm = CreateAlgorithm();

                    algorithm.Mode = (CipherMode)CipherModeComboBox.SelectedItem;
                    algorithm.Padding = (PaddingMode)PaddingModeComboBox.SelectedItem;

                    byte[] key = Encoding.UTF8.GetBytes(KeyTextBox.Text);
                    Array.Resize(ref key, algorithm.KeySize / 8);
                    algorithm.Key = key;

                    algorithm.GenerateIV();

                    string outputFile = encrypt
                        ? selectedFile + ".enc"
                        : selectedFile.Replace(".enc", ".dec");

                    using (FileStream input = new FileStream(selectedFile, FileMode.Open))
                    using (FileStream output = new FileStream(outputFile, FileMode.Create))
                    {
                        if (encrypt)
                            output.Write(algorithm.IV, 0, algorithm.IV.Length);
                        else
                            input.Read(algorithm.IV, 0, algorithm.IV.Length);

                        ICryptoTransform transform = encrypt
                            ? algorithm.CreateEncryptor()
                            : algorithm.CreateDecryptor();

                        using (CryptoStream cryptoStream =
                            new CryptoStream(output, transform, CryptoStreamMode.Write))
                        {
                            input.CopyTo(cryptoStream);
                        }
                    }
                });

                MessageBox.Show(encrypt ? "Criptare finalizată!" : "Decriptare finalizată!");
            }

            private SymmetricAlgorithm CreateAlgorithm()
            {
                switch (AlgorithmComboBox.SelectedItem.ToString())
                {
                    case "AES": return Aes.Create();
                    case "DES": return DES.Create();
                    case "TripleDES": return TripleDES.Create();
                    case "Rijndael": return Rijndael.Create();
                    case "RC2": return RC2.Create();
                    default: return Aes.Create();
                }
            }
        }
    }


