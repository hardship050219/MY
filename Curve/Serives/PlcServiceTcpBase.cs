using CommunityToolkit.Mvvm.ComponentModel;
using CurveCollect.APP.Config;
using INET.Tools;
using ZC.IOC;
using ZC.TaskService;

namespace CurveCollect.APP.Serives;

[ObservableObject]
public abstract partial class PlcServiceTcpBase : MainTaskService
{
	protected readonly AppLogger Logger;
	public PlcTcpClient Plc;
	protected TaskCompletionSource? InternalCycleTaskCompletionSource;
	public DateTime CycleStartTime { get; set; }
	public TimeSpan CycleTotalTime { get; set; }

	public int CycleId { get; protected set; }

	[ObservableProperty] private string? _statusText = "未连接";

	public TaskCompletionSource CycleTaskCompletionSource
	{
		get
		{
			if (InternalCycleTaskCompletionSource is { Task.IsCompleted: false })
				return InternalCycleTaskCompletionSource;
			InternalCycleTaskCompletionSource = null;
			lock (this)
			{
				InternalCycleTaskCompletionSource ??=
					new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			}

			return InternalCycleTaskCompletionSource;
		}
	}

	public bool IsConnected
	{
		get => field;
		set
		{
			if (field != value)
			{
				if (value)
					Logger.Info("已连接");
				else
					Logger.Error("未连接");
			}

			field = value;
		}
	}

	public PlcServiceTcpBase(
		[Inject(Name = "@PLC")] AppLogger logger,
	   AppConfig appConfig) : base(logger.Name)
	{
		Logger = logger;
		Plc = new PlcTcpClient()
		{
			IpAddress = appConfig.PlcAddress,
			Port = appConfig.PlcPort,
			ReceiveTimeOut = appConfig.PlcReceiveTimeout,
		};

	}

}

