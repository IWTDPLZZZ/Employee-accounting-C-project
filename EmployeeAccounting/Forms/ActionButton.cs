namespace EmployeeAccounting.Forms;

internal static class ActionButton
{
    public static void Setup(Button button, string glyph, string caption, string description, ToolTip tips)
    {
        button.Text = "  " + caption;
        button.Image = CreateGlyph(glyph);
        button.TextImageRelation = TextImageRelation.ImageBeforeText;
        button.ImageAlign = ContentAlignment.MiddleLeft;
        button.TextAlign = ContentAlignment.MiddleRight;
        tips.SetToolTip(button, description);
    }

    private static Bitmap CreateGlyph(string glyph)
    {
        var image = new Bitmap(16, 16);
        using var graphics = Graphics.FromImage(image);
        graphics.Clear(Color.Transparent);
        using var font = new Font("Segoe UI", 9F, FontStyle.Bold);
        graphics.DrawString(glyph, font, Brushes.DimGray, new PointF(-1, -1));
        return image;
    }
}
