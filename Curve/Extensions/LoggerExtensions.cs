using INET.Tools;
using NLog;
using ZC.App;
using ZC.IOC;

namespace CurveCollect.APP.Extensions;

public static class LoggerExtensions
{
	public static TApp UseLogger<TApp>(this TApp app, string configPath )
		where TApp : Application<TApp>
	{
		app.IOC.AddSingleton<LogFactory>(creator: oc =>
		{
			var loggerFactory = new LogFactory<AppLogger>();
			loggerFactory.Setup().LoadConfigurationFromFile(configPath);
			return loggerFactory;
		});
		app.IOC.AddTransient<AppLogger>(creator: oc =>
			{
				var ctx = oc.GetContext();
				if (false == ctx.TryGetArgument<string>(out var name, "Name"))
					throw new ArgumentNullException("Name", "找不到日志记录器名称!");
				return oc.Get<LogFactory>().GetLogger<AppLogger>(name);
			})
			.AddAliasMap<AppLogger, ILogger>()
			.AddAliasMap<AppLogger, ZC.ILogger>()
			.AddAliasMap<AppLogger, Logger>();
		return app;
	}
}