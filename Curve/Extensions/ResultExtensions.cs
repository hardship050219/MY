using HslCommunication;
using ZC;

namespace AppZC.MgnDu.Core.Extensions;

public static class ResultExtensions
{
	public static void Unwarp(this OperateResult result, string? message = null)
	{
		if (result.IsSuccess)
			return;
		throw new ResultException(null, result, message == null
			? result.Message
			: $"{message} {result.Message}");
	}
}