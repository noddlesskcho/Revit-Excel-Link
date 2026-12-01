using System;
using System.Windows;
using RevitScheduleSync.App;
using RevitScheduleSync.UI.ViewModels;

namespace RevitScheduleSync.UI.Views
{
    public partial class ScheduleSyncWindow : Window
    {
        public ScheduleSyncWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            Icon = RibbonIcons.Create(32); // own icon: without it the window shows Revit's logo
            DataContext = viewModel;
            viewModel.RequestClose += OnRequestClose;
            Closed += (_, _) => viewModel.RequestClose -= OnRequestClose;
        }

        private void OnRequestClose(object? sender, EventArgs e) => Close();
    }
}
