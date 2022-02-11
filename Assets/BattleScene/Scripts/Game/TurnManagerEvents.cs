using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BattleScene.Scripts
{
    public class TurnManagerEvents : MonoBehaviour
    {
        public static TurnManagerEvents Instance;
        public event EventHandler<TileDirectionArgs> TileSelectionChanged;
        public event EventHandler<GameStringArgs> GameEnded;
        public event EventHandler<GameStringArgs> TurnSwitched;
        
        private void Awake()
        {
            Instance = this;
        }
        
        public void OnTileSelectionChanged(List<Vector3> directions)
        {
            TileSelectionChanged?.Invoke(this, new TileDirectionArgs(directions));
        }

        public void OnGameEnded(string winner, int counter)
        {
            GameEnded?.Invoke(this, new GameStringArgs(winner, counter));
        }

        public void OnTurnSwitched(string turn, int counter)
        {
            TurnSwitched?.Invoke(this, new GameStringArgs(turn,counter));
        }
    }

    public class GameStringArgs : EventArgs
    {
        public readonly string StringValue;
        public int counter;

        public GameStringArgs(string stringValue, int counter)
        {
            StringValue = stringValue;
            this.counter = counter;
        }
    }
    public class TileDirectionArgs : EventArgs
    {
        public List<Vector3> PossibleDirections { get; }

        public TileDirectionArgs(List<Vector3> directions)
        {
            PossibleDirections = directions;
        }
    }
}
