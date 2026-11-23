using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace LockoutBingoGenerator.Models;

//StorageData
//1:M Game
//    1:M Board
//      Goals      
//        Tokens

//  ========== JSON class Structure ==========
public class Game
{
    public string Title { get; set; }
    public ObservableCollection<Board> Boards { get; set; } = new();
}
public class Board
{    public string Name { get; set; }
    public ObservableCollection<Goal> Goals { get; set; } = new();
}
public class Goal
{
    public string Goal_Text { get; set; }
    public ObservableCollection<Token> Tokens { get; set; } = new();
}
public class Token
{
    public string Name { get; set; }
    public string Type { get; set; }
    public ObservableCollection<object> Values { get; set; } = new();
}   
public class StorageData
{
    public ObservableCollection<Game> Games { get; set; } = new();
}

