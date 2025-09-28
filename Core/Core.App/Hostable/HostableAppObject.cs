//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Threading.Tasks;
using System;

namespace Purrleo.Core.App.Hostable
{
    /// <summary>
    /// Implements the Hostable App functionality.
    /// </summary>
    public abstract class HostableAppObject : AppObject
    {

        #region contructors

        /// <summary>
        /// Initializes a new instance of the HostableAppObject class.
        /// </summary>
        /// <param name="config">ResourceProvider Implementation</param>
        public HostableAppObject(HostableAppConfig config) : base(config) { }

        #endregion

        #region members

        /// <summary>
        /// Active Flag
        /// </summary>
        private bool _active;

        /// <summary>
        /// Lock object for thread control
        /// </summary>
        private object _hostLock = new object();

        /// <summary>
        /// Gets or sets the Active State
        /// </summary>
        public virtual bool Active
        {
            get
            {
                return _active;
            }
            protected set
            {
                _active = value;
            }
        }

        /// <summary>
        /// When was the application started, null if not started.
        /// </summary>
        public DateTime? Started { get; protected set; }

        /// <summary>
        /// When was the application stopped, null if not stopped.
        /// </summary>
        public DateTime? Stopped { get; protected set; }

        #endregion

        #region sync methods

        /// <summary>
        /// Run the application. Used by the default framework's <b>Program.Main(string[] args)</b> call.
        /// This call will block the calling thread until the application is terminated.
        /// </summary>
        public void StartHost()
        {
            lock (_hostLock)
            {
                if (Active)
                {
                    return;
                }
                Active = true;
            }
            StartHostInternal();
        }

        /// <summary>
        /// Internal logic for <see cref="StartHost"/>
        /// </summary>
        protected abstract void StartHostInternal();

        #endregion

        #region async methods

        /// <summary>
        /// Dispose of the application.
        /// </summary>
        public async Task DisposeAsync()
        {
            await StopHostAsync();
            await DisposeAsyncInternal();
        }

        /// <summary>
        /// Internal logic for <see cref="DisposeAsync"/>
        /// </summary>
        protected abstract Task DisposeAsyncInternal();

        /// <summary>
        /// Start hosting the application.
        /// </summary>
        public async Task StartHostAsync()
        {
            lock (_hostLock)
            {
                if (Active)
                {
                    return;
                }
                Active = true;
            }
            await StartHostAsyncInternal();
        }

        /// <summary>
        /// Internal logic for <see cref="StartHostAsync"/>
        /// </summary>
        protected abstract Task StartHostAsyncInternal();

        /// <summary>
        /// Stop hosting the application.
        /// </summary>
        public async Task StopHostAsync()
        {
            lock (_hostLock)
            {
                if (!Active)
                {
                    return;
                }
                Active = false;
            }
            await StopHostAsyncInternal();
        }

        /// <summary>
        /// Internal logic for <see cref="StopHostAsync"/>
        /// </summary>
        protected abstract Task StopHostAsyncInternal();

        #endregion

    }
}