using System;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Handles all turn based events
/// For MVP:
/// -TileSelectionChanged : Event to update the tile highlight
/// -GameEnded : Event to update when the game has finished
/// -TurnSwitched : Event to update when a turn has ended
/// -CharacterDamaged : Event to update when a playerCharacter has received damage
/// -Also contains the event args for the above events 
/// </summary>
public class TurnManagerEvents : MonoBehaviour
    {
        public static TurnManagerEvents instance;
        public event EventHandler<TileDirectionArgs> TileSelectionChanged;
        public event EventHandler<GameStringArgs> GameEnded;
        public event EventHandler<GameStringArgs> TurnSwitched;
        public event EventHandler<CharacterHealthArgs> CharacterDamaged;
        
        private void Awake()
        {
            instance = this;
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

        public virtual void OnCharacterDamaged(int index, float hpPercentage)
        {
            CharacterDamaged?.Invoke(this, new CharacterHealthArgs(index, hpPercentage));
        }
    }
    
    public class CharacterHealthArgs : EventArgs
    {
        public readonly int index;
        public readonly float hpPercentage;

        public CharacterHealthArgs(int index, float hpPercentage)
        {
            this.index = index;
            this.hpPercentage = hpPercentage;
        }
    }

    public class GameStringArgs : EventArgs
    {
        public readonly string stringValue;
        public readonly int counter;

        public GameStringArgs(string stringValue, int counter)
        {
            this.stringValue = stringValue;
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

