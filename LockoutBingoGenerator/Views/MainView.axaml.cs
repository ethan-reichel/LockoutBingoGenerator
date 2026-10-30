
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
//  ============ Save and Load Data ============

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


//  ========== JSON class Structure ==========
    
}