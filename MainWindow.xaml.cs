using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace Task1
{
    public partial class MainWindow : Window
    {
        DispatcherTimer timer = new DispatcherTimer();
        ObservableCollection<Proc> processes = new ObservableCollection<Proc>();

        public MainWindow()
        {
            InitializeComponent();

            processGrid.ItemsSource = processes;

            timer.Interval = TimeSpan.FromSeconds(2);
            timer.Tick += (s, e) => LoadProcesses();
            timer.Start();

            LoadProcesses();
        }

        void LoadProcesses()
        {
            processes.Clear();

            foreach (var p in Process.GetProcesses().OrderBy(p => p.ProcessName))
            {
                try
                {
                    processes.Add(new Proc
                    {
                        Name = p.ProcessName,
                        StartTime = p.StartTime.ToString(),
                        Priority = p.BasePriority.ToString(),
                        State = p.Responding ? "Running" : "Not Responding"
                    });
                }
                catch
                {
                    processes.Add(new Proc
                    {
                        Name = p.ProcessName,
                        StartTime = "N/A",
                        Priority = p.BasePriority.ToString(),
                        State = "Unknown"
                    });
                }
            }
        }

        private void intervalBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (intervalBox.SelectedItem is System.Windows.Controls.ComboBoxItem item)
            {
                int sec = int.Parse(item.Content.ToString());
                timer.Interval = TimeSpan.FromSeconds(sec);
            }
        }

        private void Pause_Click(object sender, RoutedEventArgs e)
        {
            if (timer.IsEnabled)
                timer.Stop();
            else
                timer.Start();
        }

        private void Kill_Click(object sender, RoutedEventArgs e)
        {
            if (processGrid.SelectedItem is Proc proc)
            {
                var p = Process.GetProcessesByName(proc.Name).FirstOrDefault();
                if (p != null)
                {
                    p.Kill();
                    LoadProcesses();
                }
            }
        }

        private void Info_Click(object sender, RoutedEventArgs e)
        {
            if (processGrid.SelectedItem is Proc proc)
            {
                var p = Process.GetProcessesByName(proc.Name).FirstOrDefault();
                if (p != null)
                {
                    MessageBox.Show(
                        $"Name: {p.ProcessName}\n" +
                        $"ID: {p.Id}\n" +
                        $"Memory: {p.WorkingSet64 / 1024} KB"
                    );
                }
            }
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(pathBox.Text);
                LoadProcesses();
            }
            catch
            {
                MessageBox.Show("Error starting process");
            }
        }
    }

    public class Proc
    {
        public string Name { get; set; }
        public string StartTime { get; set; }
        public string Priority { get; set; }
        public string State { get; set; }
    }
}