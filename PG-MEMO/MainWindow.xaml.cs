using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.VisualBasic;
using PG_MEMO.Models;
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

namespace PG_MEMO
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            LoadData();

        }

        private void TopButton_Click(object sender, RoutedEventArgs e)//TopButton
        {
            topButton();

        }
        void topButton()
        {
            if (Topmost == false)
            {
                Topmost = true;
                But_Top.Content = "TOP:ON";
                But_Top.Background = (Brush)new BrushConverter().ConvertFrom("#FF80FFFF");
            }
            else
            {
                Topmost = false;
                But_Top.Content = " TOP:OFF";
                But_Top.Background = (Brush)new BrushConverter().ConvertFrom("#FFDDDDDD");

            }
        }
        private void ClearButton_Click(object sender, RoutedEventArgs e)//ClearButton
        {
            TextBox.Text=null;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)//SaveButton
        {
            SaveData();
            TextBox.Text = null;
            LoadData();


        }
        void SaveData()
        {
            string Info = TextBox.Text;
            if(string.IsNullOrWhiteSpace(Info))
            {
                System.Windows.MessageBox.Show("内容が見つかりませんでしたので，今回は何も保存しない", "NULL", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
                return;
            }
                DateTime now = DateTime.Now;

            Memo item = new Memo()
            {
                MemoDate=now,
                MemoInfo=Info
            };
            using (var context = new MemoContext())
            { 
                    context.Memos.Add(item);
                    context.SaveChanges();
                    System.Windows.MessageBox.Show("Success!", "追加", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        void SaveUpdate(Memo memo)
        {
            using var db = new MemoContext();
            var entity = db.Memos.FirstOrDefault(m => m.MemoId == memo.MemoId);

            if (entity != null)
            {
                entity.MemoInfo = memo.MemoInfo;
                entity.MemoDate = DateTime.Now;
                db.SaveChanges();
            }

            LoadData();
        }

        void LoadData() 
        {
            using var db = new MemoContext();
            DataGridList.ItemsSource = db.Memos.ToList();
        }

        void DataGridEdit_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            var memo = e.Row.Item as Memo;
            if (memo == null) return;
            //修改
            if (e.EditingElement is TextBox tb)
            {
                memo.MemoInfo = tb.Text;
            }

            if (string.IsNullOrWhiteSpace(memo.MemoInfo))
            {
                delectData();
                return;
            }
            SaveUpdate(memo); //MemoInfo is not NULL->Save

        }

        private void DataGridList_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete)
            {
                var memo = DataGridList.SelectedItem as Memo;
                if (memo != null)
                {
                    delectData();
                    e.Handled = true; 
                }
            }

        }
        
        void delectData()
        {
            var memo = DataGridList.SelectedItem as Memo;
            if (memo == null) return;

            var result = MessageBox.Show("削除確認", "確認", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (result != MessageBoxResult.OK) { return; }
            using var db = new MemoContext();
            var entity = db.Memos.FirstOrDefault(m => m.MemoId == memo.MemoId);
            if (entity != null)
            {
                db.Memos.Remove(entity);
                db.SaveChanges();
            }
            LoadData();
        }
    }
}