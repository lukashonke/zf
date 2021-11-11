using System.Linq;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using QFSW.QC;

namespace Assets._ProjectGama.Scripts.Util
{
    public static class CheatUtils
    {
        [Command("setlevel")]
        public static void SetLevel(int level)
        {
            var selected = Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters();

            if (selected.Any())
            {
                foreach (Character character in selected)
                {
                    if (character.level < level)
                    {
                        for (int i = character.level; i <= level; i++)
                        {
                            character.LevelUp();
                        }
                    }
                }
            }
        }   
    }
}