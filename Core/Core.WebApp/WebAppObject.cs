//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Exceptions;
using Purrleo.Core.App.Hostable;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Reflection;
using System.Threading.Tasks;
using System;

namespace Purrleo.Core.WebApp
{
    /// <summary>
    /// Implements base web application functionality.
    /// </summary>
    public abstract class WebAppObject : HostableAppObject
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the WebAppObject class.
		/// </summary>
		/// <param name="config">ResourceProvider implementation</param>
		public WebAppObject(WebAppConfig config) : base(config)
		{
			WebAppConfig = config;
			WebResponseCache = new WebResponseCache(this);
		}

		/// <summary>
		/// Initializes a new instance of the WebAppObject class.
		/// </summary>
		/// <param name="config">Resource provider implementation</param>
		/// <param name="args">Command line arguments</param>
		public WebAppObject(WebAppConfig config, string[] args) : base(config)
		{
			Args = args;
			WebAppConfig = config;
			WebResponseCache = new WebResponseCache(this);
		}

		#endregion

		#region members

		/// <summary>
		/// AspNetCore WebApplication.
		/// </summary>
		public WebApplication? App { get; protected set; }

		/// <summary>
		/// Gets or sets the Args.
		/// </summary>
		private string[]? Args { get; }

		/// <summary>
		/// Gets the Domain.
		/// </summary>
		public abstract string Domain { get; }

		/// <summary>
		/// Gets the ViewDirectory path.
		/// </summary>
		public string ViewDirectory
		{
			get
			{
				return WebAppConfig.ViewDirectory;
			}
		}

		/// <summary>
		/// Gets the WebAppConfig.
		/// </summary>
		private WebAppConfig WebAppConfig { get; }

		/// <summary>
		/// Gets the WebResponseCache.
		/// </summary>
		public WebResponseCache WebResponseCache { get; }

		#endregion

		#region hosting methods

		/// <summary>
		/// Build the application.
		/// </summary>
		/// <param name="builder">WebApplicationBuilder</param>
		protected abstract WebApplication Build(WebApplicationBuilder builder, bool reverseProxy = true);

		/// <summary>
		/// Internal logic for <see cref="HostableAppObject.DisposeAsync"/>.
		/// </summary>
		protected override async Task DisposeAsyncInternal()
		{
			if (App != null && Active)
			{
				if (Active)
				{
					await App.StopAsync();
				}
				await App.DisposeAsync();
			}
		}

		/// <summary>
		/// Initialize the application.
		/// </summary>
		public override void Initialize()
		{
			InitializeInternal();
			WebApplicationBuilder builder;
			if (Args != null)
			{
				builder = WebApplication.CreateBuilder(Args);
			}
			else
			{
				builder = WebApplication.CreateBuilder();
			}
			App = Build(builder, WebAppConfig.ReverseProxy);
			Route(App);
			base.Initialize();
		}

		/// <summary>
		/// Internal logic for <see cref="WebAppObject.Initialize"/>.
		/// </summary>
		protected abstract void InitializeInternal();

		/// <summary>
		/// Internal logic for <see cref="HostableAppObject.StartHostAsync"/>.
		/// </summary>
		protected override async Task StartHostAsyncInternal()
		{
			if (!Initialized)
			{
				Initialize();
			}
			if (App == null || !Initialized)
			{
				throw new NotInitializedException();
			}
			Started = DateTime.Now;
			Stopped = null;
			await App.RunAsync();
		}

		/// <summary>
		/// Internal logic for <see cref="HostableAppObject.StartHost"/>.
		/// </summary>
		protected override void StartHostInternal()
		{
			if (!Initialized)
			{
				Initialize();
			}
			if (App == null || !Initialized)
			{
				throw new NotInitializedException();
			}
			Started = DateTime.Now;
			Stopped = null;
			App.Run();
		}

		/// <summary>
		/// Internal logic for <see cref="HostableAppObject.StopHostAsync"/>.
		/// </summary>
		protected override async Task StopHostAsyncInternal()
		{
			if (App == null || !Initialized)
			{
				throw new NotInitializedException();
			}
			Started = null;
			Stopped = DateTime.Now;
			Initialized = false;
			await App.StopAsync();
		}

		/// <summary>
		/// Route the application endpoints.
		/// </summary>
		/// <param name="app">AspNetCore WebApplication</param>
		protected virtual void Route(WebApplication app)
		{
			app.MapGet("test", async (HttpContext context) =>
			{
				context.Response.Headers.ContentType = "text/html";
				byte[] testPageBytes = WebResponseCache.GetCachedResponse("Test");
				await context.Response.Body.WriteAsync(testPageBytes, 0, testPageBytes.Length);
			});
			app.MapFallback(async (HttpContext context) =>
			{
				context.Response.Headers.ContentType = "text/html";
				byte[] fallbackPageBytes = WebResponseCache.GetCachedResponse("Fallback");
				await context.Response.Body.WriteAsync(fallbackPageBytes, 0, fallbackPageBytes.Length);
			});
		}

		#endregion

		#region web methods

		/// <summary>
		/// Create a new controller of given type and call one of its methods.
		/// </summary>
		/// <typeparam name="T">Controller Type</typeparam>
		/// <param name="context">HttpContext</param>
		/// <param name="method">Async Method</param>
		protected async Task CallAsync<T>(HttpContext context, string method) where T : WebController
		{
			Type controllerType = typeof(T);
			T? controllerInstance = (T?)Activator.CreateInstance(controllerType, this, context);
			if (controllerInstance == null)
			{
				_ = ErrorHandler.Log(new Exception($"An instance of controller type '{typeof(T)}' could not be created!"));
				return;
			}
			MethodInfo? methodInfo = controllerType.GetMethod(method, BindingFlags.Instance | BindingFlags.Public);
			if (methodInfo != null)
			{
				if (methodInfo.ReturnType != typeof(Task))
				{
					throw new InvalidOperationException($"Controller method return type '{methodInfo.ReturnType}' does not match the expected type '{typeof(Task)}'!");
				}
				Task? task = (Task?)methodInfo.Invoke(controllerInstance, null);
				if (task != null)
				{
					try
					{
						await task;
					}
					catch (Exception ex)
					{
						_ = ErrorHandler.Log(ex);
						await controllerInstance.WriteStateResponseAsync(System.Net.HttpStatusCode.InternalServerError);
					}
					return;
				}
			}
			_ = ErrorHandler.Log(new Exception($"Method '{method}' is not implemented on type '{typeof(T)}'!"));
			await controllerInstance.WriteStateResponseAsync(System.Net.HttpStatusCode.InternalServerError);
		}

		#endregion

	}
}