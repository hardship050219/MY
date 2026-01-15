using System.Text;
using System.Text.RegularExpressions;
using ZC;

namespace CurveCollect.APP.Tools.TextTemplate;

public class TextTemplate
{
	private readonly List<TextToken> _tokens = [];

	private StringBuilder? _sharedBuilder = new();
	public string TemplateStringTokenSplitChars { get; set; } = " ";
	public string TemplateStringVariableTokenStartChars { get; set; } = "!";

	public Dictionary<string, string> Map { get; set; } = [];
	public IEnumerable<ITextToken> Tokens => _tokens;
	public bool ConstValueUseMap { get; set; }
	public string TemplateString { get; private set; } = string.Empty;

	public TextTemplate SetTemplateString(string template)
	{
		_tokens.Clear();
		var chunks = template.Split(TemplateStringTokenSplitChars);
		foreach (var chunk in chunks)
		{
			if (chunk.Length == 0)
				continue;
			_tokens.Add(chunk.StartsWith(TemplateStringVariableTokenStartChars)
				? new TextToken(chunk[TemplateStringVariableTokenStartChars.Length..], null)
				: new TextToken(TextToken.DefaulttConstTokenName, chunk));
		}

		TemplateString = template;
		return this;
	}

	public Result<string> Build(Dictionary<string, object?> vars)
	{
		StringBuilder builder;
		var isUsingSharedBuilder = false;
		lock (this)
		{
			if (_sharedBuilder != null)
			{
				builder = _sharedBuilder;
				_sharedBuilder = null;
				isUsingSharedBuilder = true;
			}
			else
			{
				builder = new StringBuilder();
			}
		}

		try
		{
			builder.Clear();
			for (var i = 0; i < _tokens.Count; i++)
			{
				var token = _tokens[i];
				var isConstToken = token.IsConst;
				string? value;
				if (isConstToken)
				{
					value = token.Value;
				}
				else
				{
					vars.TryGetValue(token.Name, out var val);
					value = val?.ToString() ?? token.Value;
				}

				if (value == null) return Result.Err<string>($"变量 {i}: {token.Name} 未找到 值！");

				if (isConstToken == false || ConstValueUseMap)
				{
					var startPosition = builder.Length;
					value = ReplaceAsciiCodes(value); // 👈 添加这行
					builder.Append(value);
					foreach (var (from, to) in Map) builder.Replace(from, to, startPosition, builder.Length - startPosition);
				}
				else
				{
					builder.Append(ReplaceAsciiCodes(value));
				}
			}

			return Result.Ok(builder.ToString());
		}
		finally
		{
			if (isUsingSharedBuilder) _sharedBuilder = builder;
		}
	}

	public TextTemplate AddConstToken(string name, string value)
	{
		_tokens.Add(new TextToken(name, value, true));
		return this;
	}

	public TextTemplate AddConstToken(string value)
	{
		_tokens.Add(new TextToken(TextToken.DefaulttConstTokenName, value, true));
		return this;
	}

	public TextTemplate AddVariableToken(string name, string? value = null)
	{
		_tokens.Add(new TextToken(name, value));
		return this;
	}
	
	private static string ReplaceAsciiCodes(string input)
	{
		return Regex.Replace(input, @"c\((\d{1,3})\)", match =>
		{
			var code = int.Parse(match.Groups[1].Value);
			if (code < 0 || code > 127) return match.Value; // 非法范围，保留原样
			return ((char)code).ToString();
		});
	}


	public TextTemplate ClearTokens()
	{
		_tokens.Clear();
		return this;
	}
}