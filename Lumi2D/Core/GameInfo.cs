using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Core
{
    /// <summary>
    /// Holds non window related game info
    /// </summary>
    public struct GameInfo
    {
        /// <summary>
        /// If to create an audio device.
        /// </summary>
        public bool EnableAudio = true;

        /*
         * Commented out until this exists.
        /// <summary>
        /// Whether to use the Lumi2D asset pipeline
        /// </summary>
        public bool UseAssetPipeline = true;
        */

        /// <summary>
        /// Creates a GameInfo with audio
        /// </summary>
        public GameInfo()
        {

        }

        /// <summary>
        /// Creates a game window with the provided options
        /// </summary>
        /// <param name="enableAudio"></param>
        public GameInfo(bool enableAudio)
        {
            EnableAudio = enableAudio;
        }
    }
}
