using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;

namespace LockoutBingoGenerator.Models;

//StorageData
//1:M Game
//    1:M Board
//      Goals      
//        Tokens

//  ========== JSON class Structure ==========

public partial class StorageData : ObservableObject
{

    
    public ObservableCollection<Game> Games { get; set; } = new();

    [JsonIgnore]
    public Game ViewedGame { get; set; }

    [JsonIgnore]
    public DataGridCollectionView SortedGames { get; private set; }

    public StorageData()
    {
        SortedGames = new DataGridCollectionView(Games);
        SortedGames.SortDescriptions.Add(DataGridComparerSortDescription.FromPath("Title"));
        //SortedGames.Remove(SelectedGame);
    }
    public void FilterGames(string filter) 
    {
        if (filter == null)
        {
            SortedGames.Filter = null;
            return;
        }
        if (filter.Trim().Length == 0)
        {
            SortedGames.Filter = null;
            return;
        }
        SortedGames.Filter = showngames => ((Game)showngames).Title.Contains(filter,StringComparison.OrdinalIgnoreCase);
    }
}
public partial class Game : ObservableObject
{
    public string Title { get; set; }
    public ObservableCollection<Board> Boards { get; set; } = new();

    [JsonIgnore]
    public Board SelectedBoard { get; set; }

    public void SelectBoard(Board newBoard)
    {
        SelectedBoard = newBoard;
    }

    [JsonIgnore]// Sorted View
    public DataGridCollectionView SortedBoards { get; private set; }

    public Game()
    {
        SortedBoards = new DataGridCollectionView(Boards);  
        SortedBoards.SortDescriptions.Add(DataGridComparerSortDescription.FromPath("Name"));
    }
}
public partial class Board : ObservableObject
{
    public string Name { get; set; }
    public ObservableCollection<Goal> Goals { get; set; } = new();

}
public partial class Goal : ObservableObject
{
    public string Goal_Text { get; set; }
    public ObservableCollection<Token> Tokens { get; set; } = new();
}
public partial class Token : ObservableObject
{
    public string Name { get; set; }
    public string Type { get; set; }
    public ObservableCollection<object> Values { get; set; } = new();
}   

