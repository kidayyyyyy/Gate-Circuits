using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    /// <summary>
    /// Provides a binary signal, 1 (high voltage) or 0 (low voltage)
    /// This is for logic gates to perform logical operation
    /// Input sources only have 1 pin which is the output pin
    /// </summary>
    
    internal class InputSource : Gate
    {
        // Stores the binary value of the input source
        private bool _isHighVoltage;
     
        // Stores the appearance of the input source for different states
        private Brush _selectedColour = Brushes.Red;
        private Brush _unselectedColour = Brushes.DarkGray;
        private Pen _outlineColour = new Pen(Color.Black, 1);

        // Allow read and write for the binary signal
        public bool IsHighVoltage {  get { return _isHighVoltage; } set { _isHighVoltage = value; } }

        /// <summary>
        /// Initialise the input source with an off binary signal as default
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public InputSource(int x, int y) : base(x,y)
        {
            IsHighVoltage = false;

            // Default dimensions
            Width = 40;
            Height = 40;
            Gap = 15;

            // Add an output pin
            PinsList.Add(new Pin(this, false, 30));

            // Allow the user to move once created 
            MoveTo(x, y);
        }

        /// <summary>
        /// Will display the current state of the input source based on its selection state and binary signal
        /// </summary>
        /// <param name="paper">The graphic to draw with</param>
        /// Will have to override since there is no image for input sources and will draw using brushes
        public override void Draw(Graphics paper)
        {
            // Used to store the binary signal in text
            string stateText = IsHighVoltage ? "1" : "0";

            // Draw the output pin
            PinsList[0].Draw(paper);

            // Check if selected first and toggle the binary signal if selected 
            if (Selected)
            {
                paper.FillRectangle(_selectedColour, Left, Top, Width, Height);
                ToggleVoltage();
            } else
            {
                // If not selected then display the input source using colour based on the current binary signal
                paper.FillRectangle(_unselectedColour, Left, Top, Width, Height);
            }

            // Draw outline for better contrast
            paper.DrawRectangle(_outlineColour, Left, Top, Width, Height);
            // Display the binary signal in text on the left side of the input source
            paper.DrawString(stateText, _textFont, Brushes.Black, Left - 25, Top + 11);
        }

        /// <summary>
        /// Used to move the input source with its ouput pin
        /// </summary>
        /// <param name="x">The X position to move to</param>
        /// <param name="y">The Y position to move to</param>
        public override void MoveTo(int x, int y)
        {
            base.MoveTo(x, y);

            // Move pin too
            PinsList[0].X = x + Width + Gap;
            PinsList[0].Y = y + Height / 2;
        }

        /// <summary>
        /// Toggles high voltage 
        /// </summary>
        public void ToggleVoltage()
        {
            IsHighVoltage = !IsHighVoltage;
        }

        /// <summary>
        /// Will be the output based on if it is on or off
        /// </summary>
        /// <returns>The high voltage bool value</returns>
        public override bool Evaluate()
        {
            return IsHighVoltage;
        }

        /// <summary>
        /// Clones the input source at at offset along with its selection state and voltage state
        /// </summary>
        /// <returns>A cloned input source at a slight offset and selected if the original was selected</returns>
        public override Gate Clone()
        {
            // Create a new InputSource at a slightly offset position
            InputSource clone = new InputSource(_left + 20, _top + 20);

            // Copy the voltage state
            clone.IsHighVoltage = this.IsHighVoltage;

            // Copy the selection state
            clone.Selected = this.Selected;

            return clone;
        }
    }
}
