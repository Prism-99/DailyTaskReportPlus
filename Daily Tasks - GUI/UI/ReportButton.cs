using Microsoft.Xna.Framework.Graphics;
using StardewValley.Menus;


namespace DailyTasksReport.UI
{
    public class ReportButton : IClickableMenu
    {
        private readonly ModEntry _parent;
        private readonly Action<bool> _openReport;

        private string _hoverText = string.Empty;

        public ReportButton(ModEntry parent, Action<bool> openReport)
        {
            _parent = parent;
            _openReport = openReport;
            width = 45;
            height = 55;
            UpdatePosition();
        }

        public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
        {
            UpdatePosition();
        }

        private void UpdatePosition()
        {
            // Each screen owns its HUD menus, but SMAPI ticks run for every local player.
            // Use the current menu's UI coordinates when drawing and testing input.
            xPositionOnScreen = Math.Max(0, Game1.uiViewport.Width - 140);
            int top = Game1.player.questLog.Count > 0 ? 247 : 233;
            yPositionOnScreen = Math.Clamp(top, 0, Math.Max(0, Game1.uiViewport.Height - height));
        }

        public override bool isWithinBounds(int x, int y)
        {
            if (!_parent.Config.DisplayReportButton)
                return false;

            UpdatePosition();
            return base.isWithinBounds(x, y);
        }

        public override void draw(SpriteBatch b)
        {
            if (!_parent.Config.DisplayReportButton) return;

            UpdatePosition();
            var buttonRect = new Rectangle(xPositionOnScreen, yPositionOnScreen, width, height);
            var insideRect = new Rectangle(xPositionOnScreen + 2, yPositionOnScreen + 4, width - 3, height - 6);

            b.Draw(Game1.mouseCursors, buttonRect, new Rectangle(383, 493, 11, 14), Color.White);

            b.Draw(Game1.mouseCursors, insideRect, new Rectangle(5, 594, 10, 13), Color.NavajoWhite);

            if (_hoverText.Length > 0)
            {
                drawHoverText(b, _hoverText, Game1.dialogueFont);
                _hoverText = "";
            }
        }

        public override void performHoverAction(int x, int y)
        {
            var keybinding = _parent.Config.OpenReportKey != SButton.None ? $"({_parent.Config.OpenReportKey})" : "";
            _hoverText = $"Report {keybinding}";
        }

        public override void receiveLeftClick(int x, int y, bool playSound = true)
        {
            _openReport(false);
        }

        public override void receiveRightClick(int x, int y, bool playSound = true)
        {
        }
    }
}
