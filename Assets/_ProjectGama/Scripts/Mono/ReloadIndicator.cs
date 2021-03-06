using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class ReloadIndicator : MonoBehaviour
    {
        public ReloadState currentState = ReloadState.NotLoaded;
        public Sprite sprite;
        
        protected SpriteRenderer renderer;

        public void Awake()
        {
            renderer = GetComponent<SpriteRenderer>();
            
            Refresh();
        }

        public void UpdateState(ReloadState state)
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
                case ReloadState.NotLoaded:
                    this.renderer.sprite = Gamesystem.Instance.references.reloadIndicatorRed;
                    break;
                case ReloadState.Reloading:
                    this.renderer.sprite = Gamesystem.Instance.references.reloadIndicatorYellow;
                    break;
                case ReloadState.Reloaded:
                    this.renderer.sprite = Gamesystem.Instance.references.reloadIndicatorGreen;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        public enum ReloadState
        {
            NotLoaded,
            Reloading,
            Reloaded
        }
    }
}