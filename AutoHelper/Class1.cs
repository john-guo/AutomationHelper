using FlaUI.Core.AutomationElements;
using FlaUI.UIA2;
using System.Diagnostics;
using System.Drawing;
using System.Text;

namespace AutoHelper
{
    public static class AutoHelper
    {
        public static string GetTips(IntPtr hwd, Point pos, bool enumerateAll = true)
        {
            try
            {
                using (var automation = new UIA2Automation())
                {
                    var w1 = automation.FromHandle(hwd);
                    if (w1 != null)
                    {
                        //var clientPoint = new Point(pos.X - w1.BoundingRectangle.Location.X, pos.Y - w1.BoundingRectangle.Location.Y);
                        var sb = new StringBuilder();
                        if (w1.Properties.Name.IsSupported)
                        {
                            sb.AppendLine($"Text: {w1.Properties.Name.ValueOrDefault}");
                        }
                        if (w1.Properties.AutomationId.IsSupported)
                        {
                            sb.AppendLine($"AId: {w1.Properties.AutomationId.ValueOrDefault}");
                        }
                        if (w1.Properties.ControlType.IsSupported)
                        {
                            sb.AppendLine($"Type: {w1.Properties.ControlType.ValueOrDefault}");
                        }
                        foreach (var e in w1.FindAllDescendants().Where(e => e.BoundingRectangle.Contains(pos)))
                        {
                            if (e.Properties.Name.IsSupported)
                            {
                                sb.AppendLine($"Text: {e.Properties.Name.ValueOrDefault}");
                            }
                            if (e.Properties.AutomationId.IsSupported)
                            {
                                sb.AppendLine($"AId: {e.Properties.AutomationId.ValueOrDefault}");
                            }
                            if (e.Properties.ControlType.IsSupported)
                            {
                                sb.AppendLine($"Type: {e.Properties.ControlType.ValueOrDefault}");

                                if (e.ControlType == FlaUI.Core.Definitions.ControlType.DataItem)
                                {
                                    var cell = e.AsGridCell();
                                    sb.AppendLine($"Value: {cell.Patterns.Value.PatternOrDefault?.Value}");
                                }
                            }
                            if (!enumerateAll)
                                break;
                        }
                        return sb.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
            }
            return "";
        }

        public static string Copy(IntPtr hwd)
        {
            try
            {
                using (var automation = new UIA2Automation())
                {
                    var w1 = automation.FromHandle(hwd);
                    if (w1 != null)
                    {
                        var sb = new StringBuilder();
                        if (w1.ControlType == FlaUI.Core.Definitions.ControlType.Table)
                        {
                            var grid = w1.AsGrid().Patterns.Grid.Pattern;
                            for (int i = 0; i < grid.RowCount; ++i)
                            {
                                string line = "";
                                for (int j = 0; j < grid.ColumnCount; ++j)
                                {
                                    line += grid.GetItem(i, j).AsGridCell().Patterns.Value.Pattern.Value + " ";
                                }
                                sb.AppendLine(line.TrimEnd());
                            }
                        }
                        else
                        {
                            if (w1.Properties.Name.IsSupported)
                            {
                                sb.AppendLine($"Text: {w1.Properties.Name.ValueOrDefault}");
                            }
                            if (w1.Properties.AutomationId.IsSupported)
                            {
                                sb.AppendLine($"AId: {w1.Properties.AutomationId.ValueOrDefault}");
                            }
                            if (w1.Properties.ControlType.IsSupported)
                            {
                                sb.AppendLine($"Type: {w1.Properties.ControlType.ValueOrDefault}");
                            }
                        }

                        return sb.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
            }
            return "";
        }
    }
}
