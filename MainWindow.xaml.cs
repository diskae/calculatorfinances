using Calculator.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Xml.Serialization;



namespace FinancialGoalsApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadGoals();
        }


        private void LoadGoals()
        {
            using (var ctx = new FinanceGoalsDBEntities())
            {
                var goals = ctx.Goals
                .OrderBy(g => g.Id)
                .ToList()
                .Select(g => new GoalDto
                {
                    Id = g.Id,
                    Title = g.Title,
                    TargetAmount = g.TargetAmount,
                    CurrentAmount = g.CurrentAmount,
                    Deadline = g.Deadline,
                    CreatedAt = g.CreatedAt
                })
                .ToList();


                dgGoals.ItemsSource = goals;
                tbStatus.Text = $"Загружено {goals.Count} целей";
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new AddEditGoalWindow();
            if (dlg.ShowDialog() == true)
            {
                using (var ctx = new FinanceGoalsDBEntities())
                {
                    var g = new Goals
                    {
                        Title = dlg.TitleValue,
                        TargetAmount = dlg.TargetValue,
                        CurrentAmount = dlg.CurrentValue,
                        Deadline = dlg.DeadlineValue
                    };
                    ctx.Goals.Add(g);
                    ctx.SaveChanges();
                }
                LoadGoals();
            }
        }

        private void btnEditProgress_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgGoals.SelectedItem as GoalDto;
            if (selected == null) { MessageBox.Show("Выберите цель"); return; }


            var input = Microsoft.VisualBasic.Interaction.InputBox("Введите новую текущую сумму:", "Редактировать прогресс", selected.CurrentAmount.ToString());
            if (decimal.TryParse(input, out decimal newCurrent))
            {
                using (var ctx = new FinanceGoalsDBEntities())
                {
                    var goal = ctx.Goals.Find(selected.Id);
                    if (goal != null)
                    {
                        goal.CurrentAmount = newCurrent;
                        ctx.SaveChanges();
                    }
                }
                LoadGoals();
            }
        }

        private void btnSaveJson_Click(object sender, RoutedEventArgs e)
        {
            var goals = dgGoals.ItemsSource as IEnumerable<GoalDto>;
            if (goals == null) return;


            var json = JsonConvert.SerializeObject(goals, Formatting.Indented);
            File.WriteAllText("goals_export.json", json);
            MessageBox.Show("Экспорт в goals_export.json выполнен");
        }


        private void btnLoadJson_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists("goals_export.json")) { MessageBox.Show("Файл не найден"); return; }
            var json = File.ReadAllText("goals_export.json");
            var goals = JsonConvert.DeserializeObject<List<GoalDto>>(json);


            using (var ctx = new FinanceGoalsDBEntities())
            {
                foreach (var g in ctx.Goals) ctx.Goals.Remove(g);
                ctx.SaveChanges();


                foreach (var gd in goals)
                {
                    var entity = new Goals
                    {
                        Title = gd.Title,
                        TargetAmount = gd.TargetAmount,
                        CurrentAmount = gd.CurrentAmount,
                        Deadline = gd.Deadline
                    };
                    ctx.Goals.Add(entity);
                }
                ctx.SaveChanges();
            }


            LoadGoals();
            MessageBox.Show("Данные загружены из goals_export.json");
        }

        private void btnApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            string filter = txtFilter.Text?.Trim();
            using (var ctx = new FinanceGoalsDBEntities())
            {
                var query = ctx.Goals.AsQueryable();
                if (!string.IsNullOrEmpty(filter)) query = query.Where(g => g.Title.Contains(filter));


                var list = query.ToList().Select(g => new GoalDto { Id = g.Id, Title = g.Title, TargetAmount = g.TargetAmount, CurrentAmount = g.CurrentAmount, Deadline = g.Deadline, CreatedAt = g.CreatedAt }).ToList();
                dgGoals.ItemsSource = list;
                tbStatus.Text = $"Отфильтровано: {list.Count} элементов";
            }
        }


        private void cbSort_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var sel = cbSort.SelectedItem as System.Windows.Controls.ComboBoxItem;
            if (sel == null) return;
            string content = sel.Content.ToString();
            using (var ctx = new FinanceGoalsDBEntities())
            {
                IQueryable<Goals> query = ctx.Goals;
                if (content.Contains("Дате")) query = query.OrderBy(g => g.Deadline);
                else if (content.Contains("прогресс")) query = query.OrderByDescending(g => g.CurrentAmount / g.TargetAmount);
                else query = query.OrderBy(g => g.Id);


                var list = query.ToList().Select(g => new GoalDto { Id = g.Id, Title = g.Title, TargetAmount = g.TargetAmount, CurrentAmount = g.CurrentAmount, Deadline = g.Deadline, CreatedAt = g.CreatedAt }).ToList();
                dgGoals.ItemsSource = list;
            }
        }
    }
}