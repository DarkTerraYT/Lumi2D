using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Core
{
    /// <summary>
    /// Stores options related to the GameWindow
    /// </summary>
    public struct GameWindowOptions
    {
        /// <summary>
        /// The game info
        /// </summary>
        public GameInfo GameInfo;
        /// <summary>
        /// The window info
        /// </summary>
        public WindowInfo WindowInfo;

        /// <summary>
        /// Creates an instance with the default Game and Window Info
        /// </summary>
        public GameWindowOptions()
        {
            GameInfo = new GameInfo();
            WindowInfo = new WindowInfo();
        }

        /// <summary>
        /// Creates an instance with the provided game and window info.
        /// </summary>
        public GameWindowOptions(GameInfo gameInfo, WindowInfo windowInfo)
        {
            GameInfo = gameInfo;
            WindowInfo = windowInfo;
        }
    }
}
