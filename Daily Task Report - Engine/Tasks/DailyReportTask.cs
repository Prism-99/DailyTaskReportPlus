using DailyTasksReport.TaskEngines;
using Microsoft.Xna.Framework.Graphics;

namespace DailyTasksReport.Tasks
{
    public abstract class DailyReportTask
    {

        internal TaskEngine _Engine;
        internal static TaskReportConfig _config;

        //public bool Enabled;
        internal static readonly Dictionary<int, string> ObjectsNames = new Dictionary<int, string>();
        protected bool Enabled = true;
        public string TaskClass { get { return _Engine.TaskClass; } }
        public string TaskSubClass { get { return _Engine.TaskSubClass; } }
        protected void FirstScan() { _Engine.FirstScan(); }

        public virtual void Clear() { _Engine.Clear(); }

        public abstract string GeneralInfo(out int usedLines);
        public abstract string DetailedInfo(out int usedLines, out bool skipNextPage);

        public void FinishedReport() { _Engine.FinishedReport(); }
        public void OnDayStarted()
        {
            Clear();
            FirstScan();
        }
        
        public virtual void Draw(SpriteBatch b)
        {
        }

        // Task positions are already relative to the current player's world viewport.
        // Convert both the frame and its contents to that player's effective HUD scale.
        private static Rectangle DrawBubbleFrame(SpriteBatch b, Vector2 position, bool paired)
        {
            int height = Game1.tileSize * 3 / 4;
            int width = paired ? Game1.tileSize : height;
            position.X -= (width - height) / 2f; // Keep the same center when a second icon appears.

            Vector2 origin = Utility.ModifyCoordinatesForUIScale(position);
            Vector2 size = Utility.ModifyCoordinatesForUIScale(new Vector2(width, height));
            if (!paired && _config.BounceBubbles)
                origin.Y += 4f * (float)Math.Round(Math.Sin(Game1.currentGameTime.TotalGameTime.TotalMilliseconds / 250.0), 2);

            var frame = new Rectangle((int)MathF.Round(origin.X), (int)MathF.Round(origin.Y),
                (int)MathF.Round(size.X), (int)MathF.Round(size.Y));
            b.Draw(Game1.mouseCursors, frame, new Rectangle(141, 465, 20, 24), Color.White * 0.75f);

            int iconSize = frame.Height / 2;
            int rowWidth = paired ? 2 * iconSize : iconSize;
            return new Rectangle(frame.X + (frame.Width - rowWidth) / 2, frame.Y + frame.Height / 6,
                iconSize, iconSize);
        }

        protected static void DrawBubble(SpriteBatch b, Texture2D texture, Rectangle sourceRectangle,
            Vector2 destinationPosition)
        {
            Rectangle icon = DrawBubbleFrame(b, destinationPosition, paired: false);
            b.Draw(texture, icon, sourceRectangle, Color.White);
        }

        protected static void DrawBubble2Icons(SpriteBatch b, Texture2D texture1, Rectangle sourceRectangle1,
            Texture2D texture2, Rectangle sourceRectangle2, Vector2 destinationPosition)
        {
            Rectangle icon = DrawBubbleFrame(b, destinationPosition, paired: true);
            b.Draw(texture1, icon, sourceRectangle1, Color.White);
            icon.Offset(icon.Width, 0);
            b.Draw(texture2, icon, sourceRectangle2, Color.White);
        }
    }
}
