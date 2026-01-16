using AppZC.MgnDu.Core.Models;
using AppZC.MgnDu.Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CurveCollect.APP.Config;
using CurveCollect.APP.Views.Curves.Model;
using SqlSugar;
using ZC.App;
using ZC.IOC;

namespace CurveCollect.APP;

public class AppCore<TApp> : Application<TApp> where TApp : Application<TApp>
{
	public AppCore()
	{
		Events.OnStarted += (app) =>
		{
			var logger = GetLogger("App");
			app.ServiceManager!.OnServiceErrorExitEvent += (e) =>
			{
				logger.Error(e.Error.Exception, "服务发生错误 服务={} 错误={}:{}", e.Service, e.Error.Code, e.Error.Message);
				return Task.CompletedTask;
			};
			app.ServiceManager.Start();
			return Task.CompletedTask;
		};
		
		Events.OnStart += static (app) =>
		{
			/*app.ServiceManager!
				.AddService(app.IOC.Get<PlcService>())
				//.AddService(app.IOC.Get<io>())
				.AddService(app.IOC.Get<AppService>())
				;*/
			return Task.CompletedTask;
		};
		Events.OnDestroyed += (app) =>
		{
			return Task.CompletedTask;
		};
	}

	protected override Task OnInitialize(object? context = null)
	{
		var appConfig = IOC.Get<IAppConfigBase>();
		IOC.AddTransient<ISqlSugarClient>(creator: ioc =>
		{
			var dbClient = new SqlSugarClient(new ConnectionConfig()
			{
				DbType = appConfig.DbType,
				ConnectionString = appConfig.DbConnectionString,
				IsAutoCloseConnection = false,
			});
			if (appConfig.EnableSqlLog)
				dbClient.Aop.OnLogExecuting = (sql, pars) => { Console.WriteLine($"{DateTime.Now:yyMMdd:HH:mm:ss.fff :}"+sql); };
			OnDatabaseClientCreated(dbClient);
			return dbClient;
		});

		IOC.AddTransient<KeyValueStorage>();
		//ServiceManager.AddService(IOC.Get<PlcService>());
		
		return base.OnInitialize(context);
	}

	protected virtual void OnDatabaseClientCreated(ISqlSugarClient dbClient)
	{
		dbClient.CodeFirst.InitTables<CurveRecord>();
		dbClient.CodeFirst.InitTables<KeyValueStorageItem>();
		
		// 初始化新的独立数据表
		dbClient.CodeFirst.InitTables<Models.ResistanceHeightRecord>();
		dbClient.CodeFirst.InitTables<Models.DifferenceRecord>();
		
		// 保留旧表以兼容历史数据
		dbClient.CodeFirst.InitTables<Models.TestDataRecord>();
	}
}

[ObservableObject]
public partial class AppCore : CurveCollect.APP.AppCore<AppCore>
{
	[ObservableProperty] private string? _dbStatusText = "未连接";
}