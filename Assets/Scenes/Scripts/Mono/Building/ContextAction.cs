using System;
using Assets.Scenes.Scripts.Mono.Entities;

namespace Assets.Scenes.Scripts.Mono.Building
{
    public class ContextAction
    {
        public string Label;
        public Action<Entity> Action;

        public bool closeInfoWindowAfterClick;

        public string IconPath;
    }
}