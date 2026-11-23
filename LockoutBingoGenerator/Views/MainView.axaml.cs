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

    // v==========v==========v==========v Add New Game Options v==========v==========v==========v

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
                _data.Games.Add(new Game { Title = NewGameInput.Text, Boards = new ObservableCollection<Board>() });
                SaveData();
                NewGameInput.Text = "";
                ((Flyout)New_Game_Button.Flyout).Hide();

            }
            else
            {
                ShowWarning("Game already exists", NewGameInput);
            }
        }
    }
    
    private void NewGame_KeyDown(object? sender, KeyEventArgs e)
    {
        if(e.Key == Key.Enter){ NewGame_Add(); e.Handled = true; }
        if(e.Key == Key.Escape){ NewGame_CloseFlyout(); e.Handled = true; }
    }    
    private void NewGameAdd_Button(object sender, RoutedEventArgs args) => NewGame_Add();

    private void NewGameCancel_Button(object sender, RoutedEventArgs args) => NewGame_CloseFlyout();
    private void NewGameCancel_CloseFlyout(object? sender, EventArgs args) => NewGame_CloseFlyout();
    private void NewGame_CloseFlyout()
    {
        NewGameInput.Text = "";
        ((Flyout)New_Game_Button.Flyout).Hide();
    }

//  v===v===v===v===v===v===v===v===v Delete Game v===v===v===v===v===v===v===v===v
    private void DelGame_ContextMenu(object sender, RoutedEventArgs e)
    {
        MenuItem game = sender as MenuItem;
        Game gameDel = game.Tag as Game;
        DeletionWarning(gameDel);
    }
    private void DelGame_Button(object sender, RoutedEventArgs e)
    {
        Button game = sender as Button;
        Game gameDel = game.Tag as Game;
        DeletionWarning(gameDel);
    }

    // v=====v=====v=====v=====v=====v=====v=====v=====v Add Board v=====v=====v=====v=====v=====v=====v=====v=====v
    private void NewBoard_KeyDown(object? sender, KeyEventArgs e)
    {
        TextBox input = sender as TextBox;
        string newBoard = input.Text;
        if (sender is Control { DataContext: Game game })
        {
            if (e.Key == Key.Enter) { NewBoard_Add(newBoard, game, input); e.Handled = true; }
        }
        if (e.Key == Key.Escape) { NewBoard_CloseFlyout(input); e.Handled = true; }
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
        NewBoard_CloseFlyout(input);
    }
    private void NewBoardCancel_CloseFlyout(object? sender, EventArgs args) 
    {
        Flyout flyout = (Flyout)sender;
        // check if sender is flyout
        //Check the content has a Control: stackpanel, grid, border, or something else of the sort
        //Check if the "Control" Has the tag relating to out Textbox, and name it "input"
        if(sender is Flyout { Content: Control{ Tag: TextBox input } })
        {
            NewBoard_CloseFlyout(input);
        }

    }
    private void NewBoard_Add(string newBoard, Game game, TextBox input)
    {
        game.Boards ??= new ObservableCollection<Board>();
        game.Boards.Add(new Board { Name = newBoard }); 
        SaveData();
        NewBoard_CloseFlyout(input);
    }
    private void NewBoard_CloseFlyout(TextBox input)
    {
        input.Text = "";
        ((Button)input.Tag).Flyout.Hide();
    }


// v==============v Check for duplicates v==============v
    private bool IsUniqueGame(string newInput)
    {
        foreach (Game game in _data.Games)
            if (game.Title == newInput)
                return false;
        return true;
    }
// v==========v Close Tab v==========v
    private void CloseTab(string TabName)
    {
        Game tabToClose = null;
        foreach(Game tab in GamesTabControl.Items.OfType<Game>())
        {
            if(tab.Title == TabName)
            {
                tabToClose = tab;
                break;
            }
        }
        if(tabToClose != null)
        {
            GamesTabControl.Items.Remove(tabToClose);
        }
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

    private void DeletionWarning(object toDelete)
    {
        string toDel_Named = "";
        string toDel_Box = "";
        switch (toDelete)
        {           
            case Game game: //If we are deleting a game from the Games List
                toDel_Named = game.Title;
                toDel_Box = "Games";
                break;
            case Board board:
                toDel_Named = board.Name;
                toDel_Box = "";
                break;
        }
        Popup_Warning_Text.Text = "Are you sure you want to delete\n";
        Popup_Warning_Text.Text += toDel_Named + " from " + toDel_Box + "?"; 
        Popup_Warning_Text2.Text = "This will remove " + toDel_Named + "\n";
        Popup_Warning_Text2.Text += "and ALL of it's data!";
        Confirm_Delete.Tag = toDelete;
        Alert_Popup.IsOpen = true;

    }
    // Delete Warning Popup Buttons

    private void Confirm_Deletion(object sender, RoutedEventArgs e)
    {
        object objToDel = ((Control)sender).Tag;
        switch (objToDel)
        {
            case Game game:
                if (IsTabOpen(game.Title)) CloseTab(game.Title);
                _data.Games.Remove(game);
                Debug.WriteLine(game.Title);
                break;
            case Board board:

                break;
        }
        SaveData();
        ResetPopup();
    }
    private void Cancel_Deletion(object sender, RoutedEventArgs e) => ResetPopup();
    private void Popup_Closed(object sender, EventArgs e) => ResetPopup();
    private void ResetPopup()
    {
        Alert_Popup.IsOpen = false;
        Popup_Warning_Text.Text = "";
        Confirm_Delete.Tag = null;
    }
    // v===============v===============v Deselect v===============v===============v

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
            return;
        }
        else
        {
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


// v===v===v===v===v===v Board Options v===v===v===v===v===v
    
}


