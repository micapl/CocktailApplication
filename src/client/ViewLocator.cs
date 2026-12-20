using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using client.ViewModels.SettingsViewModels;
using client.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace client
{
    public class ViewLocator : IDataTemplate
    {
        public Control? Build(object? data)
        {
            if (data is null)
                return null;

            if (data is SettingsViewModel)
                return new SettingsView();

            // Get the view model type name
            var vmName = data.GetType().FullName!;

            // Map ViewModel naming convention to View (e.g. client.ViewModels.BarViewModel -> client.Views.BarView)
            var viewName = vmName
                .Replace(".ViewModels.", ".Views.", StringComparison.Ordinal)
                .Replace("ViewModel", "View", StringComparison.Ordinal);

            var type = Type.GetType(viewName);

            // Also check Views.HomeViews for views organized under Views/HomeViews
            if (type is null && viewName.StartsWith("client.Views.", StringComparison.Ordinal) && !viewName.StartsWith("client.Views.HomeViews.", StringComparison.Ordinal))
            {
                var homeViewName = viewName.Replace("client.Views.", "client.Views.HomeViews.", StringComparison.Ordinal);
                type = Type.GetType(homeViewName);
            }

            // Also check Views.SettingsViews for views organized under Views/SettingsViews
            if (type is null && viewName.StartsWith("client.Views.", StringComparison.Ordinal) && !viewName.StartsWith("client.Views.SettingsViews.", StringComparison.Ordinal))
            {
                var settingsViewName = viewName.Replace("client.Views.", "client.Views.SettingsViews.", StringComparison.Ordinal);
                type = Type.GetType(settingsViewName);
            }

            if (type != null)
            {
                return (Control)Activator.CreateInstance(type)!;
            }

            // Show a clear fallback message if no matching view is found
            return new TextBlock
            {
                Text = $"View not found for: {viewName}",
                Foreground = Avalonia.Media.Brushes.Red
            };
        }

        public bool Match(object? data)
        {
            return data is ObservableObject;
        }
    }
}