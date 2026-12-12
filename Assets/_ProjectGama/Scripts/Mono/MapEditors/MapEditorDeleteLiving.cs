using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using DarkTonic.MasterAudio;
using UnityEngine;
using Assets._ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public class MapEditorDeleteLiving
    {
        public static MapEditor MapEditor => Gamesystem.Instance.MapEditor;
        
        public static void Handle(Vector3 mousePositionWorld)
        {
            var colliders = Physics2D.OverlapCircleAll(mousePositionWorld, .3f);

            Gamesystem.Instance.MapEditor.UnmarkAll();

            bool deleted = false;

            foreach (Collider2D collider1 in colliders)
            {
                var entity = collider1.gameObject.GetEntity();

                if (entity is Character || entity is NaturalObject || entity is ZombieHole)
                {
                    if (GameInput.LeftButton.WasPressedThisFrame())
                    {
                        Gamesystem.Instance.MapEditor.UnmarkAll();
                        entity.DeleteMe();
                        deleted = true;
                    }
                    else
                    {
                        Gamesystem.Instance.MapEditor.Mark(entity.gameObject);                   
                    }
                }
            }

            if (deleted)
            {
                MasterAudio.PlaySound3DAtVector3AndForget(Gamesystem.References.deleteLivingSoundEffect, mousePositionWorld);
            }
        }
    }
}