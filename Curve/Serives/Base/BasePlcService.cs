using AppZC.MgnDu.Core.Models.Enums;
using AppZC.MgnDu.Core.Models.Plc;
using AppZC.MgnDu.Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CurveCollect.APP.Config;
using CurveCollect.APP.Models.Plc;
using CurveCollect.APP.Serives.SerialPort;
using CurveCollect.APP.Views.Curves.CustomCtrl;
using HslCommunication;
using HslCommunication.Core;
using INET.Tools;
using ZC;
using ZC.HttpServer;
using ZC.IOC;

namespace CurveCollect.APP.Serives.Base;

[HttpApiController("/plc")]
 partial class BasePlcService : PlcServiceTcpBase, IDisposable
{
	protected readonly AppConfig _appConfig;
	protected readonly ResistanceCollectionService _resistanceCollectionService;
	protected readonly TestDataCollectionService _testDataCollectionService;
	
	[ObservableProperty] 
	protected string? _statusText = "未连接";
	
	public BasePlcService(
		[Inject(Name = "@PLC")] AppLogger logger,
		 AppConfig appConfig,
		 ResistanceCollectionService resistanceCollectionService,
		 TestDataCollectionService testDataCollectionService) : base(logger, appConfig)
	{
		_appConfig = appConfig;
		_resistanceCollectionService = resistanceCollectionService;
		_testDataCollectionService = testDataCollectionService;
		ServiceName = "PLC服务";
	}

	protected override ValueTask<Result> OnDestroy(object? context = null, CancellationToken ctk = default)
	{
		Logger?.Debug($"释放{ServiceName} PLC连接");
		Plc?.ConnectClose();
		return base.OnDestroy(context, ctk);
	}

