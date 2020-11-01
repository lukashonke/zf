using System;
using Assets._ProjectGama.Scripts.Mono.Entities;

namespace Assets._ProjectGama.Scripts.Mono.Building
{
    public class ContextAction
    {
        public string Label;
        public Action<Entity> Action;

        public bool closeInfoWindowAfterClick;

        public string IconPath;
    }
}