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
using System.Windows.Shapes;

namespace FinancialGoalsApp
{
    public partial class AddEditGoalWindow : Window
    {
        public string TitleValue => txtTitle.Text;
        public decimal TargetValue => decimal.TryParse(txtTarget.Text, out var v) ? v : 0;
        public decimal CurrentValue => decimal.TryParse(txtCurrent.Text, out var v2) ? v2 : 0;
        public DateTime? DeadlineValue => dpDeadline.SelectedDate;


        public AddEditGoalWindow()
        {
            InitializeComponent();
        }


        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { MessageBox.Show("Введите название"); return; }
            DialogResult = true;
            Close();
        }


        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