	protected override async Task Main(CancellationTokenSource cts)
	{
		
		while (cts.IsCancellationRequested == false)
		{
			if (_resistanceCollectionService.IsInitialized==false)
			{
				_resistanceCollectionService.Initialize();
			}
		
			if (IsConnected == false)
			{
				IsConnected = Plc.ConnectServer().IsSuccess;
				if (IsConnected)
				{
					//表示重连上了
					Logger.Info("PLC连接成功");
				}
			}

			if (IsConnected == false)
			{
				Logger.Debug($"等待{ServiceName} PLC连接...IP:{Plc.IpAddress} 端口:{Plc.Port}");
				goto DisConnectSleep;
			}
		
			CycleStartTime = DateTime.Now;
			
			// 读取PLC数据 - 由子类实现具体逻辑
			var readResult = await	Plc.ReadInt16Async(PlcAddress.EleTriggerSignal);
			IsConnected = readResult.IsSuccess;
			if (readResult.IsSuccess == false)
			{
				Logger.Error($"读取{ServiceName} PLC数据失败！{readResult.ErrorCode}:{readResult.Message}");
				goto ErrorSleep;
			}

			if (readResult.Content.Equals(1))
			{
				Logger.Debug("收到电测测试触发信号");
				//读取电阻测试到触发
				
				//调用电阻串口服务读取电阻值
				var resReadResult = _resistanceCollectionService.ReadResistance();
				double resValue = 0;
				
				if (resReadResult.IsOk())
				{
					resValue = resReadResult.Value;
					Logger.Info($"电阻采集成功: {resValue:F6} MΩ");
				}
				else
				{
					Logger.Error($"电阻采集失败: {resReadResult.Message}");
				}
				
				await	Plc.WriteAsync(PlcAddress.EleResValue, resValue);

			   await	Plc.WriteAsync(PlcAddress.EleTriggerSignal, 0);
			   await	Plc.WriteAsync(PlcAddress.EleTriggerReset, 1);
			   Logger.Debug("复位电测测试触发信号");
			}

			OperateResult<short> result = await Plc.ReadInt16Async(PlcAddress.EleResultSignal);
			var eleTrigger = result.Content;
			if (eleTrigger==1)
			{
				Logger.Debug("收到电阻结果采集信号");
				//采集电阻结果
				string sn = await ReadStringAsync(PlcAddress.EleResSn,20);
				Logger.Debug($"收到plc电阻测试产品SN:[{sn}]");
				
				OperateResult<short> shortResult = await Plc.ReadInt16Async(PlcAddress.EleResultSignal);
				var resResult = shortResult.Content;
				Logger.Debug($"收到plc电阻测试结果:[{resResult}]");
				
				OperateResult<double> doubleResult = await Plc.ReadDoubleAsync(PlcAddress.EleResValue);
				var resValue = doubleResult.Content;
				Logger.Debug($"收到plc电阻测试值:[{resValue}]");
				
				OperateResult<int> intResult = await Plc.ReadInt32Async(PlcAddress.HeightValue);
				var height  = intResult.Content;
				double heightValue = (double)intResult.Content/10000;
				Logger.Debug($"收到plc高度测试值:[{height}]->[{heightValue:F2}]");
				
			     shortResult = await Plc.ReadInt16Async(PlcAddress.HeightResult);
				 var heightResult = shortResult.Content;
				Logger.Debug($"收到plc高度测试结果:[{heightResult}]");

				// 创建测试数据并添加到采集服务
				var testData = new Models.TestData
				{
					ProductModel = sn,
					ResistanceValue = resValue,
					ResistanceResult = (short)resResult,
					HeightValue = heightValue,
					HeightResult = heightResult,
					DifferenceValue = 0,
					DifferenceResult = 0
					// OverallResult 会自动根据其他结果计算
				};
				_testDataCollectionService.AddTestData(testData);
				Logger.Info($"已添加测试数据到采集服务: SN={sn}, 电阻={resValue:F2}MΩ, 高度={heightValue:F2}mm");

				Logger.Debug("复位电阻结果采集信号");
				
				await Plc.WriteAsync(PlcAddress.EleResultSignal, 0);
				await Plc.WriteAsync(PlcAddress.EleResultReset, 1);
			}
			
			OperateResult<short> diffResult = await Plc.ReadInt16Async(PlcAddress.DiffCollectSignal);
			var diffTrigger = diffResult.Content;
			if (diffTrigger==1)
			{
				Logger.Debug("收到差值结果采集信号");
				//采集差值结果
				string sn = await ReadStringAsync(PlcAddress.DiffSn,20);
				Logger.Debug($"收到plc差值测试产品SN:[{sn}]");
				
				//Plc.ByteTransform.DataFormat = DataFormat.ABCD;
				var intResult = await Plc.ReadInt32Async(PlcAddress.DiffValue);
				var resResult = intResult.Content;
				double diffValue = (double)intResult.Content/10000;
				Logger.Debug($"收到plc差值测试值:[{resResult}]->[{diffValue:F2}]");
				
				OperateResult<short> shortResult = await Plc.ReadInt16Async(PlcAddress.DiffResult);
				var diffResultValue = shortResult.Content;
				Logger.Debug($"收到plc差值测试结果:[{diffResultValue}]");
				
				// 创建差值测试数据并添加到采集服务
				var testData = new Models.TestData
				{
					ProductModel = sn,
					ResistanceValue = 0,
					ResistanceResult = 0,
					HeightValue = 0,
					HeightResult = 0,
					DifferenceValue = diffValue,
					DifferenceResult = diffResultValue
					// OverallResult 会自动根据其他结果计算
				};
				
				_testDataCollectionService.AddTestData(testData);
				Logger.Info($"已添加差值测试数据到采集服务: SN={sn}, 差值={diffValue:F2}mm");

				Logger.Debug("复位差值结果采集信号");
				
				await Plc.WriteAsync(PlcAddress.DiffCollectSignal, 0);
				await Plc.WriteAsync(PlcAddress.DiffCollectReset, 1);
			}

			CycleTotalTime = DateTime.Now - CycleStartTime;
			
			var sleepTime = _appConfig.PlcCycleTime - CycleTotalTime.TotalMilliseconds;
			if (sleepTime > 0)
				await Task.Delay((int)sleepTime);
			continue;
			
			ErrorSleep:
			await Task.Delay(_appConfig.PlcErrorSleepTimeMs);
			DisConnectSleep:
			await Task.Delay(_appConfig.PlcDisConnectSleepTimeMs);
		}
	}

	 async Task<string> ReadStringAsync(string addr,ushort len)
	{
		OperateResult<string> result = await Plc.ReadStringAsync(addr, length: len);
		if (result.IsSuccess)
		{
				string str = result.Content;
				//字符串末尾去除空格和异常字符
			
				return TrimEndEx(str);	
		}
		else
		{
			Logger.Error($"读取字符串失败:[{addr}]，长度:[{len}],信息:[{result.Message}]");
		}

		return "";
	}
	
	 static string TrimEndEx( string str)
	{
		if (string.IsNullOrEmpty(str))
			return str;
            
		// 定义要去除的字符
		char[] trimChars = new char[] 
		{ 
			' ', '\t', '\n', '\r',   // 空白字符
			'\0', '\x7F',            // 控制字符
			'\u200B', '\uFEFF'       // 零宽字符
		};
        
		return str.TrimEnd(trimChars);
	}

	public void Dispose()
	{
		Plc?.Dispose();
	}
} 