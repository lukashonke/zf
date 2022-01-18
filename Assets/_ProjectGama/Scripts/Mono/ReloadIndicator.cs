using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class ReloadIndicator : MonoBehaviour
    {
        public TrapIndicatorState currentState = TrapIndicatorState.NotLoaded;
        public Sprite sprite;
        
        protected SpriteRenderer renderer;

        public void Awake()
        {
            renderer = GetComponent<SpriteRenderer>();
            
            Refresh();
        }

        public void UpdateState(TrapIndicatorState state)
        {
            this.currentState = state;

            Refresh();
        }

        public void DeleteMe()
        {
            Object.Destroy(this.gameObject);
        }

        public void UnhookPosition()
        {
            this.transform.parent = null;
        }

        private void Refresh()
        {
            if (renderer == null)
            {
                renderer = GetComponent<SpriteRenderer>();
            }
            
            switch (currentState)
            {
                case TrapIndicatorState.NotLoaded:
                    this.renderer.sprite = Gamesystem.Instance.references.reloadIndicatorRed;
                    break;
                case TrapIndicatorState.Reloading:
                    this.renderer.sprite = Gamesystem.Instance.references.reloadIndicatorYellow;
                    break;
                case TrapIndicatorState.Reloaded:
                    this.renderer.sprite = Gamesystem.Instance.references.reloadIndicatorGreen;
                    break;
                case TrapIndicatorState.Default:
                    this.renderer.sprite = Gamesystem.Instance.references.trapIndicatorDefault;
                    break;
                case TrapIndicatorState.Upgrade1:
                    this.renderer.sprite = Gamesystem.Instance.references.trapIndicatorUpgrade1;
                    break;
                case TrapIndicatorState.Upgrade2:
                    this.renderer.sprite = Gamesystem.Instance.references.trapIndicatorUpgrade2;
                    break;
                case TrapIndicatorState.Unknown:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        public enum TrapIndicatorState
        {
            Unknown,
            
            NotLoaded,
            Reloading,
            Reloaded,
            
            Default,
            Upgrade1,
            Upgrade2
        }
    }
}