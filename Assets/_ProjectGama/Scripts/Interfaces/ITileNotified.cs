using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Interfaces
{
    public interface ITileNotified
    {
        void NotifyCharacterTileEnter(Character character);
        
        void NotifyCharacterTileLeave(Character character);
    }
}