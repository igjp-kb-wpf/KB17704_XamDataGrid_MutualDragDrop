using KB17704_WpfApp1.Infrastructure;
using KB17704_WpfApp1.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace KB17704_WpfApp1;

internal class MainWindowViewModel : ObservableObject
{
    private ObservableCollection<Player> _allPlayers = new ObservableCollection<Player>();
    public ObservableCollection<Player> AllPlayers
    {
        get => _allPlayers;
        set => SetProperty(ref _allPlayers, value);
    }

    private ObservableCollection<Player> _selectedPlayers = new ObservableCollection<Player>();
    public ObservableCollection<Player> SelectedPlayers
    {
        get => _selectedPlayers;
        set => SetProperty(ref _selectedPlayers, value);
    }

    public MainWindowViewModel()
    {
        // 名前生成用
        string[] lastNames = { "高橋", "伊藤", "渡辺", "小林", "加藤", "木村", "斎藤", "清水", "山崎", "阿部", "森", "岡田", "長谷川", "石井", "前田" };
        string[] firstNames = { "大輔", "剛士", "拓海", "健介", "直樹", "裕太", "竜馬", "慎太郎", "陽介", "勇気", "哲也", "和真", "俊介", "康平", "達也" };

        // 基本の15ポジション
        string[] basicPositions = { "PR", "HO", "PR", "LO", "LO", "FL", "FL", "No.8", "SH", "SO", "WTB", "CTB", "CTB", "WTB", "FB" };

        Random rand = new();

        // 2. 50人分生成
        var playerList = Enumerable.Range(1, 50).Select(i =>
        {
            // 名前をランダムに生成（名字 + 名前）
            var fullName = $"{lastNames[rand.Next(lastNames.Length)]} {firstNames[rand.Next(firstNames.Length)]}";

            // ポジション
            var pos = i switch
            {
                <= 45 => basicPositions[(i - 1) / 3],
                _ => "Squad"
            };

            return new Player
            {
                RegistrationNo = i switch
                {
                    <= 45 => ((i - 1) / 3 + 1) * 100 + i, // 1～15を3人ずつ割り当て
                    _ => 10000 + i
                },
                Name = fullName,
                Position = pos
            };
        });

        _allPlayers = new ObservableCollection<Player>(playerList);
    }
}
