namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public class MapEditorEscapeButton
    {
        public static MapEditor MapEditor => Gamesystem.Instance.MapEditor;

        public static void OnClick()
        {
            MapEditor.CloseActiveMenu(true);
            MapEditor.DeletePlaceholders();
            MapEditor.isDragging = false;
            MapEditor.isDeleteDragging = false;
        }
    }
}