using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Collections.Generic;
using System.Windows;
using System.IO;
using System.Linq;

namespace CopyFileOnly
{
    public partial class MainWindow : Window
    {
        private string sourceFolder = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void FolderList_DragOver(object sender, System.Windows.DragEventArgs e)
        {
            if (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop))
                e.Effects = System.Windows.DragDropEffects.Copy;
            else
                e.Effects = System.Windows.DragDropEffects.None;

            e.Handled = true;
        }

        private void FolderList_Drop(object sender, System.Windows.DragEventArgs e)
        {
            if (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop))
            {
                string[] paths = (string[])e.Data.GetData(System.Windows.DataFormats.FileDrop);

                foreach (var path in paths)
                {
                    if (Directory.Exists(path) && !FolderListBox.Items.Contains(path))
                    {
                        FolderListBox.Items.Add(path);
                    }
                }
            }
        }
        private void BtnSelectSource_Click(object sender, RoutedEventArgs e)
        {
            using var dialog = new FolderBrowserDialog();
            dialog.Description = "請選擇來源資料夾";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                sourceFolder = dialog.SelectedPath;
                System.Windows.MessageBox.Show($"來源資料夾已選擇：\n{sourceFolder}");
            }
        }

        private void BtnSync_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(sourceFolder) || !Directory.Exists(sourceFolder))
            {
                System.Windows.MessageBox.Show("請先選擇來源資料夾！");
                return;
            }

            if (FolderListBox.Items.Count == 0)
            {
                System.Windows.MessageBox.Show("請拖曳一個或多個目標資料夾！");
                return;
            }

            foreach (string target in FolderListBox.Items)
            {
                try
                {
                    // 1. 清空
                    foreach (var file in Directory.GetFiles(target)) File.Delete(file);
                    foreach (var dir in Directory.GetDirectories(target)) Directory.Delete(dir, true);

                    // 2. 複製
                    CopyAll(sourceFolder, target);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"處理資料夾 {target} 發生錯誤：{ex.Message}");
                }
            }

            System.Windows.MessageBox.Show("同步完成！");
        }

        private void CopyAll(string sourcePath, string targetPath)
        {
            foreach (string dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
            {
                Directory.CreateDirectory(dirPath.Replace(sourcePath, targetPath));
            }

            foreach (string filePath in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
            {
                string targetFile = filePath.Replace(sourcePath, targetPath);
                File.Copy(filePath, targetFile, true);
            }
        }
    }
}