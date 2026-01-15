using System.Linq.Expressions;
using CurveCollect.APP.Views.Curves.Model;
using SqlSugar;
using ZC;

namespace AppZC.MgnDu.Core.Services;

public class ProductService
{
	private readonly ISqlSugarClient _dbClient;

	public ProductService(ISqlSugarClient dbClient)
	{
		_dbClient = dbClient;
	}

	public async ValueTask<Result> SaveRecordAsync(CurveRecord record)
	{
		//record.ID = 1;
		int executeCommandAsync = await _dbClient.Insertable(record).ExecuteCommandAsync();
		return Result.OK;
	}
	
	/// <summary>
	/// 通过条码查询
	/// </summary>
	/// <param name="currentCode"></param>
	/// <returns></returns>
	public async ValueTask<CurveRecord> GetRecord(string? currentCode)
	{
		if (string.IsNullOrEmpty(currentCode))
			return new CurveRecord();
		return await _dbClient.Queryable<CurveRecord>()
			.FirstAsync(t => t.Barcode == currentCode);
	}
	
	/// <summary>
	/// 通过结果查询
	/// </summary>
	/// <param name="result"></param>
	/// <returns></returns>
	public async ValueTask<CurveRecord> GetRecord(bool result)
	{
		return await _dbClient.Queryable<CurveRecord>()
			.FirstAsync(t => t.Result == result);
	}
	
	/// <summary>
	/// 通过日期查询
	/// </summary>
	/// <param name="startDate"></param>
	/// <param name="endDate"></param>
	/// <returns></returns>
	public async ValueTask<List<CurveRecord>> GetRecord(DateTime startDate, DateTime endDate)
	{
		return  await _dbClient.Queryable<CurveRecord>()
			.Where(t => t.Time >=startDate && t.Time <=startDate).ToListAsync();
	}
	
	
	public async ValueTask<List<CurveRecord>> GetRecordsAsync(Expression<Func<CurveRecord, bool>> predicate)
	{
		return await _dbClient.Queryable<CurveRecord>()
			.Where(predicate)
			.ToListAsync();
	}

}