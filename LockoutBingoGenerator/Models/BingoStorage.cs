using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace LockoutBingoGenerator.Models;

//  ========== JSON class Structure ==========
public class Game
{
    public string Title { get; set; }
    public ObservableCollection<Board> Boards { get; set; }
    public ObservableCollection<Goal> Goals { get; set; }
}
public class Board
{
    public string Name { get; set; }
}
public class Goal
{
    public int ID { get; set; }
    public string Goal_Text { get; set; }
    public ObservableCollection<int> Boards { get; set; }
    public ObservableCollection<Token> Tokens { get; set; }
}
public class Token
{
    public string Name { get; set; }
    public string Type { get; set; }
    public ObservableCollection<BoardValues> Board_Values { get; set; }
}
public class BoardValues
{
    public int Board { get; set; }
    public ObservableCollection<object> Values { get; set; }

}
public class StorageData
{
    public ObservableCollection<Game> Games { get; set; }
}

