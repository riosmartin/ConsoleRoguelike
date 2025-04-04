using SadConsole.UI.Controls;
using System.Runtime.Serialization;

namespace ConsoleRoguelike.Application.Shared
{
    public class ColoredLabel : ControlBase
    {
        /// <summary>
        /// The text to display on the label. The label size is set in the constructor and cannot be changed.
        /// </summary>
        private ColoredString _text;

        /// <summary>
        /// When <see langword="true"/>, shows an underline on the text.
        /// </summary>
        public bool ShowUnderline { get; set; }

        /// <summary>
        /// When <see langword="true"/>, shows a strikethrough on the text.
        /// </summary>
        public bool ShowStrikethrough { get; set; }

        /// <summary>
        /// Sets the horizontal alignment of the label. Defaults to <see cref="HorizontalAlignment.Left"/>.
        /// </summary>
        public HorizontalAlignment Alignment { get; set; }

        /// <summary>
        /// The decorator to use when the <see cref="ShowUnderline"/> is <see langword="true"/>.
        /// </summary>
        [DataMember]
        public CellDecorator DecoratorUnderline { get; set; }

        /// <summary>
        /// The decorator to use when the <see cref="ShowStrikethrough"/> is <see langword="true"/>.
        /// </summary>
        [DataMember]
        public CellDecorator DecoratorStrikethrough { get; set; }


        public ColoredString DisplayText
        {
            get => _text;
            set
            {
                _text = value;
                IsDirty = true;
            }
        }

        /// <summary>
        /// A control to display simple one-line text.
        /// </summary>
        /// <param name="displayText">The text to display. Sets the width based on the length.</param>
        public ColoredLabel(ColoredString displayText) : base(displayText.Length, 1)
        {
            _text = displayText;
            TabStop = false;
        }

        /// <summary>
        /// A control to display simple one-line text.
        /// </summary>
        /// <param name="length">The initial length of the label without any text.</param>
        public ColoredLabel(int length) : base(length, 1) => TabStop = false;

        /// <summary>
        /// Resizes the label but forces a height of 1.
        /// </summary>
        /// <param name="width">The width of the label.</param>
        /// <param name="height">Not used.</param>
        public override void Resize(int width, int height) =>
            base.Resize(width, 1);

        [OnDeserialized]
        private void AfterDeserialized(StreamingContext context)
        {
            TabStop = false;
            DetermineState();
            IsDirty = true;
        }

        public override void UpdateAndRedraw(TimeSpan time)
        {
            if (!IsDirty) return;

            switch (Alignment)
            {
                case HorizontalAlignment.Left:
                    Surface.Print(0, 0, DisplayText);
                    break;
                case HorizontalAlignment.Center:
                    Surface.Print(Width / 2 - DisplayText.Length / 2, 0, DisplayText);
                    break;
                case HorizontalAlignment.Right:
                    Surface.Print(Width - DisplayText.Length, 0, DisplayText);
                    break;
            }
                
            IsDirty = false;
        }
    }
}