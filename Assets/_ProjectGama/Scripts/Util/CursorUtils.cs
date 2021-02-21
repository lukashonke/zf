using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Util
{
    public static class CursorUtils
    {
        public static void SetCursor(this CorsorType cursorType)
        {
            switch (cursorType)
            {
                case CorsorType.Normal:
                    Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
                    break;
                case CorsorType.Delete:
                    Cursor.SetCursor(Gamesystem.Instance.references.deleteCursor, Vector2.zero, CursorMode.Auto);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(cursorType), cursorType, null);
            }
        }
    }
}
