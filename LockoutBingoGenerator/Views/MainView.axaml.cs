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
using Avalonia.Collections;
using System.Xml.Serialization;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.Templates;
using System.Linq;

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
            //TabItem newTab = new TabItem();
            //newTab.Header = selectedGame.Title;
            //newTab.Content = selectedGame;
            //GamesTabControl.Items.Add(newTab);
            GamesTabControl.Items.Add(selectedGame);
        }
    }
    private bool IsTabOpen(string tabName)
    {
        Debug.WriteLine("tab name: " + tabName);
        foreach(Game tab in GamesTabControl.Items.OfType<Game>())
        {
            Debug.WriteLine(tab.Title);
            if (tab.Title == tabName)
            {
                return true;
            }
            Debug.WriteLine(tab.Title);
        }
        return false;
    }
//  v===v===v===v===v Delete Game v===v===v===v===v
    private void DelGame_Button(object? sender, RoutedEventArgs e)
    {

    }

    // v===v===v===v===v===v Board Options v===v===v===v===v===v
    private void NewBoard_KeyDown(object? sender, KeyEventArgs e)
    {
        TextBox input = sender as TextBox;
        string newBoard = input.Text;
        if (sender is Control { DataContext: Game game })
        {
            if (e.Key == Key.Enter) { NewBoard_Add(newBoard, game, input); e.Handled = true; }
        }
        if (e.Key == Key.Escape) { NewBoard_Cancel(input); e.Handled = true; }
    }
    private void NewBoardAdd_Button(object sender, RoutedEventArgs args)
    {
        TextBox input = ((Button)sender).Tag as TextBox;
        string newBoard = input.Text;
        if (sender is Control { DataContext: Game game }) { NewBoard_Add(newBoard, game, input); }
        
    }
    private void NewBoardCancel_Button(object sender, RoutedEventArgs args)
    {
        TextBox input = ((Button)sender).Tag as TextBox;
        NewBoard_Cancel(input);
    }
    private void NewBoardCancel_CloseFlyout(object? sender, EventArgs args) 
    {
        Flyout flyout = (Flyout)sender;
        // check if sender is flyout
        //Check the content has a Control: stackpanel, grid, border, or something else of the sort
        //Check if the "Control" Has the tag relating to out Textbox, and name it "input"
        if(sender is Flyout { Content: Control{ Tag: TextBox input } })
        {
            NewBoard_Cancel(input);
        }

    }
//  v===v===v===v 
    private void NewBoard_Add(string newBoard, Game game, TextBox input)
    {
        game.Boards ??= new ObservableCollection<Board>();
        game.Boards.Add(new Board { Name = newBoard }); 
        input.Text = "";
        SaveData();
    }
    private void NewBoard_Cancel(TextBox input)
    {
        input.Text = "";
    }
}


