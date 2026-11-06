
using Avalonia;
using Avalonia.Controls;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System;
using Newtonsoft.Json;
using System.Diagnostics;
using LockoutBingoGenerator.Models;
using Avalonia.Interactivity;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using System.Xml.Serialization;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.Templates;

namespace LockoutBingoGenerator.Views;

public partial class MainView : UserControl
{
    private StorageData _data;
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "BingoStorage.json");
    public MainView()
    {
        InitializeComponent();
        LoadData();
        GamesList.ItemsSource = _data.Games;
        
    }
//  v============v Save and Load Data v============v

    private void LoadData()
    {
        if (File.Exists(_filePath))
        {
            string json = File.ReadAllText(_filePath);
            _data = JsonConvert.DeserializeObject<StorageData>(json);
        }
        else
        {
            _data = new StorageData { Games = new ObservableCollection<Game>() };
        }
    }

    private void SaveData()
    {
        if(_data == null)
        {
            Debug.Assert(true, "Data is Null");
            return;
        }
        string json = JsonConvert.SerializeObject(_data,Formatting.Indented);
        File.WriteAllText(_filePath, json);
    }

    // v==========v Add new game Flyout Functions v==========v

    private void NewGame_Add()
    {
        string inputText = NewGameInput.Text;
        if(inputText == null)
        {
            ShowWarning("Field is empty", NewGameInput);
        }
        else
        {
            if (IsUniqueGame(NewGameInput.Text))
            {
                _data.Games.Add(new Game { Title = NewGameInput.Text });
                SaveData();
                NewGameInput.Text = "";
            }
            else
            {
                ShowWarning("Game already exists", NewGameInput);
            }
        }
    }
    private void NewGame_Cancel()
    {
        NewGameInput.Text = null;
    }
    private void NewGame_KeyDown(object? sender, KeyEventArgs e)
    {
        if(e.Key == Key.Enter){ NewGame_Add(); e.Handled = true; }
        if(e.Key == Key.Escape){ NewGame_Cancel(); e.Handled = true; }
    }    
    private void NewGameAdd_Button(object sender, RoutedEventArgs args) => NewGame_Add();

    private void NewGameCancel_Button(object sender, RoutedEventArgs args) => NewGame_Cancel();
    private void NewGameCancel_CloseFlyout(object? sender, EventArgs args) => NewGame_Cancel();

// v==============v Check for duplicates v==============v
    private bool IsUniqueGame(string newInput)
    {
        foreach (Game game in _data.Games)
            if (game.Title == newInput)
                return false;
        return true;
    }
   
// v=========v Warnings v=========v

    private void ShowWarning(string message, Control element)
    {
        var warning = new Flyout
        {
            Placement = PlacementMode.Right,
            Content = new TextBlock { Text = message, Foreground = Brushes.White },
            
        };
        warning.FlyoutPresenterClasses.Add("warning");      
        warning.ShowAt(element);
        //now to make a timer
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        timer.Tick += (s, e) => { warning.Hide(); timer.Stop(); };
        timer.Start();
    }

// v===============v Deselect v===============v

    private void Deselect_Game(object? sender, PointerPressedEventArgs e){ DeselectListItem(sender, GamesList); }
    private void Deselect_Board(object? sender, PointerPressedEventArgs e)
    {
        MenuItem clickedItem = sender as MenuItem;
        if (clickedItem == null)
        {

        }
    }
    private void Deselect_Goal(object? sender, PointerPressedEventArgs e)
    {
        MenuItem clickedItem = sender as MenuItem;
        if (clickedItem == null)
        {

        }
    }
    private void DeselectListItem(object? sender, ListBox list)
    {
        MenuItem clickedItem = sender as MenuItem;
        if (clickedItem == null)
        {
            list.SelectedItem = null;
        }
    }
// v===v===v===v===v===v===v===v Context Menu v===v===v===v===v===v===v===v
// v===v===v===v===v Open New Tab v===v===v===v===v

    private void OpenTab_DoublePress(object? sender, RoutedEventArgs e)
    {
        Debug.WriteLine("Double Clicked");

        if (GamesList.SelectedItem is Game game)
        {
            OpenNewTab(game);
        }
    }
    private void OpenTab_ContextMenu(object? sender, RoutedEventArgs e)
    {
        Debug.WriteLine("Right-Click Menu");

        MenuItem selectedGame = sender as MenuItem;
        Game game = selectedGame.Tag as Game;
        OpenNewTab(game);
    }
    private void OpenNewTab(Game selectedGame)
    {
        if (IsTabOpen(selectedGame.Title))
        {
            Debug.WriteLine("Tab was apparently open I guess");
            return;
        }
        else
        {
            Debug.WriteLine("Trying to Open new Tab");
            MainTabControl.Items.Add(selectedGame);
        }
    }
    private bool IsTabOpen(string tabName)
    {
        foreach(TabItem tab in MainTabControl.Items)
        {
            if(tab.Header.ToString() == tabName)
            {
                return true;
            }
        }
        return false;
    }
// v===v===v===v===v Delete Game v===v===v===v===v
    private void DelGame_Button(object? sender, RoutedEventArgs e)
    {

    }

}